using System.Collections;
using Embers.Data;
using UnityEngine;
using TMPro;

namespace Embers.UI
{
    /// <summary>普通短提示与独立的证据收录卡，两者互不覆盖。</summary>
    public class ToastUI : MonoBehaviour
    {
        private TMP_Text label;
        private CanvasGroup group;
        private CanvasGroup evidenceGroup;
        private RectTransform evidenceRect;
        private TMP_Text evidenceName;
        private TMP_Text evidenceSource;
        private Vector2 evidencePosition;
        private Coroutine toastRoutine;
        private Coroutine evidenceRoutine;

        private void Awake()
        {
            var notice = transform.Find("NoticeGroup");
            if (notice != null)
            {
                group = notice.GetComponent<CanvasGroup>();
                var t = notice.Find("ToastText");
                if (t != null) label = t.GetComponent<TMP_Text>();
            }
            else
            {
                var t = transform.Find("ToastText");
                if (t != null) label = t.GetComponent<TMP_Text>();
                group = GetComponent<CanvasGroup>();
            }
            if (group == null) group = gameObject.AddComponent<CanvasGroup>();
            group.alpha = 0f;
            group.blocksRaycasts = false;
            group.interactable = false;
            var rootGroup = GetComponent<CanvasGroup>();
            if (rootGroup != null && rootGroup != group)
            {
                rootGroup.alpha = 1f;
                rootGroup.blocksRaycasts = false;
                rootGroup.interactable = false;
            }

            var card = transform.Find("EvidenceCard");
            if (card != null)
            {
                evidenceRect = card as RectTransform;
                evidencePosition = evidenceRect.anchoredPosition;
                evidenceGroup = card.GetComponent<CanvasGroup>();
                evidenceName = FindText(card, "EvidenceName");
                evidenceSource = FindText(card, "EvidenceSource");
                if (evidenceGroup != null) evidenceGroup.alpha = 0f;
            }
        }

        public void Show(string message)
        {
            if (label == null) return;
            if (toastRoutine != null) StopCoroutine(toastRoutine);
            label.text = message;
            toastRoutine = StartCoroutine(FadeRoutine());
        }

        public void ShowEvidence(EvidenceDefinition definition)
        {
            if (definition == null || evidenceGroup == null) return;
            if (evidenceRoutine != null) StopCoroutine(evidenceRoutine);
            if (evidenceName != null) evidenceName.text = definition.displayName;
            if (evidenceSource != null)
                evidenceSource.text = string.IsNullOrEmpty(definition.source) ? "来源尚未记录" : "来源  /  " + definition.source;
            evidenceRoutine = StartCoroutine(EvidenceRoutine());
        }

        private IEnumerator FadeRoutine()
        {
            group.alpha = 1f;
            yield return new WaitForSecondsRealtime(2f);
            float t = 0f;
            while (t < 0.5f)
            {
                t += Time.unscaledDeltaTime;
                group.alpha = 1f - Mathf.Clamp01(t / 0.5f);
                yield return null;
            }
            group.alpha = 0f;
            toastRoutine = null;
        }

        private IEnumerator EvidenceRoutine()
        {
            evidenceGroup.alpha = 0f;
            float t = 0f;
            while (t < 0.22f)
            {
                t += Time.unscaledDeltaTime;
                float eased = Mathf.SmoothStep(0f, 1f, Mathf.Clamp01(t / 0.22f));
                evidenceGroup.alpha = eased;
                if (evidenceRect != null)
                    evidenceRect.anchoredPosition = evidencePosition + new Vector2(0f, Mathf.Lerp(-12f, 0f, eased));
                yield return null;
            }
            evidenceGroup.alpha = 1f;
            if (evidenceRect != null) evidenceRect.anchoredPosition = evidencePosition;
            yield return new WaitForSecondsRealtime(2.7f);
            t = 0f;
            while (t < 0.38f)
            {
                t += Time.unscaledDeltaTime;
                evidenceGroup.alpha = 1f - Mathf.Clamp01(t / 0.38f);
                yield return null;
            }
            evidenceGroup.alpha = 0f;
            evidenceRoutine = null;
        }

        private static TMP_Text FindText(Transform root, string name)
        {
            var child = root.Find(name);
            return child != null ? child.GetComponent<TMP_Text>() : null;
        }
    }
}
