// ============================================================
// 《余烬》EMBERS · Unity 2D 叙事原型
// 文件：ToastUI.cs
// 职责：顶部短提示：证据获得、检查点、死亡等。
// 说明：由 GameManager.Toast 触发；自动淡出。
// ============================================================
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

        // 显示顶部短提示；重复调用会重置淡出计时。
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

