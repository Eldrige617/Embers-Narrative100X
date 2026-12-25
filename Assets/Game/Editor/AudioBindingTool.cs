using Embers.Confrontation;
using Embers.Core;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace Embers.EditorTools
{
    /// <summary>
    /// 如果重建了 GameManager / 对峙场景，可在这里把 CC0 音效重新绑定。
    /// </summary>
    public static class AudioBindingTool
    {
        [MenuItem("Embers/音频/重新绑定音效")]
        public static void Bind()
        {
            AssetDatabase.Refresh();

            var prefab = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Game/Prefabs/GameManager.prefab");
            var audio = prefab != null ? prefab.GetComponent<AudioDirector>() : null;
            if (audio == null)
            {
                Debug.LogError("[AudioBinding] GameManager AudioDirector missing");
                return;
            }

            audio.rainLoop = Clip("Audio/rain_loop.wav");
            audio.gunshot = Clip("Audio/gunshot.wav");
            audio.uiClick = Clip("Audio/ui_click.wav");
            audio.uiHover = Clip("Audio/UI/ui_hover.wav");
            audio.doorOpen = Clip("Audio/Story/door_heavy.ogg");
            audio.paperPickup = Clip("Audio/Story/paper_slide.wav");
            audio.tapeInsert = Clip("Audio/Story/tape_insert.wav");
            audio.briefcaseLatch = Clip("Audio/Story/briefcase_latch.wav");
            audio.siren = Clip("Audio/Story/siren_far.ogg");
            audio.heartbeat = Clip("Audio/Story/heartbeat.ogg");
            audio.success = Clip("Audio/UI/success_soft.wav");
            audio.failure = Clip("Audio/UI/failure_low.wav");
            audio.cityAmbience = Clip("Audio/Ambience/city_night.ogg");
            audio.roomTone = Clip("Audio/Ambience/room_tone.ogg");
            audio.musicBed = Clip("Audio/Ambience/music_bed.mp3");
            audio.footstepClips = new[]
            {
                Clip("Audio/Footsteps/footstep_water_01.ogg"),
                Clip("Audio/Footsteps/footstep_water_02.ogg"),
                Clip("Audio/Footsteps/footstep_water_03.ogg"),
                Clip("Audio/Footsteps/footstep_water_04.ogg")
            };

            EditorUtility.SetDirty(prefab);
            AssetDatabase.SaveAssets();

            foreach (var sceneName in new[] { "Confrontation_01_Ghost", "Confrontation_02_Liang", "Confrontation_03_Zhou" })
            {
                var scene = EditorSceneManager.OpenScene("Assets/Game/Scenes/Confrontation/" + sceneName + ".unity");
                var controller = Object.FindObjectOfType<ConfrontationController>();
                if (controller == null) continue;

                controller.briefcaseOpenSfx = Clip("Audio/Story/briefcase_latch.wav");
                controller.successSfx = Clip("Audio/UI/success_soft.wav");
                controller.failureSfx = Clip("Audio/UI/failure_low.wav");
                controller.cardSfx = Clip("Audio/Confrontation/card-place-1.ogg");
                controller.cardHoverSfx = Clip("Audio/Confrontation/card_touch.wav");
                controller.revolverSfx = Clip("Audio/gunshot.wav");
                controller.ambienceLoop = Clip("Audio/rain_loop.wav");
                EditorSceneManager.MarkSceneDirty(scene);
                EditorSceneManager.SaveScene(scene);
            }

            AssetDatabase.SaveAssets();
            Debug.Log("[AudioBinding] 音效已重新绑定");
        }

        private static AudioClip Clip(string rel)
        {
            var path = "Assets/Game/" + rel;
            var clip = AssetDatabase.LoadAssetAtPath<AudioClip>(path);
            if (clip == null) Debug.LogWarning("[AudioBinding] missing audio: " + path);
            return clip;
        }
    }
}
