// ============================================================
// 《余烬》EMBERS · Unity 2D 叙事原型
// 文件：NpcAnimationBuilder.cs
// 职责：为周伯/梁警官/红姐/阿七生成待机 AnimationClip 与 AnimatorController。
// 说明：队友只提供了帧图与 GIF，没有为这四个角色生成 .anim/.controller；
//       本工具把 4 张待机帧做成循环动画，供场景 NPC 直接挂 Animator。
// ============================================================
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.Animations;
using UnityEngine;

namespace Embers.EditorTools
{
    public static class NpcAnimationBuilder
    {
        private static readonly string[] Characters = { "周伯", "梁警官", "红姐", "阿七" };
        private const string AnimationRoot = "Assets/Game/Animation";

        [MenuItem("Embers/5. Build NPC Animations", priority = 40)]
        public static void BuildAll()
        {
            foreach (var character in Characters)
            {
                var folder = AnimationRoot + "/" + character + "/待机";
                var frames = Directory.GetFiles(folder, "*.png")
                    .OrderBy(p => p, System.StringComparer.Ordinal)
                    .ToArray();
                if (frames.Length == 0)
                {
                    Debug.LogWarning("[Embers] NPC 动画缺少待机帧: " + folder);
                    continue;
                }

                var clipPath = AnimationRoot + "/" + character + "/" + character + "_Idle.anim";
                var controllerPath = AnimationRoot + "/" + character + "/" + character + "_Idle.controller";
                if (AssetDatabase.LoadAssetAtPath<AnimationClip>(clipPath) != null)
                    AssetDatabase.DeleteAsset(clipPath);
                if (AssetDatabase.LoadAssetAtPath<AnimatorController>(controllerPath) != null)
                    AssetDatabase.DeleteAsset(controllerPath);

                var clip = new AnimationClip
                {
                    name = character + "_Idle",
                    frameRate = 8f,
                    wrapMode = WrapMode.Loop
                };
                var binding = EditorCurveBinding.PPtrCurve("", typeof(SpriteRenderer), "m_Sprite");
                var keys = new ObjectReferenceKeyframe[frames.Length];
                for (int i = 0; i < frames.Length; i++)
                {
                    var sprite = AssetDatabase.LoadAssetAtPath<Sprite>(frames[i].Replace('\\', '/'));
                    if (sprite == null)
                    {
                        Debug.LogWarning("[Embers] NPC 待机帧不是 Sprite: " + frames[i]);
                        continue;
                    }
                    keys[i] = new ObjectReferenceKeyframe
                    {
                        time = i / clip.frameRate,
                        value = sprite
                    };
                }
                AnimationUtility.SetObjectReferenceCurve(clip, binding, keys);
                AssetDatabase.CreateAsset(clip, clipPath);

                var controller = AnimatorController.CreateAnimatorControllerAtPath(controllerPath);
                var machine = controller.layers[0].stateMachine;
                var idle = machine.AddState("Idle");
                idle.motion = clip;
                machine.defaultState = idle;

                AssetDatabase.SaveAssets();
                Debug.Log("[Embers] NPC 动画已生成: " + character + " frames=" + frames.Length);
            }

            AssetDatabase.Refresh();
            if (Application.isBatchMode) EditorApplication.Exit(0);
        }
    }
}
