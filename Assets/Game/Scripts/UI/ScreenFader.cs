using System.Collections;
using UnityEngine;

namespace Embers.UI
{
    /// <summary>全屏淡入淡出，用于死亡重生/章节转场。CanvasGroup 不拦截点击。</summary>
    [RequireComponent(typeof(CanvasGroup))]
    public class ScreenFader : MonoBehaviour
    {
        private CanvasGroup group;

        private void Awake()
        {
            group = GetComponent<CanvasGroup>();
            group.blocksRaycasts = false;
            group.interactable = false;
            group.alpha = 0f;
        }

        public IEnumerator FadeOut(float duration)
        {
            yield return Fade(0f, 1f, duration);
        }

        public IEnumerator FadeIn(float duration)
        {
            yield return Fade(1f, 0f, duration);
        }

        public void Clear()
        {
            if (group == null) group = GetComponent<CanvasGroup>();
            if (group != null) group.alpha = 0f;
        }

        private IEnumerator Fade(float from, float to, float duration)
        {
            if (group == null) group = GetComponent<CanvasGroup>();
            if (group == null) yield break;
            if (duration <= 0f)
            {
                group.alpha = to;
                yield break;
            }

            float t = 0f;
            group.alpha = from;
            while (t < duration)
            {
                t += Time.unscaledDeltaTime;
                group.alpha = Mathf.Lerp(from, to, Mathf.Clamp01(t / duration));
                yield return null;
            }
            group.alpha = to;
        }
    }
}
