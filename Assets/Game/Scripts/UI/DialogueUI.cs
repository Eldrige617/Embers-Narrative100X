// ============================================================
// 《余烬》EMBERS · Unity 2D 叙事原型
// 文件：DialogueUI.cs
// 职责：对话框：说话人、打字机正文、立绘、选项卡。
// 说明：由 StoryPlayer 调用；只负责显示，不决定剧情。
// ============================================================
using System;
using System.Collections;
using System.Collections.Generic;
using Embers.Core;
using Embers.Data;
using UnityEngine;
using TMPro;
using UnityEngine.UI;

namespace Embers.UI
{
    public class DialogueUI : MonoBehaviour
    {
        // 以下引用全部按节点名查找，Prefab 改名前要同步改这里。
        private TMP_Text nameText;
        private TMP_Text bodyText;
        private Image portrait;
        private CanvasGroup portraitGroup;
        private Image fullscreenCg;
        private GameObject choicesRoot;
        private TMP_Text continueHint;
        private Button[] choiceButtons;
        private Coroutine typing;
        private string fullText = "";

        // StoryPlayer 用它判断 Space 是“补全文本”还是“下一句”。
        public bool IsTyping { get; private set; }

        // Awake：缓存文本、立绘、三个选项按钮。
        private void Awake()
        {
            nameText = FindText("NameText");
            bodyText = FindText("BodyText");
            portrait = FindImage("PortraitFrame/Portrait");
            var portraitFrame = transform.Find("PortraitFrame");
            if (portraitFrame != null) portraitGroup = portraitFrame.GetComponent<CanvasGroup>();
            continueHint = FindText("ContinueHint");

            // 全屏 CG 放在 Canvas 最底层：序章剪影/死亡演出/章节卡。
            var canvas = transform.parent as RectTransform;
            if (canvas != null)
            {
                var go = new GameObject("FullscreenCG", typeof(RectTransform), typeof(Image));
                go.transform.SetParent(canvas, false);
                fullscreenCg = go.GetComponent<Image>();
                fullscreenCg.raycastTarget = false;
                fullscreenCg.enabled = false;
                fullscreenCg.preserveAspect = false;
                fullscreenCg.rectTransform.anchorMin = Vector2.zero;
                fullscreenCg.rectTransform.anchorMax = Vector2.one;
                fullscreenCg.rectTransform.offsetMin = Vector2.zero;
                fullscreenCg.rectTransform.offsetMax = Vector2.zero;
                go.transform.SetAsFirstSibling();
            }

            var choices = transform.Find("Choices");
            if (choices != null)
            {
                choicesRoot = choices.gameObject;
                choiceButtons = new Button[3];
                for (int i = 0; i < 3; i++)
                {
                    var t = choices.Find("Choice" + i);
                    if (t != null) choiceButtons[i] = t.GetComponent<Button>();
                }
            }
        }

        private TMP_Text FindText(string name)
        {
            var t = transform.Find(name);
            return t != null ? t.GetComponent<TMP_Text>() : null;
        }

        private Image FindImage(string name)
        {
            var t = transform.Find(name);
            return t != null ? t.GetComponent<Image>() : null;
        }

        // 显示一句台词：名字、立绘、打字机；选项与继续提示先隐藏。
        public void ShowLine(StoryLine line)
        {
            gameObject.SetActive(true);
            if (bodyText != null) bodyText.gameObject.SetActive(true);
            if (choicesRoot != null) choicesRoot.SetActive(false);
            if (continueHint != null) continueHint.gameObject.SetActive(false);

            if (nameText != null) nameText.text = string.IsNullOrEmpty(line.speaker) ? "旁白" : line.speaker;
            if (portrait != null)
            {
                portrait.sprite = line.portrait;
                portrait.enabled = line.portrait != null;
                portrait.preserveAspect = true;
                if (portraitGroup != null) portraitGroup.alpha = line.portrait != null ? 1f : 0f;
            }
            if (fullscreenCg != null)
            {
                fullscreenCg.sprite = line.fullscreen;
                fullscreenCg.enabled = line.fullscreen != null;
            }

            fullText = line.text;
            if (typing != null) StopCoroutine(typing);
            typing = StartCoroutine(TypeRoutine(fullText));
        }

        // 打字机：逐字显示，每字约 18ms；SkipTypewriter 可提前结束。
        private IEnumerator TypeRoutine(string full)
        {
            IsTyping = true;
            if (bodyText != null) bodyText.text = "";
            for (int i = 0; i <= full.Length; i++)
            {
                if (bodyText != null) bodyText.text = full.Substring(0, i);
                if (i < full.Length) yield return new WaitForSecondsRealtime(0.018f);
            }
            IsTyping = false;
            if (continueHint != null) continueHint.gameObject.SetActive(true);
            typing = null;
        }

        // 立即补全当前句；不会自动推进到下一句。
        public void SkipTypewriter()
        {
            if (!IsTyping) return;
            if (typing != null) StopCoroutine(typing);
            IsTyping = false;
            if (bodyText != null) bodyText.text = fullText;
            if (continueHint != null) continueHint.gameObject.SetActive(true);
            typing = null;
        }

        // 显示 2–3 个选项；B2 选项条件不足时显示 [条件不足] 并拦截点击。
        public void ShowChoices(List<StoryChoice> choices, Action<int> onSelect)
        {
            if (typing != null) StopCoroutine(typing);
            IsTyping = false;
            if (continueHint != null) continueHint.gameObject.SetActive(false);
            if (bodyText != null) bodyText.gameObject.SetActive(false);
            if (choicesRoot == null) return;
            choicesRoot.SetActive(true);

            for (int i = 0; i < choiceButtons.Length; i++)
            {
                var button = choiceButtons[i];
                if (button == null) continue;
                bool active = i < choices.Count;
                button.gameObject.SetActive(active);
                if (!active) continue;

                var choice = choices[i];
                var label = button.GetComponentInChildren<TMP_Text>();
                bool locked = choice.requiresB2 && GameManager.Instance != null && !GameManager.Instance.CanUnlockB2();
                if (label != null)
                {
                    label.text = (i + 1).ToString("00") + "   " + choice.text + (locked ? "   [证据链和信任还不够]" : "");
                    label.color = locked ? new Color(0.55f, 0.5f, 0.44f) : new Color(0.91f, 0.87f, 0.79f);
                }

                int index = i;
                button.onClick.RemoveAllListeners();
                button.onClick.AddListener(() =>
                {
                    if (UIRoot.Instance != null) UIRoot.Instance.PlayClick();
                    if (locked && GameManager.Instance != null)
                    {
                        GameManager.Instance.Toast("证据还不够，信任也不够。");
                        return;
                    }
                    choicesRoot.SetActive(false);
                    onSelect(index);
                });
            }
        }

        // 给数字键 1/2/3 用的入口，等价于点击对应按钮。
        public void TriggerChoice(int index)
        {
            if (choiceButtons == null || index < 0 || index >= choiceButtons.Length) return;
            var b = choiceButtons[index];
            if (b != null && b.gameObject.activeInHierarchy && b.interactable) b.onClick.Invoke();
        }

        // 隐藏对话框并停止打字机。
        public void Hide()
        {
            if (typing != null) StopCoroutine(typing);
            IsTyping = false;
            if (choicesRoot != null) choicesRoot.SetActive(false);
            if (fullscreenCg != null) fullscreenCg.enabled = false;
            gameObject.SetActive(false);
        }
    }
}



