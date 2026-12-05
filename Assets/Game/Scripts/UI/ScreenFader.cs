// ============================================================
// 《余烬》EMBERS · Unity 2D 叙事原型
// 文件：ScreenFader.cs
// 职责：全屏黑幕淡入淡出：被场景转场和死亡重生复用。
// 说明：挂在 UIRoot/FadePanel 上；不拦截点击，只做视觉遮罩。
// ============================================================
using System.Collections;
using UnityEngine;

namespace Embers.UI
{
    /// <summary>全屏淡入淡出，用于死亡重生/章节转场。CanvasGroup 不拦截点击。</summary>
    [RequireComponent(typeof(CanvasGroup))]
    public class ScreenFader : MonoBehaviour
    {
        // CanvasGroup.alpha 控制黑幕透明度；不拦截点击。
        private CanvasGroup group;

        // Awake：缓存 CanvasGroup，初始完全透明。
        private void Awake()
        {
            group = GetComponent<CanvasGroup>();
            group.blocksRaycasts = false;
            group.interactable = false;
            group.alpha = 0f;
        }

        // 淡出到全黑（0 → 1），用于场景转场/死亡。
        public IEnumerator FadeOut(float duration)
        {
            yield return Fade(0f, 1f, duration);
        }

        // 从全黑淡入（1 → 0），用于新场景出现。
        public IEnumerator FadeIn(float duration)
        {
            yield return Fade(1f, 0f, duration);
        }

        // 立即清空黑幕；标题/探索恢复时用。
        public void Clear()
        {
            if (group == null) group = GetComponent<CanvasGroup>();
            if (group != null) group.alpha = 0f;
        }

        // 用 unscaledDeltaTime，暂停时也能正常淡入淡出。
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
