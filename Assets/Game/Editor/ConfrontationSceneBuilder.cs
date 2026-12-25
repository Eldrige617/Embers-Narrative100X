using System;
using System.Collections.Generic;
using System.IO;
using Embers.Confrontation;
using TMPro;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace Embers.Editor
{
    /// <summary>
    /// Editor-only construction utility. It saves ordinary prefabs, ScriptableObjects and .unity files.
    /// Nothing in the playable scenes builds cards, maps or UI at runtime.
    /// </summary>
    public static class ConfrontationSceneBuilder
    {
        private const string Root = "Assets/Game/Confrontation";
        private const string DataDir = Root + "/Data";
        private const string PrefabDir = Root + "/Prefabs";
        private const string SceneDir = "Assets/Game/Scenes/Confrontation";
        private const string CardPrefabPath = PrefabDir + "/EvidenceCard.prefab";
        private const string UIPrefabPath = PrefabDir + "/ConfrontationUI.prefab";

        private static readonly Color Ink = new Color(0.035f, 0.047f, 0.060f, 0.94f);
        private static readonly Color Panel = new Color(0.055f, 0.070f, 0.083f, 0.91f);
        private static readonly Color Paper = new Color(0.91f, 0.90f, 0.84f, 1f);
        private static readonly Color Muted = new Color(0.58f, 0.63f, 0.65f, 1f);
        private static readonly Color Amber = new Color(0.92f, 0.61f, 0.29f, 1f);
        private static readonly Color Teal = new Color(0.34f, 0.76f, 0.67f, 1f);

        private static readonly string[] EvidenceIds = { "letter", "ledger", "tape", "receipt", "tip", "roster", "revolver" };
        private static readonly string[] EvidenceNames = { "密信", "账本", "磁带", "收条", "告密信", "花名册", "旧左轮" };
        private static readonly string[] EvidenceCategories = { "旧案书证", "资金记录", "声音证据", "交易凭证", "匿名材料", "人员关系", "父亲遗物 · 特殊" };
        private static readonly string[] EvidenceSources = { "山联旧宅", "赌档暗格", "旧店储物间", "停车场旧车位", "医院门房", "联记旧仓", "沈烬随身" };
        private static readonly string[] EvidenceDescriptions = {
            "周伯写给中间人的密信，提到雨夜行动与清理门户。纸张和署名可以证明背叛并非临时起意。",
            "记录山联资金流向和周伯长期抽成的旧账本。单页不足以定罪，但能与收条、花名册互相印证。",
            "保留当年谈话的一盘磁带。它能补足密信没有记录的部分，是建立证据链、压住周伯的关键。",
            "带有私章与日期的收条。鬼哥认得这个印记，因此能迅速打破他的试探；也能辅助证明资金交易。",
            "一封提前告密的信。它证明有人预先知道行动，但来源不明，单独出示甚至可能让周伯反咬。",
            "记录旧帮派成员、联络人和代号的花名册。适合补齐人物关系，让账本和密信不再只是零散纸片。",
            "父亲留下的旧左轮。它不是普通证据：可以交给梁警官表示选择法治，也可以在终章终止对峙、走向私刑。"
        };

        [MenuItem("Embers/Confrontation/Build Editable Scenes")]
        public static void Build()
        {
            var active = SceneManager.GetActiveScene();
            if (active.IsValid() && active.isDirty)
                throw new InvalidOperationException("请先保存当前场景，再构建对峙场景。构建已取消，未修改项目。");

            EnsureFolder("Assets/Game", "Confrontation");
            EnsureFolder(Root, "Data");
            EnsureFolder(Root, "Prefabs");
            EnsureFolder("Assets/Game/Scenes", "Confrontation");

            BuildCardPrefab();
            BuildUIPrefab();
            var ghost = BuildGhostDefinition();
            var liang = BuildLiangDefinition();
            var zhou = BuildZhouDefinition();
            AssetDatabase.SaveAssets();

            BuildScene(ghost, "bg_parking", "char_gui_portrait", "Characters", new Vector2(1060, 170), new Vector2(450, 500));
            BuildScene(liang, "bg_hospital", "char_liang", "Characters", new Vector2(1080, 135), new Vector2(410, 535));
            BuildScene(zhou, "bg_hostile_warehouse", "char_zhou_portrait", "Portraits", new Vector2(1050, 145), new Vector2(470, 525));
            AppendBuildSettings();
            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();
            Debug.Log("[Confrontation] 三个可编辑场景、UI 预制体、七张实体卡牌与三份规则资产已保存。");
        }

        private static void BuildCardPrefab()
        {
            var root = CreateUI("EvidenceCard", null);
            var rt = root.GetComponent<RectTransform>();
            rt.sizeDelta = new Vector2(250, 250);
            var background = AddImage(root, new Color(0.72f, 0.65f, 0.50f, 0.98f));
            var button = root.AddComponent<Button>();
            button.targetGraphic = background;
            ConfigureButton(button, Amber);
            var view = root.AddComponent<EvidenceCardView>();
            view.background = background;
            view.button = button;

            var stripe = CreateUI("Accent", root.transform);
            TopLeft(stripe.GetComponent<RectTransform>(), 0, 0, 7, 250);
            AddImage(stripe, Amber).raycastTarget = false;
            var topRule = CreateUI("Paper Rule", root.transform);
            TopLeft(topRule.GetComponent<RectTransform>(), 20, 127, 208, 2);
            AddImage(topRule, new Color(0.25f, 0.18f, 0.11f, 0.55f)).raycastTarget = false;

            var iconObject = CreateUI("Evidence Icon", root.transform);
            TopLeft(iconObject.GetComponent<RectTransform>(), 22, 20, 86, 86);
            var icon = AddImage(iconObject, Color.white);
            icon.preserveAspect = true;
            icon.raycastTarget = false;
            view.icon = icon;
            var number = AddText("Shortcut", root.transform, "", 19, Muted, TextAlignmentOptions.TopRight);
            TopLeft(number.rectTransform, 174, 20, 50, 30);
            var name = AddText("Evidence Name", root.transform, "证据", 32, Paper, TextAlignmentOptions.TopLeft);
            TopLeft(name.rectTransform, 22, 140, 205, 46);
            view.nameText = name;
            var category = AddText("Category", root.transform, "证物", 19, Amber, TextAlignmentOptions.TopLeft);
            TopLeft(category.rectTransform, 22, 184, 205, 28);
            view.categoryText = category;
            var status = AddText("Status", root.transform, "可出示", 18, Teal, TextAlignmentOptions.TopLeft);
            TopLeft(status.rectTransform, 22, 217, 205, 26);
            view.statusText = status;

            var overlay = CreateUI("Used Overlay", root.transform);
            Stretch(overlay.GetComponent<RectTransform>());
            AddImage(overlay, new Color(0.08f, 0.025f, 0.018f, 0.78f)).raycastTarget = false;
            var used = AddText("Used Label", overlay.transform, "已 出 示", 28, Paper, TextAlignmentOptions.Center);
            Stretch(used.rectTransform);
            used.rectTransform.localRotation = Quaternion.Euler(0, 0, -17);
            view.usedOverlay = overlay;
            overlay.SetActive(false);

            PrefabUtility.SaveAsPrefabAsset(root, CardPrefabPath);
            UnityEngine.Object.DestroyImmediate(root);
        }

        private static void BuildUIPrefab()
        {
            var root = CreateUI("ConfrontationUI", null);
            var canvas = root.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvas.sortingOrder = 20;
            var scaler = root.AddComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1600, 900);
            scaler.matchWidthOrHeight = 0.5f;
            root.AddComponent<GraphicRaycaster>();
            var ui = root.AddComponent<ConfrontationUI>();

            var topBand = CreateUI("Top Band", root.transform);
            TopLeft(topBand.GetComponent<RectTransform>(), 0, 0, 1600, 98);
            AddImage(topBand, new Color(Ink.r, Ink.g, Ink.b, 0.82f)).raycastTarget = false;
            var stage = AddText("Stage Title", topBand.transform, "", 24, Amber, TextAlignmentOptions.TopLeft);
            TopLeft(stage.rectTransform, 48, 17, 560, 34);
            stage.gameObject.SetActive(false);
            ui.stageTitleText = stage;
            var opponent = AddText("Opponent Name", topBand.transform, "对手", 38, Paper, TextAlignmentOptions.TopLeft);
            TopLeft(opponent.rectTransform, 48, 23, 600, 54);
            ui.opponentNameText = opponent;
            var mode = AddText("Mode", topBand.transform, "独立测试 · 不写入旧存档", 21, Amber, TextAlignmentOptions.TopRight);
            TopLeft(mode.rectTransform, 1040, 28, 500, 38);
            ui.modeText = mode;

            var psychologyLabel = AddText("Psychology Label", root.transform, "心理", 23, Paper, TextAlignmentOptions.TopLeft);
            TopLeft(psychologyLabel.rectTransform, 48, 118, 180, 38);
            ui.psychologyLabelText = psychologyLabel;
            var score = AddText("Score", root.transform, "0 / 50", 25, Teal, TextAlignmentOptions.TopRight);
            TopLeft(score.rectTransform, 700, 116, 280, 40);
            ui.scoreText = score;
            var barBack = CreateUI("Psychology Bar", root.transform);
            TopLeft(barBack.GetComponent<RectTransform>(), 48, 162, 932, 13);
            AddImage(barBack, new Color(0.16f, 0.19f, 0.20f, 0.95f)).raycastTarget = false;
            var fillObject = CreateUI("Fill", barBack.transform);
            Stretch(fillObject.GetComponent<RectTransform>());
            var fill = AddImage(fillObject, Teal);
            fill.sprite = AssetDatabase.GetBuiltinExtraResource<Sprite>("UI/Skin/UISprite.psd");
            fill.type = Image.Type.Filled;
            fill.fillMethod = Image.FillMethod.Horizontal;
            fill.fillOrigin = 0;
            fill.fillAmount = 0;
            fill.raycastTarget = false;
            ui.psychologyFill = fill;
            var plays = AddText("Plays", root.transform, "剩余行动  2 / 2", 21, Muted, TextAlignmentOptions.TopRight);
            TopLeft(plays.rectTransform, 1080, 117, 460, 40);
            ui.playsText = plays;

            var dialoguePanel = CreateUI("Dialogue Panel", root.transform);
            TopLeft(dialoguePanel.GetComponent<RectTransform>(), 48, 207, 932, 184);
            AddImage(dialoguePanel, Panel).raycastTarget = false;
            var dialogue = AddText("Dialogue", dialoguePanel.transform, "开场台词", 29, Paper, TextAlignmentOptions.TopLeft);
            TopLeft(dialogue.rectTransform, 30, 20, 872, 144);
            dialogue.lineSpacing = 12;
            ui.dialogueText = dialogue;

            var reactionPanel = CreateUI("Evidence Detail Panel", root.transform);
            TopLeft(reactionPanel.GetComponent<RectTransform>(), 48, 405, 932, 150);
            AddImage(reactionPanel, new Color(0.07f, 0.075f, 0.068f, 0.92f)).raycastTarget = false;
            var detailTitle = AddText("Evidence Detail Title", reactionPanel.transform, "密信 / 旧案书证", 23, Amber, TextAlignmentOptions.TopLeft);
            TopLeft(detailTitle.rectTransform, 28, 12, 876, 32);
            ui.detailTitleText = detailTitle;
            var detailBody = AddText("Evidence Detail Body", reactionPanel.transform, "来源与说明", 19, Paper, TextAlignmentOptions.TopLeft);
            TopLeft(detailBody.rectTransform, 28, 47, 876, 73);
            detailBody.lineSpacing = 3;
            ui.detailBodyText = detailBody;
            var reaction = AddText("Reaction", reactionPanel.transform, "悬停查看证物，点击或按 1–7 出示。", 18, Muted, TextAlignmentOptions.TopLeft);
            TopLeft(reaction.rectTransform, 28, 123, 876, 24);
            ui.reactionText = reaction;

            var briefcase = CreateUI("Briefcase", root.transform);
            TopLeft(briefcase.GetComponent<RectTransform>(), 210, 555, 1180, 443);
            var caseImage = AddImage(briefcase, Color.white);
            caseImage.sprite = LoadSprite("Assets/Game/Art/Backgrounds/briefcase_noir.png");
            caseImage.preserveAspect = true;
            caseImage.raycastTarget = false;

            var cardFan = CreateUI("Card Fan", root.transform);
            TopLeft(cardFan.GetComponent<RectTransform>(), 0, 0, 1600, 900);
            var cardPrefab = AssetDatabase.LoadAssetAtPath<GameObject>(CardPrefabPath);
            var cards = new EvidenceCardView[7];
            int[] layerOrder = { 0, 6, 1, 5, 2, 4, 3 };
            float[] angles = { -12, -8, -4, 0, 4, 8, 12 };
            for (int layer = 0; layer < layerOrder.Length; layer++)
            {
                int i = layerOrder[layer];
                var instance = (GameObject)PrefabUtility.InstantiatePrefab(cardPrefab, cardFan.transform);
                instance.name = "Card_" + EvidenceIds[i];
                float x = 210 + i * 155;
                float y = 620 + Mathf.Abs(i - 3) * 6;
                var cardRect = instance.GetComponent<RectTransform>();
                FanLayout(cardRect, x, y, 250, 250, angles[i]);
                var view = instance.GetComponent<EvidenceCardView>();
                view.evidenceId = EvidenceIds[i];
                view.category = EvidenceCategories[i];
                view.source = EvidenceSources[i];
                view.description = EvidenceDescriptions[i];
                view.nameText.text = EvidenceNames[i];
                view.categoryText.text = EvidenceCategories[i];
                view.darkCard = i == 2 || i == 6;
                view.availableColor = view.darkCard ? new Color(0.13f, 0.14f, 0.14f, 0.98f) :
                    i % 2 == 0 ? new Color(0.74f, 0.67f, 0.52f, 0.98f) : new Color(0.64f, 0.56f, 0.41f, 0.98f);
                view.fanConfigured = true;
                view.fanPosition = cardRect.anchoredPosition;
                view.fanAngle = angles[i];
                view.fanSiblingIndex = layer;
                var shortcut = instance.transform.Find("Shortcut").GetComponent<TMP_Text>();
                shortcut.text = (i + 1).ToString();
                string iconPath = EvidenceIds[i] == "tape" ? "Assets/Game/Art/Props/tape.png" :
                    EvidenceIds[i] == "revolver" ? "Assets/Game/Art/Props/gun.png" : "Assets/Game/Art/Props/papers.png";
                view.icon.sprite = LoadSprite(iconPath);
                cards[i] = view;
            }
            ui.cards = cards;

            var frontLip = CreateUI("Briefcase Controls", root.transform);
            TopLeft(frontLip.GetComponent<RectTransform>(), 0, 852, 1600, 48);
            AddImage(frontLip, new Color(0.025f, 0.020f, 0.018f, 0.68f)).raycastTarget = false;
            var caseLabel = AddText("Case Label", frontLip.transform, "证物公文包", 18, Amber, TextAlignmentOptions.TopLeft);
            TopLeft(caseLabel.rectTransform, 48, 10, 320, 30);
            var hint = AddText("Keyboard Hint", frontLip.transform, "悬停查看  ·  点击或数字键出示", 18, Muted, TextAlignmentOptions.Center);
            TopLeft(hint.rectTransform, 500, 10, 480, 30);
            ui.finishButton = MakeButton(frontLip.transform, "Finish", "结束对峙", 1130, 3, 180, 42, out _);
            ui.resetButton = MakeButton(frontLip.transform, "Reset", "重开  R", 1330, 3, 180, 42, out _);

            BuildResultPanel(root.transform, ui);
            PrefabUtility.SaveAsPrefabAsset(root, UIPrefabPath);
            UnityEngine.Object.DestroyImmediate(root);
        }

        private static void BuildResultPanel(Transform parent, ConfrontationUI ui)
        {
            var result = CreateUI("Result Panel", parent);
            Stretch(result.GetComponent<RectTransform>());
            AddImage(result, new Color(0.01f, 0.015f, 0.02f, 0.84f));
            ui.resultPanel = result;
            var modal = CreateUI("Modal", result.transform);
            Center(modal.GetComponent<RectTransform>(), 1000, 580);
            AddImage(modal, new Color(0.055f, 0.07f, 0.08f, 0.99f)).raycastTarget = false;
            var line = CreateUI("Accent", modal.transform);
            TopLeft(line.GetComponent<RectTransform>(), 0, 0, 8, 580);
            AddImage(line, Amber).raycastTarget = false;
            var title = AddText("Result Title", modal.transform, "对峙成立", 43, Paper, TextAlignmentOptions.TopLeft);
            TopLeft(title.rectTransform, 55, 42, 870, 64);
            ui.resultTitleText = title;
            var body = AddText("Result Body", modal.transform, "结果", 27, Paper, TextAlignmentOptions.TopLeft);
            TopLeft(body.rectTransform, 55, 127, 870, 170);
            body.lineSpacing = 10;
            ui.resultBodyText = body;
            var resultHint = AddText("Result Hint", modal.transform, "提示", 21, Muted, TextAlignmentOptions.TopLeft);
            TopLeft(resultHint.rectTransform, 55, 312, 870, 80);
            ui.resultHintText = resultHint;

            ui.cooperateButton = MakeButton(modal.transform, "Cooperate", "交出证据，配合警方", 55, 440, 270, 64, out var cooperateText);
            ui.cooperateButtonText = cooperateText;
            ui.revengeButton = MakeButton(modal.transform, "Revenge", "举起左轮，私刑复仇", 365, 440, 270, 64, out _);
            ui.betrayButton = MakeButton(modal.transform, "Betray", "出卖同伴，独自离场", 675, 440, 270, 64, out _);
            ui.nextButton = MakeButton(modal.transform, "Next", "继续下一场对峙", 365, 440, 270, 64, out var nextText);
            ui.nextButtonText = nextText;
            var footer = AddText("Footer", modal.transform, "证据链 · 你的选择将改变后续结局", 17, Muted, TextAlignmentOptions.Center);
            TopLeft(footer.rectTransform, 55, 530, 890, 28);
            result.SetActive(false);
        }

        private static ConfrontationDefinition BuildGhostDefinition()
        {
            var d = Definition("Ghost", "ghost", "鬼哥", "第一章 · 停车场", "动摇", "Confrontation_01_Ghost", "Confrontation_02_Liang", 50, 2,
                "鬼哥拦在车灯照不到的地方。\n“山联的事，你知道多少？别拿听来的话试我。”",
                "鬼哥移开视线，终于松口：周伯最近清过一批旧账，也在找那盘磁带。\n他愿意替你传一次话，但仅此而已。",
                "鬼哥冷笑了一声。\n“这些东西只能证明你翻过旧纸，不能证明你明白当年发生了什么。”",
                "confrontation_ghost_success", "confrontation_ghost_failure");
            d.reactions = new[]
            {
                Reaction("letter", -20, "“一封旧信？连谁递的、谁收的都说不清。”"),
                Reaction("ledger", 20, "鬼哥认出账本的标记，神色略微一变。"),
                Reaction("tape", 30, "“这盘带子……你从哪儿拿到的？”他的声音低了下来。"),
                Reaction("receipt", 50, "收条上的私章让鬼哥沉默。那是只有当年在场的人才会认得的印记。", true, false, "ghost_receipt_confirmed"),
                Reaction("tip", 10, "告密信能佐证时间，但鬼哥仍在观察你的动机。"),
                Reaction("roster", 15, "花名册补上了几个名字，鬼哥开始重新衡量你掌握的东西。"),
                Reaction("revolver", -25, "鬼哥盯住你的枪口：“如果你只会这个，我们没什么好谈。”")
            };
            return d;
        }

        private static ConfrontationDefinition BuildLiangDefinition()
        {
            var d = Definition("Liang", "liang", "梁警官", "第二章 · 医院", "认可", "Confrontation_02_Liang", "Confrontation_03_Zhou", 70, 3,
                "梁警官没有伸手，只把桌上的录音笔转向你。\n“我不需要一个复仇故事。我需要能站得住的证据，也需要你活着走出这里。”",
                "梁警官合上记录本：“证据链够了。我们会提前布场，但你要答应我，把最后一步交给法律。”\n警方支援已就位。",
                "梁警官摇了摇头：“动机我懂，但这些东西还不足以让我拿整队人的安全下注。”",
                "confrontation_liang_success", "confrontation_liang_failure");
            d.reactions = new[]
            {
                Reaction("letter", 20, "密信交代了背叛的起点。梁警官记下时间与署名。", true),
                Reaction("ledger", 25, "账目可以追查资金流。梁警官将账本列入正式证物。", true),
                Reaction("tape", 35, "磁带补上了口供无法替代的一环。梁警官终于点头。", true, false, "tape_verified"),
                Reaction("receipt", 10, "收条是辅助材料，可以佐证交易发生。", true),
                Reaction("tip", 5, "告密信能说明有人提前布局，但证明力有限。", true),
                Reaction("roster", 15, "花名册让涉案人员关系变得清楚。", true),
                Reaction("revolver", 10, "你把父亲的旧左轮推过桌面。梁警官第一次相信，你可能真的想走出仇恨。", false, true, "liang_revolver_received")
            };
            return d;
        }

        private static ConfrontationDefinition BuildZhouDefinition()
        {
            var d = Definition("Zhou", "zhou", "周伯", "终章 · 仓库", "压制", "Confrontation_03_Zhou", "Confrontation_01_Ghost", 75, 3,
                "周伯坐在灯下，仿佛仍在等一个来认错的晚辈。\n“阿烬，拿几张纸来，就以为能把旧账翻过来？”",
                "你逐件补齐证据链。周伯第一次没有接话。\n外面的雨声里，已经有另一组人抵达。现在，轮到你决定怎样结束。",
                "周伯把纸推了回来：“碎片拼不成真相。你和你父亲一样，总把勇气误当成筹码。”",
                "confrontation_zhou_success", "confrontation_zhou_failure");
            d.reactions = new[]
            {
                Reaction("letter", 20, "密信揭出背叛的起点。周伯的手指停在桌面上。"),
                Reaction("ledger", 25, "账本把资金流与旧案连到了一起。"),
                Reaction("tape", 40, "磁带里的声音落下，仓库里只剩雨声。周伯无法再用沉默否认。", false, false, "zhou_heard_tape"),
                Reaction("receipt", 10, "收条补强了交易事实，但还不足以压住他。"),
                Reaction("tip", -10, "“告密？”周伯笑了，“你最信的人，未必没写过类似的东西。”"),
                Reaction("roster", 20, "花名册让在场者与受益者一一对应。"),
                Reaction("revolver", 0, "你举起左轮。证据对峙在这一刻终止，私刑取代了你原本想走的路。", false, false, "", "ending_b1")
            };
            return d;
        }

        private static ConfrontationDefinition Definition(string file, string id, string opponent, string stage, string psychology,
            string sceneName, string nextScene, int target, int plays, string opening, string success, string failure,
            string successFlag, string failureFlag)
        {
            string path = DataDir + "/Confrontation_" + file + ".asset";
            var d = AssetDatabase.LoadAssetAtPath<ConfrontationDefinition>(path);
            if (d == null)
            {
                d = ScriptableObject.CreateInstance<ConfrontationDefinition>();
                AssetDatabase.CreateAsset(d, path);
            }
            d.opponentId = id;
            d.opponentName = opponent;
            d.stageTitle = stage;
            d.psychologyLabel = psychology;
            d.sceneName = sceneName;
            d.nextSceneName = nextScene;
            d.targetScore = target;
            d.maxPlays = plays;
            d.openingText = opening;
            d.successText = success;
            d.failureText = failure;
            d.successFlag = successFlag;
            d.failureFlag = failureFlag;
            EditorUtility.SetDirty(d);
            return d;
        }

        private static EvidenceReaction Reaction(string id, int delta, string response, bool submit = false,
            bool revolver = false, string flag = "", string ending = "")
        {
            return new EvidenceReaction
            {
                evidenceId = id, delta = delta, response = response, submitEvidence = submit,
                submitRevolver = revolver, setFlag = flag, immediateEndingFlag = ending
            };
        }

        private static void BuildScene(ConfrontationDefinition definition, string backgroundName, string portraitName,
            string portraitFolder, Vector2 portraitPosition, Vector2 portraitSize)
        {
            var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            var cameraObject = new GameObject("Main Camera");
            cameraObject.tag = "MainCamera";
            var camera = cameraObject.AddComponent<Camera>();
            camera.orthographic = true;
            camera.clearFlags = CameraClearFlags.SolidColor;
            camera.backgroundColor = Ink;
            cameraObject.transform.position = new Vector3(0, 0, -10);
            cameraObject.AddComponent<AudioListener>();

            var eventSystem = new GameObject("EventSystem");
            eventSystem.AddComponent<EventSystem>();
            eventSystem.AddComponent<StandaloneInputModule>();
            // 控制器 Awake 会在独立测试时启用；正式剧情切场沿用原项目的 EventSystem。
            eventSystem.SetActive(false);

            var stage = CreateUI("Stage", null);
            var stageCanvas = stage.AddComponent<Canvas>();
            stageCanvas.renderMode = RenderMode.ScreenSpaceOverlay;
            stageCanvas.sortingOrder = 0;
            var scaler = stage.AddComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1600, 900);
            scaler.matchWidthOrHeight = 0.5f;
            var bg = CreateUI("Background", stage.transform);
            Stretch(bg.GetComponent<RectTransform>());
            var bgImage = AddImage(bg, Color.white);
            bgImage.sprite = LoadSprite("Assets/Game/Art/Backgrounds/" + backgroundName + ".png");
            bgImage.preserveAspect = false;
            bgImage.raycastTarget = false;
            var shade = CreateUI("Readability Shade", stage.transform);
            Stretch(shade.GetComponent<RectTransform>());
            AddImage(shade, new Color(0.01f, 0.02f, 0.025f, 0.44f)).raycastTarget = false;
            var portrait = CreateUI("Opponent Portrait", stage.transform);
            TopLeft(portrait.GetComponent<RectTransform>(), portraitPosition.x, portraitPosition.y, portraitSize.x, portraitSize.y);
            var portraitImage = AddImage(portrait, Color.white);
            portraitImage.sprite = LoadSprite("Assets/Game/Art/" + portraitFolder + "/" + portraitName + ".png");
            portraitImage.preserveAspect = true;
            portraitImage.raycastTarget = false;

            var uiPrefab = AssetDatabase.LoadAssetAtPath<GameObject>(UIPrefabPath);
            var uiInstance = (GameObject)PrefabUtility.InstantiatePrefab(uiPrefab);
            uiInstance.name = "ConfrontationUI";
            var ui = uiInstance.GetComponent<ConfrontationUI>();

            var manager = new GameObject("ConfrontationManager");
            var controller = manager.AddComponent<ConfrontationController>();
            controller.definition = definition;
            controller.ui = ui;
            controller.testMode = true;
            controller.sfxSource = manager.AddComponent<AudioSource>();
            controller.sfxSource.playOnAwake = false;
            controller.cardSfx = AssetDatabase.LoadAssetAtPath<AudioClip>("Assets/Game/Audio/Confrontation/card-place-1.ogg");
            controller.cardHoverSfx = AssetDatabase.LoadAssetAtPath<AudioClip>("Assets/Game/Audio/Confrontation/card-slide-3.ogg");
            controller.successSfx = null;
            controller.failureSfx = null;
            controller.briefcaseOpenSfx = null;
            controller.revolverSfx = AssetDatabase.LoadAssetAtPath<AudioClip>("Assets/Game/Audio/gunshot.wav");
            controller.ambienceSource = manager.AddComponent<AudioSource>();
            controller.ambienceSource.playOnAwake = false;
            controller.ambienceSource.loop = true;
            controller.ambienceSource.volume = 0.20f;
            controller.ambienceLoop = AssetDatabase.LoadAssetAtPath<AudioClip>("Assets/Game/Audio/rain_loop.wav");

            string path = SceneDir + "/" + definition.sceneName + ".unity";
            if (!EditorSceneManager.SaveScene(scene, path))
                throw new IOException("场景保存失败：" + path);
            Debug.Log("[Confrontation] Saved editable scene: " + path);
        }

        private static void AppendBuildSettings()
        {
            var scenes = new List<EditorBuildSettingsScene>(EditorBuildSettings.scenes);
            string[] paths = {
                SceneDir + "/Confrontation_01_Ghost.unity",
                SceneDir + "/Confrontation_02_Liang.unity",
                SceneDir + "/Confrontation_03_Zhou.unity"
            };
            foreach (var path in paths)
            {
                if (!scenes.Exists(s => s.path == path)) scenes.Add(new EditorBuildSettingsScene(path, true));
            }
            EditorBuildSettings.scenes = scenes.ToArray();
        }

        private static Sprite LoadSprite(string path)
        {
            var sprite = AssetDatabase.LoadAssetAtPath<Sprite>(path);
            if (sprite == null) throw new FileNotFoundException("缺少 Sprite 素材，请确认导入类型：" + path);
            return sprite;
        }

        private static GameObject CreateUI(string name, Transform parent)
        {
            var go = new GameObject(name, typeof(RectTransform));
            if (parent != null) go.transform.SetParent(parent, false);
            return go;
        }

        private static Image AddImage(GameObject go, Color color)
        {
            var image = go.AddComponent<Image>();
            image.color = color;
            return image;
        }

        private static TMP_Text AddText(string name, Transform parent, string value, float size, Color color,
            TextAlignmentOptions alignment)
        {
            var go = CreateUI(name, parent);
            var text = go.AddComponent<TextMeshProUGUI>();
            text.text = value;
            text.fontSize = size;
            text.color = color;
            text.alignment = alignment;
            text.enableWordWrapping = true;
            text.raycastTarget = false;
            return text;
        }

        private static Button MakeButton(Transform parent, string name, string label, float x, float y, float width,
            float height, out TMP_Text labelText)
        {
            var go = CreateUI(name + " Button", parent);
            TopLeft(go.GetComponent<RectTransform>(), x, y, width, height);
            var image = AddImage(go, new Color(0.13f, 0.17f, 0.18f, 1f));
            var button = go.AddComponent<Button>();
            button.targetGraphic = image;
            ConfigureButton(button, Amber);
            labelText = AddText("Label", go.transform, label, 22, Paper, TextAlignmentOptions.Center);
            Stretch(labelText.rectTransform);
            return button;
        }

        private static void ConfigureButton(Button button, Color highlight)
        {
            var colors = button.colors;
            colors.normalColor = Color.white;
            colors.highlightedColor = new Color(1f, 0.90f, 0.72f, 1f);
            colors.pressedColor = new Color(0.78f, 0.70f, 0.56f, 1f);
            colors.selectedColor = colors.highlightedColor;
            colors.disabledColor = new Color(0.45f, 0.45f, 0.45f, 0.65f);
            button.colors = colors;
        }

        private static void FanLayout(RectTransform rt, float x, float y, float width, float height, float angle)
        {
            rt.anchorMin = new Vector2(0, 1);
            rt.anchorMax = new Vector2(0, 1);
            rt.pivot = new Vector2(0.5f, 0.5f);
            rt.anchoredPosition = new Vector2(x + width * 0.5f, -(y + height * 0.5f));
            rt.sizeDelta = new Vector2(width, height);
            rt.localRotation = Quaternion.Euler(0, 0, angle);
        }

        private static void TopLeft(RectTransform rt, float x, float y, float width, float height)
        {
            rt.anchorMin = new Vector2(0, 1);
            rt.anchorMax = new Vector2(0, 1);
            rt.pivot = new Vector2(0, 1);
            rt.anchoredPosition = new Vector2(x, -y);
            rt.sizeDelta = new Vector2(width, height);
        }

        private static void Center(RectTransform rt, float width, float height)
        {
            rt.anchorMin = new Vector2(0.5f, 0.5f);
            rt.anchorMax = new Vector2(0.5f, 0.5f);
            rt.pivot = new Vector2(0.5f, 0.5f);
            rt.anchoredPosition = Vector2.zero;
            rt.sizeDelta = new Vector2(width, height);
        }

        private static void Stretch(RectTransform rt)
        {
            rt.anchorMin = Vector2.zero;
            rt.anchorMax = Vector2.one;
            rt.pivot = new Vector2(0.5f, 0.5f);
            rt.offsetMin = Vector2.zero;
            rt.offsetMax = Vector2.zero;
        }

        private static void EnsureFolder(string parent, string name)
        {
            if (!AssetDatabase.IsValidFolder(parent + "/" + name)) AssetDatabase.CreateFolder(parent, name);
        }
    }
}

