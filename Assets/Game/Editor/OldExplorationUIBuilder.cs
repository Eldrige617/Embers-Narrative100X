using TMPro;
using UnityEditor;
using UnityEngine;
using UnityEngine.UI;

namespace Embers.EditorTools
{
    /// <summary>
    /// 把旧探索界面的改进保存为 UIRoot 预制体中的真实可编辑节点。
    /// 可重复执行；不会生成或覆盖任何探索场景。
    /// </summary>
    public static class OldExplorationUIBuilder
    {
        private static readonly Color Ink = new Color(0.018f, 0.027f, 0.031f, 0.92f);
        private static readonly Color Paper = new Color(0.91f, 0.87f, 0.78f, 1f);
        private static readonly Color Muted = new Color(0.55f, 0.56f, 0.52f, 1f);
        private static readonly Color Brass = new Color(0.66f, 0.49f, 0.28f, 1f);
        private static readonly Color Blood = new Color(0.46f, 0.16f, 0.13f, 1f);

        [MenuItem("Embers/UI/Refresh Old Exploration UI")]
        public static void Build()
        {
            const string path = "Assets/Game/Prefabs/UIRoot.prefab";
            var root = PrefabUtility.LoadPrefabContents(path);
            try
            {
                BuildHud(root.transform);
                BuildToast(root.transform);
                BuildDialogue(root.transform);
                PrefabUtility.SaveAsPrefabAsset(root, path);
                AssetDatabase.SaveAssets();
                Debug.Log("[Embers] Old exploration UI saved into editable UIRoot prefab nodes.");
            }
            finally
            {
                PrefabUtility.UnloadPrefabContents(root);
            }
        }

        private static void BuildHud(Transform root)
        {
            var hud = root.Find("HUDPanel");
            if (hud == null) throw new System.Exception("HUDPanel missing");

            var chapter = Text(hud, "ChapterText", "第一章 · 潜伏东兴", 23, Paper, TextAlignmentOptions.TopLeft);
            Rect(chapter, new Vector2(0f, 1f), new Vector2(0f, 1f), new Vector2(72f, -38f), new Vector2(760f, 40f));
            chapter.characterSpacing = 5f;

            var evidence = Text(hud, "EvidenceText", "证据  00    TAB", 18, Paper, TextAlignmentOptions.TopRight);
            Rect(evidence, new Vector2(1f, 1f), new Vector2(1f, 1f), new Vector2(-72f, -40f), new Vector2(300f, 34f));
            evidence.characterSpacing = 3f;

            var locationCard = Child(hud, "LocationCard");
            Rect(locationCard, new Vector2(0f, 1f), new Vector2(0f, 1f), new Vector2(76f, -82f), new Vector2(520f, 116f));
            var locationGroup = Group(locationCard);
            locationGroup.alpha = 0f;
            locationGroup.blocksRaycasts = false;

            var tag = Text(locationCard, "LocationTag", "区域记录  /  LOCATION", 10, Brass, TextAlignmentOptions.TopLeft);
            Rect(tag, new Vector2(0f, 1f), new Vector2(0f, 1f), new Vector2(4f, -4f), new Vector2(400f, 20f));
            tag.characterSpacing = 3f;

            var oldLocation = FindDeep(root, "LocationText");
            if (oldLocation == null) oldLocation = Text(locationCard, "LocationText", "雨夜停车场", 26, Paper, TextAlignmentOptions.TopLeft).transform;
            oldLocation.SetParent(locationCard, false);
            var location = oldLocation.GetComponent<TMP_Text>();
            location.fontSize = 25;
            location.color = Paper;
            location.alignment = TextAlignmentOptions.TopLeft;
            location.characterSpacing = 2f;
            Rect(location, new Vector2(0f, 1f), new Vector2(0f, 1f), new Vector2(2f, -28f), new Vector2(510f, 42f));

            var time = Text(locationCard, "LocationTime", "临州  ·  雨夜", 13, Muted, TextAlignmentOptions.TopLeft);
            Rect(time, new Vector2(0f, 1f), new Vector2(0f, 1f), new Vector2(4f, -73f), new Vector2(400f, 26f));
            var rule = Image(locationCard, "LocationRule", Brass);
            Rect(rule, new Vector2(0f, 1f), new Vector2(0f, 1f), new Vector2(4f, -104f), new Vector2(180f, 1f));

            var objectiveBox = hud.Find("ObjectiveBox");
            if (objectiveBox != null)
            {
                var boxImage = objectiveBox.GetComponent<Image>();
                if (boxImage != null) boxImage.color = new Color(0.018f, 0.027f, 0.031f, 0.48f);
                Rect(objectiveBox, new Vector2(1f, 0f), new Vector2(1f, 0f), new Vector2(-72f, 52f), new Vector2(500f, 82f));
                var objectiveGroup = Group(objectiveBox);
                objectiveGroup.alpha = 0.84f;
                objectiveGroup.blocksRaycasts = false;
                var label = Text(objectiveBox, "ObjectiveLabel", "当前目标  /  OBJECTIVE", 9, Brass, TextAlignmentOptions.TopLeft);
                Rect(label, new Vector2(0f, 1f), new Vector2(0f, 1f), new Vector2(16f, -10f), new Vector2(360f, 18f));
                var objective = Text(objectiveBox, "ObjectiveText", "", 17, Paper, TextAlignmentOptions.BottomLeft);
                Rect(objective, new Vector2(0f, 0f), new Vector2(0f, 0f), new Vector2(16f, 12f), new Vector2(468f, 38f));
            }

            var hint = Text(hud, "HintText", "A / D  移动      SPACE  跳跃      E  互动      TAB  证据      ESC  暂停", 12, Muted, TextAlignmentOptions.BottomLeft);
            Rect(hint, new Vector2(0f, 0f), new Vector2(0f, 0f), new Vector2(72f, 38f), new Vector2(1000f, 28f));
            var hintGroup = Group(hint.transform);
            hintGroup.blocksRaycasts = false;

            BuildPrompt(hud);
        }

        private static void BuildPrompt(Transform hud)
        {
            var prompt = Child(hud, "PromptPanel");
            Rect(prompt, new Vector2(0.5f, 0f), new Vector2(0.5f, 0.5f), new Vector2(0f, 138f), new Vector2(272f, 60f));
            var background = prompt.GetComponent<Image>();
            if (background == null) background = prompt.gameObject.AddComponent<Image>();
            background.color = Ink;
            background.raycastTarget = false;
            var group = Group(prompt);
            group.blocksRaycasts = false;
            group.interactable = false;
            if (prompt.GetComponent<Embers.UI.WorldInteractionPrompt>() == null)
                prompt.gameObject.AddComponent<Embers.UI.WorldInteractionPrompt>();

            var cap = Image(prompt, "KeyCap", new Color(0.15f, 0.16f, 0.15f, 1f));
            Rect(cap, new Vector2(0f, 0.5f), new Vector2(0f, 0.5f), new Vector2(14f, 0f), new Vector2(40f, 38f));
            var key = Text(cap.transform, "KeyText", "E", 20, Brass, TextAlignmentOptions.Center);
            key.fontStyle = FontStyles.Bold;
            Stretch(key, 0f);

            var action = Text(prompt, "PromptText", "查看储物箱", 17, Paper, TextAlignmentOptions.Left);
            Rect(action, new Vector2(0f, 0.5f), new Vector2(0f, 0.5f), new Vector2(70f, 0f), new Vector2(186f, 44f));
            action.enableWordWrapping = false;

            var marker = Image(prompt, "Marker", Blood);
            Rect(marker, new Vector2(0.5f, 1f), new Vector2(0.5f, 0.5f), new Vector2(0f, 5f), new Vector2(9f, 9f));
            marker.transform.localRotation = Quaternion.Euler(0f, 0f, 45f);
            prompt.gameObject.SetActive(false);
        }

        private static void BuildToast(Transform root)
        {
            var toast = root.Find("Toast");
            if (toast == null) throw new System.Exception("Toast missing");
            var rootGroup = Group(toast);
            rootGroup.alpha = 1f;
            rootGroup.blocksRaycasts = false;

            var notice = Child(toast, "NoticeGroup");
            Stretch(notice, 0f);
            var noticeGroup = Group(notice);
            noticeGroup.alpha = 0f;
            noticeGroup.blocksRaycasts = false;
            MoveIfNeeded(toast, notice, "ToastBG");
            MoveIfNeeded(toast, notice, "ToastText");

            var background = Image(notice, "ToastBG", new Color(0.04f, 0.032f, 0.03f, 0.9f));
            Stretch(background, 0f);
            var text = Text(notice, "ToastText", "", 17, Paper, TextAlignmentOptions.Center);
            Stretch(text, 20f);

            var card = Child(toast, "EvidenceCard");
            Rect(card, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0f, -84f), new Vector2(560f, 128f));
            var cardGroup = Group(card);
            cardGroup.alpha = 0f;
            cardGroup.blocksRaycasts = false;
            cardGroup.interactable = false;
            var cardBg = Image(card, "CardBG", new Color(0.022f, 0.03f, 0.032f, 0.97f));
            Stretch(cardBg, 0f);
            var accent = Image(card, "Accent", Brass);
            Rect(accent, new Vector2(0f, 0.5f), new Vector2(0f, 0.5f), new Vector2(18f, 0f), new Vector2(3f, 86f));
            var kicker = Text(card, "EvidenceKicker", "档 案 更 新  /  EVIDENCE LOGGED", 10, Brass, TextAlignmentOptions.TopLeft);
            Rect(kicker, new Vector2(0f, 1f), new Vector2(0f, 1f), new Vector2(38f, -16f), new Vector2(400f, 20f));
            kicker.characterSpacing = 2f;
            var name = Text(card, "EvidenceName", "旧式收据", 26, Paper, TextAlignmentOptions.Left);
            Rect(name, new Vector2(0f, 0.5f), new Vector2(0f, 0.5f), new Vector2(38f, 5f), new Vector2(390f, 38f));
            var source = Text(card, "EvidenceSource", "来源  /  停车场", 13, Muted, TextAlignmentOptions.BottomLeft);
            Rect(source, new Vector2(0f, 0f), new Vector2(0f, 0f), new Vector2(38f, 16f), new Vector2(440f, 24f));
            var stamp = Text(card, "EvidenceStamp", "已收录", 16, new Color(0.65f, 0.25f, 0.19f, 1f), TextAlignmentOptions.Center);
            Rect(stamp, new Vector2(1f, 0.5f), new Vector2(1f, 0.5f), new Vector2(-70f, 0f), new Vector2(82f, 42f));
            stamp.fontStyle = FontStyles.Bold;
            stamp.characterSpacing = 5f;
            stamp.transform.localRotation = Quaternion.Euler(0f, 0f, -7f);
        }

        private static void BuildDialogue(Transform root)
        {
            var dialogue = root.Find("DialoguePanel");
            if (dialogue == null) return;

            var shade = Image(dialogue, "DialogueShade", new Color(0.012f, 0.019f, 0.023f, 0.9f));
            Rect(shade, new Vector2(0f, 0f), new Vector2(1f, 0f), new Vector2(0f, 0f), new Vector2(0f, 390f), new Vector2(0.5f, 0f));
            shade.transform.SetSiblingIndex(0);

            var topRule = Image(dialogue, "DialogueRule", new Color(0.66f, 0.49f, 0.28f, 0.48f));
            Rect(topRule, new Vector2(0f, 0f), new Vector2(1f, 0f), new Vector2(0f, 386f), new Vector2(-144f, 1f), new Vector2(0.5f, 0f));
            topRule.transform.SetSiblingIndex(1);

            var name = Text(dialogue, "NameText", "沈烬", 22, Paper, TextAlignmentOptions.Left);
            Rect(name, new Vector2(0f, 0f), new Vector2(0f, 0f), new Vector2(100f, 342f), new Vector2(700f, 34f));
            var nameRole = name.GetComponent<Embers.UI.TMPFontRole>();
            if (nameRole == null) nameRole = name.gameObject.AddComponent<Embers.UI.TMPFontRole>();
            nameRole.serif = true;
            nameRole.title = true;

            var speakerPlate = Image(dialogue, "SpeakerPlate", new Color(0.13f, 0.12f, 0.10f, 0.72f));
            Rect(speakerPlate, new Vector2(0f, 0f), new Vector2(0f, 0f), new Vector2(80f, 330f), new Vector2(244f, 52f));
            speakerPlate.transform.SetSiblingIndex(name.transform.GetSiblingIndex());
            var plateAccent = Image(speakerPlate.transform, "Accent", Blood);
            Rect(plateAccent, new Vector2(0f, 0.5f), new Vector2(0f, 0.5f), new Vector2(0f, 0f), new Vector2(4f, 32f));

            var body = Text(dialogue, "BodyText", "", 29, Paper, TextAlignmentOptions.TopLeft);
            Rect(body, new Vector2(0f, 0f), new Vector2(0f, 0f), new Vector2(100f, 184f), new Vector2(1220f, 140f));
            body.lineSpacing = 12f;
            var bodyRole = body.GetComponent<Embers.UI.TMPFontRole>();
            if (bodyRole == null) bodyRole = body.gameObject.AddComponent<Embers.UI.TMPFontRole>();
            bodyRole.serif = true;
            bodyRole.title = false;

            var hint = Text(dialogue, "ContinueHint", "SPACE / 点击  继续", 11, Muted, TextAlignmentOptions.BottomRight);
            Rect(hint, new Vector2(1f, 0f), new Vector2(1f, 0f), new Vector2(-410f, 44f), new Vector2(300f, 24f));

            var portrait = dialogue.Find("PortraitFrame");
            if (portrait != null)
            {
                var portraitGroup = Group(portrait);
                portraitGroup.blocksRaycasts = false;
                Rect(portrait, new Vector2(1f, 0f), new Vector2(1f, 0f), new Vector2(-36f, 24f), new Vector2(380f, 570f));
            }

            var choices = dialogue.Find("Choices");
            if (choices != null)
            {
                Rect(choices, new Vector2(0f, 0f), new Vector2(0f, 0f), new Vector2(100f, 48f), new Vector2(1200f, 160f));
                for (int i = 0; i < 3; i++)
                {
                    var choice = choices.Find("Choice" + i);
                    if (choice == null) continue;
                    var image = choice.GetComponent<Image>();
                    if (image != null) image.color = new Color(0.055f, 0.067f, 0.068f, 0.84f);
                    var button = choice.GetComponent<Button>();
                    if (button != null)
                    {
                        var colors = button.colors;
                        colors.normalColor = Color.white;
                        colors.highlightedColor = new Color(1f, 0.91f, 0.74f, 1f);
                        colors.selectedColor = colors.highlightedColor;
                        button.colors = colors;
                    }
                }
            }
        }

        private static void MoveIfNeeded(Transform oldParent, Transform newParent, string name)
        {
            var child = oldParent.Find(name);
            if (child != null) child.SetParent(newParent, false);
        }

        private static Transform FindDeep(Transform root, string name)
        {
            foreach (var child in root.GetComponentsInChildren<Transform>(true))
                if (child.name == name) return child;
            return null;
        }

        private static RectTransform Child(Transform parent, string name)
        {
            var child = parent.Find(name) as RectTransform;
            if (child != null) return child;
            var go = new GameObject(name, typeof(RectTransform));
            child = go.GetComponent<RectTransform>();
            child.SetParent(parent, false);
            return child;
        }

        private static Image Image(Transform parent, string name, Color color)
        {
            var child = Child(parent, name);
            var image = child.GetComponent<Image>();
            if (image == null) image = child.gameObject.AddComponent<Image>();
            image.color = color;
            image.raycastTarget = false;
            return image;
        }

        private static TMP_Text Text(Transform parent, string name, string value, float size, Color color, TextAlignmentOptions alignment)
        {
            var child = Child(parent, name);
            var text = child.GetComponent<TMP_Text>();
            if (text == null) text = child.gameObject.AddComponent<TextMeshProUGUI>();
            text.text = value;
            text.fontSize = size;
            text.color = color;
            text.alignment = alignment;
            text.raycastTarget = false;
            return text;
        }

        private static CanvasGroup Group(Transform target)
        {
            var group = target.GetComponent<CanvasGroup>();
            if (group == null) group = target.gameObject.AddComponent<CanvasGroup>();
            return group;
        }

        private static void Stretch(Component component, float margin)
        {
            var rect = component.transform as RectTransform;
            rect.anchorMin = Vector2.zero;
            rect.anchorMax = Vector2.one;
            rect.pivot = new Vector2(0.5f, 0.5f);
            rect.offsetMin = new Vector2(margin, 0f);
            rect.offsetMax = new Vector2(-margin, 0f);
        }

        private static void Rect(Component component, Vector2 anchorMin, Vector2 anchorMax, Vector2 position, Vector2 size)
        {
            Rect(component, anchorMin, anchorMax, position, size, new Vector2(anchorMin.x, anchorMin.y));
        }

        private static void Rect(Component component, Vector2 anchorMin, Vector2 anchorMax, Vector2 position, Vector2 size, Vector2 pivot)
        {
            var rect = component.transform as RectTransform;
            rect.anchorMin = anchorMin;
            rect.anchorMax = anchorMax;
            rect.pivot = pivot;
            rect.anchoredPosition = position;
            rect.sizeDelta = size;
            rect.localScale = Vector3.one;
        }
    }
}
