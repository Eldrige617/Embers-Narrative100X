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
        public static UIRoot Instance { get; private set; }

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

        private void Start()
        {
            if (GameManager.Instance != null)
            {
                GameManager.Instance.OnToast += OnToast;
            }
        }

        private void OnDestroy()
        {
            if (GameManager.Instance != null)
            {
                GameManager.Instance.OnToast -= OnToast;
            }
            if (Instance == this) Instance = null;
        }

        private void Update()
        {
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

        public void ShowTitle()
        {
            SetOnly(TitlePanel);
            if (Pause != null) Pause.Close();
            if (Fader != null && !SceneFlow.IsTransitioning) Fader.Clear();
            Time.timeScale = 1f;
            if (GameManager.Instance != null) GameManager.Instance.Audio.PlayRain();
        }

        public void ShowGame()
        {
            if (TitlePanel != null) TitlePanel.SetActive(false);
            if (EndingPanel != null) EndingPanel.SetActive(false);
            if (DialoguePanel != null) DialoguePanel.SetActive(false);
            if (EvidencePanel != null) EvidencePanel.SetActive(false);
            if (PausePanel != null) PausePanel.SetActive(false);
            if (HUDPanel != null) HUDPanel.SetActive(true);
            if (Fader != null && !SceneFlow.IsTransitioning) Fader.Clear();
            Time.timeScale = 1f;
        }

        public void ShowEnding(string flag)
        {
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
            Time.timeScale = 1f;
        }

        private void SetOnly(GameObject panel)
        {
            if (TitlePanel != null) TitlePanel.SetActive(panel == TitlePanel);
            if (HUDPanel != null) HUDPanel.SetActive(panel == HUDPanel);
            if (DialoguePanel != null) DialoguePanel.SetActive(false);
            if (EvidencePanel != null) EvidencePanel.SetActive(false);
            if (PausePanel != null) PausePanel.SetActive(false);
            if (EndingPanel != null) EndingPanel.SetActive(panel == EndingPanel);
        }

        public void BindChapter(StoryChapter chapter)
        {
            if (HUD != null) HUD.Bind(chapter);
            ShowGame();
        }

        public void ShowPrompt(string text)
        {
            if (HUD != null) HUD.ShowPrompt(text);
        }

        public void HidePrompt()
        {
            if (HUD != null) HUD.HidePrompt();
        }

        public void SetLocation(string location, string objective)
        {
            if (HUD != null) HUD.SetLocation(location, objective);
        }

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

        public void HideEvidence()
        {
            if (EvidencePanel != null) EvidencePanel.SetActive(false);
            Time.timeScale = 1f;
        }

        public void PlayClick()
        {
            if (GameManager.Instance != null) GameManager.Instance.Audio.PlayClick();
        }

        private void OnToast(string message)
        {
            if (ToastUI != null) ToastUI.Show(message);
        }
    }
}
