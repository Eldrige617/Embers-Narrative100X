// ============================================================
// 《余烬》EMBERS · Unity 2D 叙事原型
// 文件：UIRoot.cs
// 职责：常驻 UI 根：查找并持有标题/HUD/对话/证据/暂停/结局/Toast/黑幕。
// 说明：DontDestroyOnLoad；所有面板切换都集中在这里。
// ============================================================
using Embers.Core;
using Embers.Data;
using UnityEngine;

namespace Embers.UI
{
    /// <summary>
    /// 常驻 UI 根节点。所有面板都是它的子物体，切场景不销毁。
    /// 通过子物体名称查找面板，避免在预制体里维护大量序列化引用。
    /// </summary>
    public class UIRoot : MonoBehaviour
    {
        // 常驻 UI 单例；切场景后仍然存在。
        public static UIRoot Instance { get; private set; }

        // 面板引用用属性暴露，其他系统只读；切换统一走 ShowXxx。
        public GameObject TitlePanel { get; private set; }
        public GameObject HUDPanel { get; private set; }
        public GameObject DialoguePanel { get; private set; }
        public GameObject EvidencePanel { get; private set; }
        public GameObject PausePanel { get; private set; }
        public GameObject EndingPanel { get; private set; }

        public HUDUI HUD { get; private set; }
        public DialogueUI Dialogue { get; private set; }
        public EvidenceUI Evidence { get; private set; }
        public PauseUI Pause { get; private set; }
        public ToastUI ToastUI { get; private set; }
        public EndingUI Ending { get; private set; }
        public ScreenFader Fader { get; private set; }

        // 序章等不可操作片头：屏蔽 Tab/Esc，隐藏 HUD。
        private bool cinematic;

        // Awake：单例保护 + 按名字查找所有面板 + 应用 TMP 中文字体。
        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }

            Instance = this;
            DontDestroyOnLoad(gameObject);

            TitlePanel = FindPanel("TitlePanel");
            HUDPanel = FindPanel("HUDPanel");
            DialoguePanel = FindPanel("DialoguePanel");
            EvidencePanel = FindPanel("EvidencePanel");
            PausePanel = FindPanel("PausePanel");
            EndingPanel = FindPanel("EndingPanel");

            if (HUDPanel != null) HUD = HUDPanel.GetComponent<HUDUI>();
            if (DialoguePanel != null) Dialogue = DialoguePanel.GetComponent<DialogueUI>();
            if (EvidencePanel != null) Evidence = EvidencePanel.GetComponent<EvidenceUI>();
            if (PausePanel != null) Pause = PausePanel.GetComponent<PauseUI>();
            if (EndingPanel != null) Ending = EndingPanel.GetComponent<EndingUI>();
            ToastUI = GetComponentInChildren<ToastUI>(true);
            Fader = GetComponentInChildren<ScreenFader>(true);
            if (Fader != null) Fader.Clear();
            FontProvider.Apply(gameObject);
        }

        private GameObject FindPanel(string name)
        {
            var t = transform.Find(name);
            return t != null ? t.gameObject : null;
        }

        // Start：订阅 Toast 事件；UIRoot 可能比 GameManager 晚初始化。
        private void Start()
        {
            if (GameManager.Instance != null)
            {
                GameManager.Instance.OnToast += OnToast;
                GameManager.Instance.OnEvidenceAdded += OnEvidenceAdded;
            }
        }

        // OnDestroy：退订事件，避免场景重载后重复提示。
        private void OnDestroy()
        {
            if (GameManager.Instance != null)
            {
                GameManager.Instance.OnToast -= OnToast;
                GameManager.Instance.OnEvidenceAdded -= OnEvidenceAdded;
            }
            if (Instance == this) Instance = null;
        }

        // Update：Tab 证据、Esc 关闭证据/暂停；标题与结局界面屏蔽这两个键。
        private void Update()
        {
            if (cinematic) return;
            if (TitlePanel != null && TitlePanel.activeSelf) return;
            if (EndingPanel != null && EndingPanel.activeSelf) return;

            if (Input.GetKeyDown(KeyCode.Tab))
            {
                ToggleEvidence();
            }

            if (Input.GetKeyDown(KeyCode.Escape))
            {
                if (EvidencePanel != null && EvidencePanel.activeSelf)
                {
                    HideEvidence();
                }
                else if (Pause != null)
                {
                    Pause.Toggle();
                }
            }
        }

        // 显示标题：隐藏其他面板、恢复 TimeScale、播雨声。
        public void ShowTitle()
        {
            cinematic = false;
            SetOnly(TitlePanel);
            if (Pause != null) Pause.Close();
            if (Fader != null && !SceneFlow.IsTransitioning) Fader.Clear();
            Time.timeScale = 1f;
            if (GameManager.Instance != null)
            {
                GameManager.Instance.Audio.StopSceneBed();
                GameManager.Instance.Audio.PlayRain();
            }
        }

        // 显示探索/对话：只保留 HUD，其他面板全部关闭。
        public void ShowGame()
        {
            cinematic = false;
            if (TitlePanel != null) TitlePanel.SetActive(false);
            if (EndingPanel != null) EndingPanel.SetActive(false);
            if (DialoguePanel != null) DialoguePanel.SetActive(false);
            if (EvidencePanel != null) EvidencePanel.SetActive(false);
            if (PausePanel != null) PausePanel.SetActive(false);
            if (HUDPanel != null) HUDPanel.SetActive(true);
            if (Fader != null && !SceneFlow.IsTransitioning) Fader.Clear();
            Time.timeScale = 1f;
        }

        // 显示结局卡：藏 HUD，按 flag 让 EndingUI 选 A/B1/B2。
        public void ShowEnding(string flag)
        {
            cinematic = false;
            if (TitlePanel != null) TitlePanel.SetActive(false);
            if (HUDPanel != null) HUDPanel.SetActive(false);
            if (DialoguePanel != null) DialoguePanel.SetActive(false);
            if (EvidencePanel != null) EvidencePanel.SetActive(false);
            if (PausePanel != null) PausePanel.SetActive(false);
            if (EndingPanel != null)
            {
                EndingPanel.SetActive(true);
                if (Ending != null) Ending.Show(flag);
            }
            if (GameManager.Instance != null) GameManager.Instance.Audio.StopSceneBed();
            Time.timeScale = 1f;
        }

        // 互斥显示：标题/HUD/结局三选一，对话框与证据始终关闭。
        private void SetOnly(GameObject panel)
        {
            if (TitlePanel != null) TitlePanel.SetActive(panel == TitlePanel);
            if (HUDPanel != null) HUDPanel.SetActive(panel == HUDPanel);
            if (DialoguePanel != null) DialoguePanel.SetActive(false);
            if (EvidencePanel != null) EvidencePanel.SetActive(false);
            if (PausePanel != null) PausePanel.SetActive(false);
            if (EndingPanel != null) EndingPanel.SetActive(panel == EndingPanel);
        }

        // 新章节开始：把章节信息交给 HUD，再切到游戏界面。
        public void BindChapter(StoryChapter chapter)
        {
            if (HUD != null) HUD.Bind(chapter);
            ShowGame();
        }

        // 序章/片头：只留黑幕与对话框，隐藏 HUD、暂停、证据入口。
        public void ShowCinematic()
        {
            cinematic = true;
            if (TitlePanel != null) TitlePanel.SetActive(false);
            if (EndingPanel != null) EndingPanel.SetActive(false);
            if (DialoguePanel != null) DialoguePanel.SetActive(false);
            if (EvidencePanel != null) EvidencePanel.SetActive(false);
            if (PausePanel != null) PausePanel.SetActive(false);
            if (HUDPanel != null) HUDPanel.SetActive(false);
            if (Fader != null && !SceneFlow.IsTransitioning) Fader.Clear();
            Time.timeScale = 1f;
        }

        // 无目标调用保留底部提示；场景物件使用世界位置跟随版本。
        public void ShowPrompt(string text)
        {
            if (HUD != null) HUD.ShowPrompt(text);
        }

        public void ShowPrompt(string text, Transform target)
        {
            if (HUD != null) HUD.ShowPrompt(text, target);
        }

        // 离开触发器或进入对话时收起提示。
        public void HidePrompt()
        {
            if (HUD != null) HUD.HidePrompt();
        }

        // 进入后巷/仓库外时更新 HUD 地点与目标。
        public void SetLocation(string location, string objective)
        {
            if (HUD != null) HUD.SetLocation(location, objective);
        }

        // Tab：打开/关闭证据公文包；打开时暂停游戏。
        public void ToggleEvidence()
        {
            if (EvidencePanel == null) return;
            if (EvidencePanel.activeSelf)
            {
                HideEvidence();
            }
            else
            {
                if (Pause != null && PausePanel != null && PausePanel.activeSelf) Pause.Close();
                EvidencePanel.SetActive(true);
                if (Evidence != null) Evidence.Refresh();
                Time.timeScale = 0f;
            }
        }

        // 关闭证据并恢复 TimeScale。
        public void HideEvidence()
        {
            if (EvidencePanel != null) EvidencePanel.SetActive(false);
            Time.timeScale = 1f;
        }

        // 统一 UI 点击音效；GameManager 可能尚未初始化。
        public void PlayClick()
        {
            if (GameManager.Instance != null) GameManager.Instance.Audio.PlayClick();
        }

        // 把 GameManager 的 Toast 事件转给 ToastUI。
        private void OnToast(string message)
        {
            if (!string.IsNullOrEmpty(message) && message.StartsWith("获得证据：")) return;
            if (ToastUI != null) ToastUI.Show(message);
        }

        private void OnEvidenceAdded(EvidenceDefinition definition)
        {
            if (ToastUI != null) ToastUI.ShowEvidence(definition);
        }
    }
}
