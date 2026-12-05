// ============================================================
// 《余烬》EMBERS · Unity 2D 叙事原型
// 文件：PauseUI.cs
// 职责：暂停菜单：继续、证据、返回标题，以及当前记录。
// 说明：Esc 打开；会暂停 Time.timeScale。
// ============================================================
using Embers.Core;
using Embers.Story;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Embers.UI
{
    public class PauseUI : MonoBehaviour
    {
        // 三个菜单按钮 + 右侧记录卡文本。
        private Button resumeButton;
        private Button evidenceButton;
        private Button titleButton;
        private TMP_Text deathsText;
        private TMP_Text evidenceText;
        private TMP_Text chapterText;
        private TMP_Text locationText;

        // Awake：绑定按钮与记录卡字段。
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

        // Esc：打开/关闭暂停。
        public void Toggle()
        {
            if (gameObject.activeSelf) Close();
            else Open();
        }

        // 打开暂停：刷新记录、TimeScale=0、播放点击音。
        public void Open()
        {
            RefreshRecord();
            gameObject.SetActive(true);
            Time.timeScale = 0f;
            if (UIRoot.Instance != null) UIRoot.Instance.PlayClick();
        }

        // 关闭暂停并恢复 TimeScale。
        public void Close()
        {
            gameObject.SetActive(false);
            Time.timeScale = 1f;
            if (UIRoot.Instance != null) UIRoot.Instance.PlayClick();
        }

        // 记录卡：死亡数、证据数、当前章节/地点。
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

        // 从暂停直接打开证据；先关闭暂停。
        private void OpenEvidence()
        {
            Close();
            if (UIRoot.Instance != null) UIRoot.Instance.ToggleEvidence();
        }

        // 返回标题：关闭暂停，交给 SceneFlow 走黑屏转场。
        private void ReturnTitle()
        {
            Close();
            if (SceneFlow.Instance != null) SceneFlow.Instance.LoadTitle();
        }
    }
}
