using Embers.Story;
using Embers.World;
using TMPro;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.UI;

namespace Embers.EditorTools
{
    /// <summary>
    /// 构建纯背景医院：隐藏全身角色，自动播放头像对话，对话结束发证据。
    /// 所有背景、隐藏角色、灯光、导演组件和 UI 均保存为可编辑场景 / Prefab 数据。
    /// </summary>
    public static class HospitalCinematicSceneBuilder
    {
        private const string ScenePath = "Assets/Game/Scenes/Chapter02_Hospital.unity";
        private const string PrefabPath = "Assets/Game/Prefabs/UIRoot.prefab";

        [MenuItem("Embers/Scenes/Build Hospital Cinematic")]
        public static void Build()
        {
            var active = UnityEngine.SceneManagement.SceneManager.GetActiveScene();
            if (active.IsValid() && active.isDirty)
                throw new System.Exception("请先保存当前场景，再构建纯背景医院剧情。");

            BuildCompactDialoguePrefab();
            var scene = EditorSceneManager.OpenScene(ScenePath, OpenSceneMode.Single);
            var story = Object.FindObjectOfType<StoryPlayer>();
            if (story == null) throw new System.Exception("医院缺少 StoryPlayer。");
            story.autoStart = false;
            story.hideHud = true;
            story.chapter = Resources.Load<Embers.Data.StoryChapter>("Story/Chapter02_Hospital");
            if (story.chapter == null) throw new System.Exception("医院剧情资源缺失。");
            story.chapter.introNodeId = "";

            // 账本和磁带不能在 submit 节点刚进入时发放；由导演在整段主线结束后统一发放。
            var submit = story.chapter.GetNode("submit");
            if (submit != null)
            {
                submit.enterGrantEvidenceIds.Remove("ledger");
                submit.enterGrantEvidenceIds.Remove("tape");
            }
            EditorUtility.SetDirty(story.chapter);

            var tape = AssetDatabase.LoadAssetAtPath<Embers.Data.EvidenceDefinition>(
                "Assets/Game/Data/Evidence/Evidence_Tape.asset");
            if (tape != null)
            {
                tape.source = "永昌泰医院 · 红姐交付";
                EditorUtility.SetDirty(tape);
            }
            Record(story);

            LockSavedExplorationAndHideActors();
            var director = BuildDirector(story);

            var ui = GameObject.Find("UIRoot");
            if (ui == null) throw new System.Exception("医院缺少 UIRoot。");
            ApplyCompactDialogue(ui.transform, true);

            EditorUtility.SetDirty(director);
            EditorSceneManager.MarkSceneDirty(scene);
            if (!EditorSceneManager.SaveScene(scene))
                throw new System.Exception("医院场景保存失败。");
            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();
            Debug.Log("[Embers] Pure-background hospital, portrait dialogue and completion rewards saved.");
        }

        private static void BuildCompactDialoguePrefab()
        {
            var root = PrefabUtility.LoadPrefabContents(PrefabPath);
            try
            {
                ApplyCompactDialogue(root.transform, false);
                PrefabUtility.SaveAsPrefabAsset(root, PrefabPath);
            }
            finally
            {
                PrefabUtility.UnloadPrefabContents(root);
            }
        }

        private static void LockSavedExplorationAndHideActors()
        {
            foreach (var motor in Object.FindObjectsOfType<PlayerMotor2D>(true))
            {
                motor.enabled = false;
                Record(motor);
                var body = motor.GetComponent<Rigidbody2D>();
                if (body != null)
                {
                    body.gravityScale = 0f;
                    body.constraints = RigidbodyConstraints2D.FreezeAll;
                    Record(body);
                }
            }
            foreach (var interactable in Object.FindObjectsOfType<Interactable>(true))
            {
                interactable.enabled = false;
                Record(interactable);
                var trigger = interactable.GetComponent<Collider2D>();
                if (trigger != null)
                {
                    trigger.enabled = false;
                    Record(trigger);
                }
            }
            foreach (var label in Object.FindObjectsOfType<NpcNameLabel>(true))
            {
                label.enabled = false;
                Record(label);
            }
            foreach (var zone in Object.FindObjectsOfType<RoomZone>(true))
            {
                zone.enabled = false;
                Record(zone);
            }

            // 不删除美术节点：以后换用匹配背景时仍可在 Inspector 中重新启用。
            foreach (string name in new[] { "Player", "NPC_阿七", "NPC_红姐", "NPC_梁警官" })
            {
                var actor = GameObject.Find(name);
                if (actor == null) continue;
                foreach (var animator in actor.GetComponentsInChildren<Animator>(true))
                {
                    animator.enabled = false;
                    Record(animator);
                }
                foreach (var animation in actor.GetComponentsInChildren<PlayerAnimationController>(true))
                {
                    animation.enabled = false;
                    Record(animation);
                }
                actor.SetActive(false);
                Record(actor);
            }

            var geometry = GameObject.Find("Walkable_Geometry_Hospital");
            if (geometry != null)
            {
                geometry.SetActive(false);
                Record(geometry);
            }
        }

        private static HospitalCinematicDirector BuildDirector(StoryPlayer story)
        {
            var go = GameObject.Find("HospitalCinematicDirector");
            if (go == null) go = new GameObject("HospitalCinematicDirector");
            var director = go.GetComponent<HospitalCinematicDirector>();
            if (director == null) director = go.AddComponent<HospitalCinematicDirector>();
            director.story = story;
            director.rewardEvidenceIds = new[] { "ledger", "tape" };
            director.rewardFlag = "hospital_main_evidence_received";
            director.rewardHold = 1.8f;
            return director;
        }

        private static void ApplyCompactDialogue(Transform root, bool recordOverrides)
        {
            var dialogue = root.Find("DialoguePanel");
            if (dialogue == null) throw new System.Exception("UIRoot 缺少 DialoguePanel。");

            // 200 / 864 ≈ 23.1%，严格小于 1/4 屏；旧 Box 必须关闭，避免再次挡住背景。
            var legacyBox = dialogue.Find("Box");
            if (legacyBox != null)
            {
                legacyBox.gameObject.SetActive(false);
                if (recordOverrides) Record(legacyBox.gameObject);
            }

            var shade = dialogue.Find("DialogueShade");
            SetRect(shade, new Vector2(0f, 0f), new Vector2(1f, 0f),
                Vector2.zero, new Vector2(0f, 200f), new Vector2(0.5f, 0f), recordOverrides);
            var shadeImage = shade.GetComponent<Image>();
            if (shadeImage != null)
            {
                shadeImage.color = new Color(0.012f, 0.019f, 0.023f, 0.42f);
                if (recordOverrides) Record(shadeImage);
            }

            foreach (string barName in new[] { "TopBar", "BottomBar" })
            {
                var bar = dialogue.Find(barName);
                if (bar == null) continue;
                var barImage = bar.GetComponent<Image>();
                if (barImage == null) continue;
                barImage.color = new Color(0f, 0f, 0f, 0.30f);
                if (recordOverrides) Record(barImage);
            }

            SetRect(dialogue.Find("DialogueRule"), new Vector2(0f, 0f), new Vector2(1f, 0f),
                new Vector2(0f, 198f), new Vector2(-128f, 1f), new Vector2(0.5f, 0f), recordOverrides);

            var plate = dialogue.Find("SpeakerPlate");
            SetRect(plate, Vector2.zero, Vector2.zero, new Vector2(64f, 152f),
                new Vector2(210f, 36f), Vector2.zero, recordOverrides);
            var plateImage = plate.GetComponent<Image>();
            if (plateImage != null)
            {
                plateImage.color = new Color(0.13f, 0.12f, 0.10f, 0.48f);
                if (recordOverrides) Record(plateImage);
            }
            var name = dialogue.Find("NameText");
            SetRect(name, Vector2.zero, Vector2.zero, new Vector2(82f, 158f),
                new Vector2(600f, 28f), Vector2.zero, recordOverrides);
            var nameText = name.GetComponent<TMP_Text>();
            nameText.fontSize = 20f;
            nameText.alignment = TextAlignmentOptions.Left;
            if (recordOverrides) Record(nameText);
            plate.SetSiblingIndex(name.GetSiblingIndex());

            var body = dialogue.Find("BodyText");
            SetRect(body, Vector2.zero, Vector2.zero, new Vector2(82f, 50f),
                new Vector2(1080f, 96f), Vector2.zero, recordOverrides);
            var bodyText = body.GetComponent<TMP_Text>();
            bodyText.fontSize = 24f;
            bodyText.lineSpacing = 4f;
            bodyText.alignment = TextAlignmentOptions.TopLeft;
            bodyText.enableWordWrapping = true;
            bodyText.overflowMode = TextOverflowModes.Overflow;
            if (recordOverrides) Record(bodyText);

            var hint = dialogue.Find("ContinueHint");
            SetRect(hint, new Vector2(1f, 0f), new Vector2(1f, 0f), new Vector2(-70f, 24f),
                new Vector2(270f, 20f), new Vector2(1f, 0f), recordOverrides);
            var hintText = hint.GetComponent<TMP_Text>();
            hintText.fontSize = 10f;
            if (recordOverrides) Record(hintText);

            var portrait = dialogue.Find("PortraitFrame");
            if (portrait != null)
            {
                SetRect(portrait, new Vector2(1f, 0f), new Vector2(1f, 0f), new Vector2(-32f, 24f),
                    new Vector2(230f, 330f), new Vector2(1f, 0f), recordOverrides);
                var portraitImage = portrait.Find("Portrait");
                if (portraitImage != null) Stretch(portraitImage, recordOverrides);
                var portraitBackground = portrait.GetComponent<Image>();
                if (portraitBackground != null)
                {
                    portraitBackground.color = new Color(0f, 0f, 0f, 0.16f);
                    if (recordOverrides) Record(portraitBackground);
                }
            }

            var choices = dialogue.Find("Choices");
            if (choices != null)
            {
                SetRect(choices, Vector2.zero, Vector2.zero, new Vector2(82f, 28f),
                    new Vector2(1100f, 126f), Vector2.zero, recordOverrides);
                for (int i = 0; i < 3; i++)
                {
                    var choice = choices.Find("Choice" + i);
                    if (choice == null) continue;
                    SetRect(choice, new Vector2(0f, 1f), new Vector2(0f, 1f),
                        new Vector2(0f, -i * 42f), new Vector2(1080f, 36f),
                        new Vector2(0f, 1f), recordOverrides);
                    var choiceImage = choice.GetComponent<Image>();
                    if (choiceImage != null)
                    {
                        choiceImage.color = new Color(0.055f, 0.067f, 0.068f, 0.42f);
                        if (recordOverrides) Record(choiceImage);
                    }
                    foreach (var label in choice.GetComponentsInChildren<TMP_Text>(true))
                    {
                        label.fontSize = 18f;
                        label.alignment = TextAlignmentOptions.Left;
                        label.enableWordWrapping = false;
                        StretchWithPadding(label.rectTransform, 22f, 18f);
                        if (recordOverrides)
                        {
                            Record(label.rectTransform);
                            Record(label);
                        }
                    }
                }
            }
        }

        private static void SetRect(Transform target, Vector2 anchorMin, Vector2 anchorMax,
            Vector2 position, Vector2 size, Vector2 pivot, bool recordOverrides)
        {
            if (target == null) throw new System.Exception("对话框缺少预期节点。");
            var rect = target as RectTransform;
            if (rect == null) throw new System.Exception(target.name + " 不是 RectTransform。");
            rect.anchorMin = anchorMin;
            rect.anchorMax = anchorMax;
            rect.pivot = pivot;
            rect.anchoredPosition = position;
            rect.sizeDelta = size;
            rect.localScale = Vector3.one;
            if (recordOverrides) Record(rect);
        }

        private static void Stretch(Transform target, bool recordOverrides)
        {
            var rect = target as RectTransform;
            rect.anchorMin = Vector2.zero;
            rect.anchorMax = Vector2.one;
            rect.pivot = new Vector2(0.5f, 0.5f);
            rect.offsetMin = Vector2.zero;
            rect.offsetMax = Vector2.zero;
            if (recordOverrides) Record(rect);
        }

        private static void StretchWithPadding(RectTransform rect, float left, float right)
        {
            rect.anchorMin = Vector2.zero;
            rect.anchorMax = Vector2.one;
            rect.pivot = new Vector2(0.5f, 0.5f);
            rect.offsetMin = new Vector2(left, 0f);
            rect.offsetMax = new Vector2(-right, 0f);
        }

        private static void Record(Object target)
        {
            if (target != null) PrefabUtility.RecordPrefabInstancePropertyModifications(target);
        }
    }
}

