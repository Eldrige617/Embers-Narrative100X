using Embers.Core;
using Embers.Story;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Embers.UI
{
    public class PauseUI : MonoBehaviour
    {
        private Button resumeButton;
        private Button evidenceButton;
        private Button titleButton;
        private TMP_Text deathsText;
        private TMP_Text evidenceText;
        private TMP_Text chapterText;
        private TMP_Text locationText;

        private void Awake()
        {
            resumeButton = FindButton("ResumeButton");
            evidenceButton = FindButton("EvidenceButton");
            titleButton = FindButton("TitleButton");
            deathsText = FindText("RecordPanel/Deaths");
            evidenceText = FindText("RecordPanel/EvidenceCount");
            chapterText = FindText("RecordPanel/RecordChapter");
            locationText = FindText("RecordPanel/RecordLocation");

            if (resumeButton != null) resumeButton.onClick.AddListener(Close);
            if (evidenceButton != null) evidenceButton.onClick.AddListener(OpenEvidence);
            if (titleButton != null) titleButton.onClick.AddListener(ReturnTitle);
        }

        private Button FindButton(string name)
        {
            var t = transform.Find(name);
            return t != null ? t.GetComponent<Button>() : null;
        }

        private TMP_Text FindText(string path)
        {
            var t = transform.Find(path);
            return t != null ? t.GetComponent<TMP_Text>() : null;
        }

        public void Toggle()
        {
            if (gameObject.activeSelf) Close();
            else Open();
        }

        public void Open()
        {
            RefreshRecord();
            gameObject.SetActive(true);
            Time.timeScale = 0f;
            if (UIRoot.Instance != null) UIRoot.Instance.PlayClick();
        }

        public void Close()
        {
            gameObject.SetActive(false);
            Time.timeScale = 1f;
            if (UIRoot.Instance != null) UIRoot.Instance.PlayClick();
        }

        private void RefreshRecord()
        {
            if (GameManager.Instance == null) return;
            var state = GameManager.Instance.State;
            if (deathsText != null) deathsText.text = state.deaths.ToString("00");
            if (evidenceText != null) evidenceText.text = state.evidenceOwned.Count.ToString("00");

            var story = FindObjectOfType<StoryPlayer>();
            if (story != null && story.chapter != null)
            {
                if (chapterText != null) chapterText.text = story.chapter.title;
                if (locationText != null) locationText.text = story.chapter.location;
            }
        }

        private void OpenEvidence()
        {
            Close();
            if (UIRoot.Instance != null) UIRoot.Instance.ToggleEvidence();
        }

        private void ReturnTitle()
        {
            Close();
            if (UIRoot.Instance != null) UIRoot.Instance.ShowTitle();
            if (SceneFlow.Instance != null) SceneFlow.Instance.LoadTitle();
        }
    }
}
