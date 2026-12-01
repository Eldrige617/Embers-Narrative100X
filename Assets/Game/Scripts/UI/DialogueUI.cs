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
        private TMP_Text nameText;
        private TMP_Text bodyText;
        private Image portrait;
        private GameObject choicesRoot;
        private TMP_Text continueHint;
        private Button[] choiceButtons;
        private Coroutine typing;
        private string fullText = "";

        public bool IsTyping { get; private set; }

        private void Awake()
        {
            nameText = FindText("NameText");
            bodyText = FindText("BodyText");
            portrait = FindImage("Portrait");
            continueHint = FindText("ContinueHint");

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

        public void ShowLine(StoryLine line)
        {
            gameObject.SetActive(true);
            if (choicesRoot != null) choicesRoot.SetActive(false);
            if (continueHint != null) continueHint.gameObject.SetActive(false);

            if (nameText != null) nameText.text = string.IsNullOrEmpty(line.speaker) ? "旁白" : line.speaker;
            if (portrait != null)
            {
                portrait.sprite = line.portrait;
                portrait.enabled = line.portrait != null;
                portrait.preserveAspect = true;
            }

            fullText = line.text;
            if (typing != null) StopCoroutine(typing);
            typing = StartCoroutine(TypeRoutine(fullText));
        }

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

        public void SkipTypewriter()
        {
            if (!IsTyping) return;
            if (typing != null) StopCoroutine(typing);
            IsTyping = false;
            if (bodyText != null) bodyText.text = fullText;
            if (continueHint != null) continueHint.gameObject.SetActive(true);
            typing = null;
        }

        public void ShowChoices(List<StoryChoice> choices, Action<int> onSelect)
        {
            if (typing != null) StopCoroutine(typing);
            IsTyping = false;
            if (continueHint != null) continueHint.gameObject.SetActive(false);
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
                    label.text = (i + 1).ToString("00") + "   " + choice.text + (locked ? "   [条件不足]" : "");
                    label.color = locked ? new Color(0.55f, 0.5f, 0.44f) : new Color(0.91f, 0.87f, 0.79f);
                }

                int index = i;
                button.onClick.RemoveAllListeners();
                button.onClick.AddListener(() =>
                {
                    if (UIRoot.Instance != null) UIRoot.Instance.PlayClick();
                    if (locked && GameManager.Instance != null)
                    {
                        GameManager.Instance.Toast("证据链或信任不足。");
                        return;
                    }
                    choicesRoot.SetActive(false);
                    onSelect(index);
                });
            }
        }

        public void TriggerChoice(int index)
        {
            if (choiceButtons == null || index < 0 || index >= choiceButtons.Length) return;
            var b = choiceButtons[index];
            if (b != null && b.gameObject.activeInHierarchy && b.interactable) b.onClick.Invoke();
        }

        public void Hide()
        {
            if (typing != null) StopCoroutine(typing);
            IsTyping = false;
            if (choicesRoot != null) choicesRoot.SetActive(false);
            gameObject.SetActive(false);
        }
    }
}


