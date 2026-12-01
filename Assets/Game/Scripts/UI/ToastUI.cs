using System.Collections;
using UnityEngine;
using TMPro;
using UnityEngine.UI;

namespace Embers.UI
{
    public class ToastUI : MonoBehaviour
    {
        private TMP_Text label;
        private CanvasGroup group;

        private void Awake()
        {
            var t = transform.Find("ToastText");
            if (t != null) label = t.GetComponent<TMP_Text>();
            group = GetComponent<CanvasGroup>();
            if (group == null) group = gameObject.AddComponent<CanvasGroup>();
            group.alpha = 0f;
            group.blocksRaycasts = false;
            group.interactable = false;
        }

        public void Show(string message)
        {
            if (label == null) return;
            StopAllCoroutines();
            label.text = message;
            StartCoroutine(FadeRoutine());
        }

        private IEnumerator FadeRoutine()
        {
            group.alpha = 1f;
            yield return new WaitForSecondsRealtime(2.0f);
            float t = 0f;
            while (t < 0.5f)
            {
                t += Time.unscaledDeltaTime;
                group.alpha = 1f - Mathf.Clamp01(t / 0.5f);
                yield return null;
            }
            group.alpha = 0f;
        }
    }
}

