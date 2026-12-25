using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Embers.Tests
{
    /// <summary>
    /// Fully standalone narrative whitebox. It deliberately does not use GameManager,
    /// StoryPlayer, UIRoot, save files, original art, or original scene flow.
    /// </summary>
    public sealed class WhiteboxNarrativeLab : MonoBehaviour
    {
        private enum Mode { Explore, Inspect, Dialogue, Tape, Ending }

        private static readonly Color Ink = new Color(0.035f, 0.055f, 0.085f);
        private static readonly Color Paper = new Color(0.88f, 0.91f, 0.91f);
        private static readonly Color Cyan = new Color(0.20f, 0.82f, 0.86f);
        private static readonly Color Amber = new Color(0.96f, 0.65f, 0.20f);
        private static readonly Color Red = new Color(0.88f, 0.26f, 0.30f);
        private static readonly Color Green = new Color(0.38f, 0.82f, 0.52f);

        private readonly bool[] clues = new bool[3];
        private readonly string[] clueTexts =
        {
            "纸纤维里有海盐：它不是从沈家书房来的，而是经过码头。",
            "残存印章属于周伯：这张纸把收货人与背叛者连在一起。",
            "日期是灭门当夜：时间证据能反驳‘只是普通账务’的说法。"
        };

        private Mode mode = Mode.Explore;
        private Transform player;
        private Camera labCamera;
        private Font uiFont;
        private Sprite pixel;
        private Texture2D panelTexture;
        private GUIStyle labelStyle;
        private GUIStyle smallStyle;
        private GUIStyle titleStyle;
        private GUIStyle buttonStyle;
        private GUIStyle panelStyle;
        private bool letterCollected;
        private bool tapeHeard;
        private bool trustChosen;
        private bool endingCooperate;
        private int trust = 40;
        private int nearest = -1;
        private string dialogueText = "";
        private string endingText = "";
        private string notice = "";
        private float noticeUntil;
        private int tapeLine = -1;
        private readonly string[] tapeLines =
        {
            "周伯：‘书房那扇门，是我让人留的。’",
            "陌生声音：‘沈家处理干净，码头以后归你。’",
            "沈烬：‘这不是传闻。这是能送到警署的声音。’"
        };

        public bool HasLetter { get { return letterCollected; } }
        public bool HasHeardTape { get { return tapeHeard; } }
        public int Trust { get { return trust; } }
        public string CurrentMode { get { return mode.ToString(); } }

        private void Start()
        {
            Application.targetFrameRate = 60;
            uiFont = Resources.Load<Font>("Fonts/Deng");
            if (uiFont == null) uiFont = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");

            labCamera = Camera.main;
            if (labCamera == null)
            {
                var cameraObject = new GameObject("Main Camera");
                cameraObject.tag = "MainCamera";
                labCamera = cameraObject.AddComponent<Camera>();
            }
            labCamera.orthographic = true;
            labCamera.orthographicSize = 6.1f;
            labCamera.clearFlags = CameraClearFlags.SolidColor;
            labCamera.backgroundColor = Ink;
            labCamera.transform.position = new Vector3(-11f, 3.1f, -10f);

            var texture = new Texture2D(1, 1, TextureFormat.RGBA32, false);
            texture.SetPixel(0, 0, Color.white);
            texture.Apply();
            pixel = Sprite.Create(texture, new Rect(0, 0, 1, 1), new Vector2(0.5f, 0.5f), 1f);
            panelTexture = new Texture2D(1, 1);
            panelTexture.SetPixel(0, 0, new Color(0.025f, 0.035f, 0.055f, 0.96f));
            panelTexture.Apply();

            BuildStreet();
            BuildPlayer();
            Notify("独立白盒已启动：不读取旧剧情与存档。", 4f);
        }

        private void BuildStreet()
        {
            RectSprite("Sky", new Vector2(0f, 3.4f), new Vector2(44f, 12f), new Color(0.055f, 0.085f, 0.13f), -100);
            for (int i = 0; i < 12; i++)
            {
                float x = -21f + i * 3.8f;
                float height = 4.5f + (i % 4) * 0.75f;
                RectSprite("Building_" + i, new Vector2(x, height * 0.5f + 0.25f), new Vector2(3.25f, height),
                    i % 2 == 0 ? new Color(0.10f, 0.15f, 0.21f) : new Color(0.13f, 0.18f, 0.24f), -80);
                for (int w = 0; w < 3; w++)
                {
                    RectSprite("Window", new Vector2(x - 0.85f + w * 0.85f, height - 1.2f), new Vector2(0.34f, 0.58f),
                        new Color(0.83f, 0.61f, 0.24f, 0.52f), -70);
                }
            }

            RectSprite("Pavement", new Vector2(0f, -0.15f), new Vector2(44f, 0.5f), new Color(0.20f, 0.25f, 0.29f), -20);
            RectSprite("Road", new Vector2(0f, -1.25f), new Vector2(44f, 1.7f), new Color(0.07f, 0.09f, 0.12f), -30);
            for (int i = 0; i < 18; i++)
                RectSprite("RoadMark", new Vector2(-21f + i * 2.5f, -1.3f), new Vector2(1.1f, 0.06f), new Color(0.64f, 0.66f, 0.58f), -10);

            for (int i = 0; i < 6; i++)
            {
                float x = -18f + i * 7.2f;
                RectSprite("LampPole", new Vector2(x, 2.4f), new Vector2(0.09f, 4.8f), new Color(0.37f, 0.43f, 0.46f), -15);
                RectSprite("Lamp", new Vector2(x, 4.75f), new Vector2(0.65f, 0.18f), Amber, -14);
            }

            for (int i = 0; i < 45; i++)
            {
                float x = -21f + (i * 7.37f % 42f);
                float y = 0.7f + (i * 3.11f % 6.5f);
                var rain = RectSprite("RainStreak", new Vector2(x, y), new Vector2(0.025f, 0.52f), new Color(0.38f, 0.65f, 0.72f, 0.32f), -5);
                rain.transform.rotation = Quaternion.Euler(0f, 0f, -16f);
            }

            WorldLabel("DistrictLabel", "临州 · 旧码头街区 / 1997", new Vector2(-11f, 5.15f), 0.065f, Paper);
            WorldLabel("WhiteboxLabel", "WHITEBOX  /  全部素材均为占位", new Vector2(-11f, 4.55f), 0.037f, Cyan);

            MakeStation(0, -7.5f, "储物箱", "密信检查", Amber);
            MakeStation(1, 0f, "录音机", "磁带聆听", Cyan);
            MakeStation(2, 7.5f, "阿七", "信任选择", Green);
            MakeStation(3, 15f, "仓库门", "结局条件", Red);

            RectSprite("LeftBoundary", new Vector2(-17f, 1.4f), new Vector2(0.2f, 3f), Red, 5);
            RectSprite("RightBoundary", new Vector2(18f, 1.4f), new Vector2(0.2f, 3f), Red, 5);
        }

        private void MakeStation(int index, float x, string title, string subtitle, Color color)
        {
            if (index == 2)
            {
                RectSprite("NPC_Aqi", new Vector2(x, 1.05f), new Vector2(0.85f, 1.9f), color, 10);
                RectSprite("NPC_Head", new Vector2(x, 2.25f), new Vector2(0.65f, 0.65f), color, 10);
            }
            else if (index == 3)
            {
                RectSprite("WarehouseDoor", new Vector2(x, 1.8f), new Vector2(2.2f, 3.6f), new Color(0.20f, 0.23f, 0.27f), 2);
                RectSprite("DoorMark", new Vector2(x, 1.8f), new Vector2(0.16f, 2.7f), color, 3);
            }
            else
            {
                RectSprite(index == 0 ? "EvidenceBox" : "TapeRecorder", new Vector2(x, 0.65f),
                    index == 0 ? new Vector2(1.45f, 1.05f) : new Vector2(1.25f, 0.85f), color, 10);
                RectSprite("PropDetail", new Vector2(x, 0.65f), new Vector2(0.62f, 0.12f), Ink, 11);
            }
            RectSprite("InteractionZone_" + index, new Vector2(x, 0.12f), new Vector2(3.5f, 0.07f), color, 4);
            WorldLabel("StationTitle_" + index, title, new Vector2(x, 3.35f), 0.06f, color);
            WorldLabel("StationSubtitle_" + index, subtitle, new Vector2(x, 2.85f), 0.037f, Paper);
        }

        private void BuildPlayer()
        {
            var root = new GameObject("Player_Whitebox");
            player = root.transform;
            player.position = new Vector3(-13f, 0f, 0f);
            var body = RectSprite("ShenJin_Body", new Vector2(0f, 1f), new Vector2(0.78f, 1.65f), Cyan, 20);
            body.transform.SetParent(player, false);
            var head = RectSprite("ShenJin_Head", new Vector2(0f, 2.05f), new Vector2(0.62f, 0.62f), Paper, 20);
            head.transform.SetParent(player, false);
            var label = WorldLabel("PlayerLabel", "沈烬 / 玩家", new Vector2(0f, 2.85f), 0.038f, Cyan);
            label.transform.SetParent(player, false);
        }

        private GameObject RectSprite(string name, Vector2 position, Vector2 size, Color color, int order)
        {
            var go = new GameObject(name);
            go.transform.position = new Vector3(position.x, position.y, 0f);
            go.transform.localScale = new Vector3(size.x, size.y, 1f);
            var renderer = go.AddComponent<SpriteRenderer>();
            renderer.sprite = pixel;
            renderer.color = color;
            renderer.sortingOrder = order;
            return go;
        }

        private TextMesh WorldLabel(string name, string text, Vector2 position, float characterSize, Color color)
        {
            var go = new GameObject(name);
            go.transform.position = new Vector3(position.x, position.y, 0f);
            var label = go.AddComponent<TextMesh>();
            label.text = text;
            label.font = uiFont;
            label.fontSize = 64;
            label.characterSize = characterSize;
            label.anchor = TextAnchor.MiddleCenter;
            label.alignment = TextAlignment.Center;
            label.color = color;
            var renderer = go.GetComponent<MeshRenderer>();
            renderer.sharedMaterial = uiFont.material;
            renderer.sortingOrder = 30;
            return label;
        }

        private void Update()
        {
            if (player == null) return;

            if (Input.GetKeyDown(KeyCode.R))
            {
                ResetPrototype();
                return;
            }

            switch (mode)
            {
                case Mode.Explore:
                    UpdateExplore();
                    break;
                case Mode.Inspect:
                    if (Input.GetKeyDown(KeyCode.Alpha1)) InspectClue(0);
                    if (Input.GetKeyDown(KeyCode.Alpha2)) InspectClue(1);
                    if (Input.GetKeyDown(KeyCode.Alpha3)) InspectClue(2);
                    if (Input.GetKeyDown(KeyCode.E) || Input.GetKeyDown(KeyCode.Escape)) ClosePanel();
                    break;
                case Mode.Dialogue:
                    if (!trustChosen)
                    {
                        if (Input.GetKeyDown(KeyCode.Alpha1)) ChooseTrust(true);
                        if (Input.GetKeyDown(KeyCode.Alpha2)) ChooseTrust(false);
                    }
                    else if (Input.GetKeyDown(KeyCode.E) || Input.GetKeyDown(KeyCode.Space) || Input.GetKeyDown(KeyCode.Escape)) ClosePanel();
                    break;
                case Mode.Tape:
                    if (Input.GetKeyDown(KeyCode.E) || Input.GetKeyDown(KeyCode.Escape)) FinishTape();
                    break;
                case Mode.Ending:
                    if (Input.GetKeyDown(KeyCode.R)) ResetPrototype();
                    if (Input.GetKeyDown(KeyCode.E) || Input.GetKeyDown(KeyCode.Escape)) ClosePanel();
                    break;
            }
        }

        private void UpdateExplore()
        {
            float direction = 0f;
            if (Input.GetKey(KeyCode.A) || Input.GetKey(KeyCode.LeftArrow)) direction -= 1f;
            if (Input.GetKey(KeyCode.D) || Input.GetKey(KeyCode.RightArrow)) direction += 1f;
            var position = player.position;
            position.x = Mathf.Clamp(position.x + direction * 5.2f * Time.deltaTime, -16.2f, 17.2f);
            player.position = position;

            float[] stations = { -7.5f, 0f, 7.5f, 15f };
            nearest = -1;
            float distance = 2.1f;
            for (int i = 0; i < stations.Length; i++)
            {
                float current = Mathf.Abs(position.x - stations[i]);
                if (current < distance)
                {
                    nearest = i;
                    distance = current;
                }
            }
            if (Input.GetKeyDown(KeyCode.E)) TryInteract();
        }

        private void LateUpdate()
        {
            if (labCamera == null || player == null) return;
            float x = Mathf.Clamp(player.position.x, -11f, 11f);
            var cameraPosition = labCamera.transform.position;
            cameraPosition.x = Mathf.Lerp(cameraPosition.x, x, 1f - Mathf.Exp(-5f * Time.deltaTime));
            labCamera.transform.position = cameraPosition;
        }

        public void TryInteract()
        {
            if (mode != Mode.Explore || nearest < 0) return;
            switch (nearest)
            {
                case 0:
                    mode = Mode.Inspect;
                    break;
                case 1:
                    StartCoroutine(PlayTape());
                    break;
                case 2:
                    mode = Mode.Dialogue;
                    dialogueText = trustChosen
                        ? "阿七：‘选择已经记下。按 R 可以重开这条时间线。’"
                        : letterCollected
                            ? "阿七：‘你手里的纸在发抖。你到底查到了什么？’"
                            : "阿七：‘你又在独自扛事。先告诉我，你查到了什么？’";
                    break;
                case 3:
                    TryEnding();
                    break;
            }
        }

        private void InspectClue(int index)
        {
            if (index < 0 || index >= clues.Length) return;
            clues[index] = true;
            notice = clueTexts[index];
            noticeUntil = Time.time + 8f;
            if (clues[0] && clues[1] && clues[2] && !letterCollected)
            {
                letterCollected = true;
                Notify("证据已形成：残破密信。现在可以去听磁带。", 5f);
            }
        }

        private IEnumerator PlayTape()
        {
            mode = Mode.Tape;
            tapeLine = 0;
            for (int i = 0; i < tapeLines.Length; i++)
            {
                tapeLine = i;
                yield return new WaitForSeconds(3.2f);
            }
            FinishTape();
        }

        private void FinishTape()
        {
            StopAllCoroutines();
            tapeHeard = true;
            tapeLine = -1;
            mode = Mode.Explore;
            Notify("磁带内容已记录。字幕暂代 VA，之后可直接替换为粤语配音。", 5f);
        }

        private void ChooseTrust(bool tellTruth)
        {
            if (trustChosen) return;
            trustChosen = true;
            trust = Mathf.Clamp(trust + (tellTruth ? 20 : -10), 0, 100);
            dialogueText = tellTruth
                ? "你把密信交给阿七看。她没有追问，只站到了你身旁。\n阿七：‘这次别一个人进去。’  信任 +20"
                : "你把密信收回衣袋。阿七退开半步。\n阿七：‘你还是不肯让我站在你背后。’  信任 -10";
        }

        private void TryEnding()
        {
            if (!letterCollected || !tapeHeard)
            {
                Notify("仓库门暂不判定：需要先完成密信检查与磁带聆听。", 4f);
                return;
            }
            mode = Mode.Ending;
            endingCooperate = trust >= 50;
            endingText = endingCooperate
                ? "分支测试：开门后，阿七与你同框。\n你留下证据，也留下了可以信任的人。\n\n结局倾向：法治 / 信任"
                : "分支测试：你独自推门，镜头仍停在背后。\n证据完整，但同行者没有进来。\n\n结局倾向：私刑 / 孤立";
        }

        private void ClosePanel()
        {
            StopAllCoroutines();
            if (mode == Mode.Tape) tapeHeard = true;
            tapeLine = -1;
            mode = Mode.Explore;
        }

        public void ResetPrototype()
        {
            StopAllCoroutines();
            mode = Mode.Explore;
            letterCollected = false;
            tapeHeard = false;
            trustChosen = false;
            endingCooperate = false;
            trust = 40;
            tapeLine = -1;
            nearest = -1;
            dialogueText = "";
            endingText = "";
            for (int i = 0; i < clues.Length; i++) clues[i] = false;
            if (player != null) player.position = new Vector3(-13f, 0f, 0f);
            Notify("已重置白盒：证据、信任、对话与玩家位置全部还原。", 4f);
        }

        private void Notify(string message, float duration)
        {
            notice = message;
            noticeUntil = Time.time + duration;
        }

        private void EnsureStyles()
        {
            if (labelStyle != null) return;
            labelStyle = new GUIStyle(GUI.skin.label) { font = uiFont, fontSize = 25, wordWrap = true, richText = true };
            labelStyle.normal.textColor = Paper;
            smallStyle = new GUIStyle(labelStyle) { fontSize = 19 };
            titleStyle = new GUIStyle(labelStyle) { fontSize = 34, fontStyle = FontStyle.Bold };
            buttonStyle = new GUIStyle(GUI.skin.button) { font = uiFont, fontSize = 23, alignment = TextAnchor.MiddleLeft };
            buttonStyle.normal.textColor = Paper;
            buttonStyle.hover.textColor = Amber;
            buttonStyle.active.textColor = Cyan;
            panelStyle = new GUIStyle(GUI.skin.box);
            panelStyle.normal.background = panelTexture;
            panelStyle.border = new RectOffset(0, 0, 0, 0);
        }

        private void OnGUI()
        {
            EnsureStyles();
            float scale = Mathf.Min(Screen.width / 1600f, Screen.height / 900f);
            float offsetX = (Screen.width - 1600f * scale) * 0.5f;
            float offsetY = (Screen.height - 900f * scale) * 0.5f;
            GUI.matrix = Matrix4x4.TRS(new Vector3(offsetX, offsetY, 0f), Quaternion.identity, new Vector3(scale, scale, 1f));

            GUI.Box(new Rect(24, 22, 1552, 88), GUIContent.none, panelStyle);
            GUI.Label(new Rect(48, 30, 980, 44), "余烬 / 叙事玩法白盒实验室", titleStyle);
            GUI.Label(new Rect(49, 73, 1100, 30), "A / D 行走    E 交互或关闭    数字键选择    R 重置整个测试", smallStyle);
            GUI.Label(new Rect(1220, 35, 320, 36), "信任  " + trust + " / 100", labelStyle);
            GUI.Label(new Rect(1220, 72, 320, 28), letterCollected ? "密信 ✓   磁带 " + (tapeHeard ? "✓" : "—") : "密信 —   磁带 " + (tapeHeard ? "✓" : "—"), smallStyle);

            string objective = !letterCollected ? "当前目标：检查储物箱中密信的三个细节" :
                !tapeHeard ? "当前目标：走到录音机旁，听完磁带" :
                !trustChosen ? "当前目标：与阿七交谈，决定是否坦白" :
                "当前目标：走到仓库门，测试当前分支";
            GUI.Box(new Rect(24, 122, 690, 50), GUIContent.none, panelStyle);
            GUI.Label(new Rect(42, 128, 660, 38), objective, smallStyle);

            if (mode == Mode.Explore && nearest >= 0)
            {
                string[] prompts = { "E  检查密信（需要观察 3 个细节）", "E  播放磁带（字幕模拟 VA）", "E  与阿七交谈（信任分支）", "E  推开仓库门（验证结局条件）" };
                GUI.Box(new Rect(330, 792, 940, 66), GUIContent.none, panelStyle);
                GUI.Label(new Rect(365, 804, 875, 44), prompts[nearest], labelStyle);
            }

            if (mode == Mode.Inspect) DrawInspection();
            if (mode == Mode.Dialogue) DrawDialogue();
            if (mode == Mode.Tape) DrawTape();
            if (mode == Mode.Ending) DrawEnding();

            if (Time.time < noticeUntil && !string.IsNullOrEmpty(notice) && mode != Mode.Tape)
            {
                GUI.Box(new Rect(235, 680, 1130, 88), GUIContent.none, panelStyle);
                GUI.Label(new Rect(260, 691, 1080, 66), notice, smallStyle);
            }
        }

        private void DrawInspection()
        {
            GUI.Box(new Rect(260, 220, 1080, 430), GUIContent.none, panelStyle);
            GUI.Label(new Rect(300, 245, 1000, 52), "物证检查 / 残破密信", titleStyle);
            GUI.Label(new Rect(300, 304, 980, 45), "不是点一下就得到道具：先亲自找出能支撑叙事的信息。", smallStyle);
            for (int i = 0; i < 3; i++)
            {
                string mark = clues[i] ? "✓" : (i + 1).ToString();
                string[] names = { "纸张与来源", "残存印章", "灭门当夜日期" };
                if (GUI.Button(new Rect(300, 365 + i * 68, 980, 54), mark + "    " + names[i], buttonStyle)) InspectClue(i);
            }
            GUI.Label(new Rect(300, 582, 980, 40), "已观察 " + CountClues() + " / 3    ·    E 暂时收起，之后可继续", smallStyle);
        }

        private int CountClues()
        {
            int count = 0;
            for (int i = 0; i < clues.Length; i++) if (clues[i]) count++;
            return count;
        }

        private void DrawDialogue()
        {
            GUI.Box(new Rect(185, 490, 1230, 330), GUIContent.none, panelStyle);
            GUI.Label(new Rect(225, 515, 1140, 46), "阿七 / 信任不是数值按钮，而是你是否交付脆弱", titleStyle);
            GUI.Label(new Rect(225, 580, 1140, 100), dialogueText, labelStyle);
            if (!trustChosen)
            {
                if (GUI.Button(new Rect(225, 704, 550, 70), "1  坦白：把密信给阿七看", buttonStyle)) ChooseTrust(true);
                if (GUI.Button(new Rect(815, 704, 550, 70), "2  隐瞒：继续独自承担", buttonStyle)) ChooseTrust(false);
            }
            else GUI.Label(new Rect(225, 728, 1100, 45), "E 返回街区    ·    现在去仓库门验证分支", smallStyle);
        }

        private void DrawTape()
        {
            GUI.Box(new Rect(220, 510, 1160, 230), GUIContent.none, panelStyle);
            GUI.Label(new Rect(260, 535, 1080, 44), "录音磁带 / 粤语 VA 占位测试", titleStyle);
            string line = tapeLine >= 0 && tapeLine < tapeLines.Length ? tapeLines[tapeLine] : "";
            GUI.Label(new Rect(260, 605, 1080, 70), line, labelStyle);
            GUI.Label(new Rect(260, 690, 1080, 30), "E 结束聆听并记录内容    ·    当前为字幕，不宣称已有配音", smallStyle);
        }

        private void DrawEnding()
        {
            GUI.Box(new Rect(255, 235, 1090, 410), GUIContent.none, panelStyle);
            GUI.Label(new Rect(300, 270, 1000, 56), endingCooperate ? "有人与你同行" : "仍然独自复仇", titleStyle);
            GUI.Label(new Rect(300, 360, 980, 150), endingText, labelStyle);
            GUI.Label(new Rect(300, 550, 980, 54), "R 一键重开，可改选另一条信任路线。E 返回街区。", smallStyle);
        }

#if UNITY_EDITOR
        public void DebugMoveToStation(int index)
        {
            float[] stations = { -7.5f, 0f, 7.5f, 15f };
            if (index < 0 || index >= stations.Length || player == null) return;
            player.position = new Vector3(stations[index], 0f, 0f);
            nearest = index;
        }

        public void DebugInspectAll()
        {
            for (int i = 0; i < clues.Length; i++) InspectClue(i);
        }

        public void DebugChooseTrust(bool value)
        {
            ChooseTrust(value);
        }

        public string DebugSnapshot()
        {
            return "mode=" + mode + "; letter=" + letterCollected + "; tape=" + tapeHeard +
                   "; trust=" + trust + "; trustChosen=" + trustChosen + "; playerX=" +
                   (player != null ? player.position.x.ToString("F1") : "null");
        }
#endif
    }
}
