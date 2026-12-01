using Embers.Core;
using Embers.Data;
using UnityEngine;
using TMPro;
using UnityEngine.UI;

namespace Embers.UI
{
    public class HUDUI : MonoBehaviour
    {
        private TMP_Text chapterText;
        private TMP_Text locationText;
        private TMP_Text evidenceText;
        private TMP_Text objectiveText;
        private StoryChapter chapter;
        private GameObject promptPanel;
        private TMP_Text promptText;

        private void Awake()
        {
            chapterText = FindText("ChapterText");
            locationText = FindText("LocationText");
            evidenceText = FindText("EvidenceText");
            objectiveText = FindText("ObjectiveText");
            var prompt = transform.Find("PromptPanel");
            if (prompt != null)
            {
                promptPanel = prompt.gameObject;
                var label = prompt.Find("PromptText");
                if (label != null) promptText = label.GetComponent<TMP_Text>();
                promptPanel.SetActive(false);
            }
        }

        public void ShowPrompt(string value)
        {
            if (promptPanel == null) return;
            if (promptText != null) promptText.text = value;
            promptPanel.SetActive(true);
        }

        public void HidePrompt()
        {
            if (promptPanel != null) promptPanel.SetActive(false);
        }

        public void SetLocation(string location, string objective)
        {
            if (locationText != null) locationText.text = location;
            if (objectiveText != null && !string.IsNullOrEmpty(objective)) objectiveText.text = "目标：" + objective;
        }

        private void OnEnable()
        {
            if (GameManager.Instance != null) GameManager.Instance.OnStateChanged += Refresh;
            Refresh();
        }

        private void OnDisable()
        {
            if (GameManager.Instance != null) GameManager.Instance.OnStateChanged -= Refresh;
        }

        private TMP_Text FindText(string name)
        {
            var t = transform.Find(name);
            return t != null ? t.GetComponent<TMP_Text>() : null;
        }

        public void Bind(StoryChapter storyChapter)
        {
            chapter = storyChapter;
            if (chapterText != null) chapterText.text = chapter != null ? chapter.title : "";
            if (locationText != null) locationText.text = chapter != null ? chapter.location : "";
            if (objectiveText != null) objectiveText.text = chapter != null ? "目标：" + chapter.objective : "";
            Refresh();
        }

        public void Refresh()
        {
            if (evidenceText == null || GameManager.Instance == null) return;
            var state = GameManager.Instance.State;
            int count = state != null ? state.evidenceOwned.Count : 0;
            evidenceText.text = "证据  " + count.ToString("00") + "    TAB 查看";
        }
    }
}


