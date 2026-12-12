// ============================================================
// 《余烬》EMBERS · Unity 2D 叙事原型
// 文件：HUDUI.cs
// 职责：探索/对话 HUD：章节、地点、证据数、目标、交互提示。
// 说明：常驻在 UIRoot 下；章节绑定与区域提示都走这里。
// ============================================================
using Embers.Core;
using Embers.Data;
using UnityEngine;
using TMPro;
using UnityEngine.UI;

namespace Embers.UI
{
    public class HUDUI : MonoBehaviour
    {
        // HUD 上的四块文本 + 交互提示。
        private TMP_Text chapterText;
        private TMP_Text locationText;
        private TMP_Text evidenceText;
        private TMP_Text objectiveText;
        private StoryChapter chapter;
        private GameObject promptPanel;
        private TMP_Text promptText;

        // Awake：按名字绑定文本；交互提示默认隐藏。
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

        // 靠近 NPC/储物箱时显示“按 E ...”。
        public void ShowPrompt(string value)
        {
            if (promptPanel == null) return;
            if (promptText != null) promptText.text = value;
            promptPanel.SetActive(true);
        }

        // 离开触发器时收起提示。
        public void HidePrompt()
        {
            if (promptPanel != null) promptPanel.SetActive(false);
        }

        // 区域触发器更新地点/目标。
        public void SetLocation(string location, string objective)
        {
            if (locationText != null) locationText.text = location;
            if (objectiveText != null)
                objectiveText.text = string.IsNullOrEmpty(objective) ? "" : "目标：" + objective;
        }

        // 订阅状态变化；证据数会随获得/提交自动刷新。
        private void OnEnable()
        {
            if (GameManager.Instance != null) GameManager.Instance.OnStateChanged += Refresh;
            Refresh();
        }

        // 面板关闭时退订，避免重复刷新。
        private void OnDisable()
        {
            if (GameManager.Instance != null) GameManager.Instance.OnStateChanged -= Refresh;
        }

        private TMP_Text FindText(string name)
        {
            // 先按路径找；部分 HUD 元素在子面板下，再按叶子名递归兜底。
            var t = transform.Find(name);
            if (t != null) return t.GetComponent<TMP_Text>();

            var leaf = name;
            int slash = name.LastIndexOf('/');
            if (slash >= 0) leaf = name.Substring(slash + 1);
            foreach (var child in GetComponentsInChildren<TMP_Text>(true))
            {
                if (child.name == leaf) return child;
            }
            return null;
        }

        // 新章节开始时写入标题、地点、目标。
        public void Bind(StoryChapter storyChapter)
        {
            chapter = storyChapter;
            if (chapterText != null) chapterText.text = chapter != null ? chapter.title : "";
            if (locationText != null) locationText.text = chapter != null ? chapter.location : "";
            if (objectiveText != null)
                objectiveText.text = chapter != null && !string.IsNullOrEmpty(chapter.objective)
                    ? "目标：" + chapter.objective
                    : "";
            Refresh();
        }

        // 刷新证据数量（00 格式）与当前章节信息。
        public void Refresh()
        {
            if (evidenceText == null || GameManager.Instance == null) return;
            var state = GameManager.Instance.State;
            int count = state != null ? state.evidenceOwned.Count : 0;
            int stage = state != null ? state.EvidenceStage : 0;
            evidenceText.text = "证据 " + count.ToString("00") + " · 阶段 " + stage + "/3    TAB 查看";
        }
    }
}


