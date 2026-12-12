// ============================================================
// 《余烬》EMBERS · Unity 2D 叙事原型
// 文件：SceneDoor.cs
// 职责：靠近后按 E 切换到另一个场景（如停车场 ↔ 赌场后台）。
// 说明：不负责剧情状态；只做场景跳转，状态由 GameManager 持有。
// ============================================================
using Embers.Core;
using Embers.UI;
using UnityEngine;

namespace Embers.World
{
    [RequireComponent(typeof(Collider2D))]
    public class SceneDoor : MonoBehaviour
    {
        public string targetScene;
        // 可选：过渡场景跳转时同步存档章节，避免“继续”读回上一张地图。
        public string targetChapter;
        public string prompt = "按 E 进入";
        public string requiredFlag;
        public string requiredFlagHint = "现在还进不去。";

        private bool inside;
        private bool loading;

        private void Start()
        {
            var col = GetComponent<Collider2D>();
            if (col != null) col.isTrigger = true;
        }

        private void Update()
        {
            if (!inside || loading) return;
            if (!Input.GetKeyDown(KeyCode.E)) return;
            if (!string.IsNullOrEmpty(requiredFlag) &&
                (GameManager.Instance == null || !GameManager.Instance.State.HasFlag(requiredFlag)))
            {
                if (GameManager.Instance != null) GameManager.Instance.Toast(requiredFlagHint);
                return;
            }

            loading = true;
            if (UIRoot.Instance != null) UIRoot.Instance.HidePrompt();
            if (!string.IsNullOrEmpty(targetChapter) && GameManager.Instance != null)
            {
                GameManager.Instance.State.currentChapter = targetChapter;
                GameManager.Instance.Save();
            }
            SceneFlow.Instance.Load(targetScene);
        }

        private void OnTriggerEnter2D(Collider2D other)
        {
            if (!other.CompareTag("Player")) return;
            inside = true;
            if (UIRoot.Instance != null) UIRoot.Instance.ShowPrompt(prompt);
        }

        private void OnTriggerExit2D(Collider2D other)
        {
            if (!other.CompareTag("Player")) return;
            inside = false;
            if (UIRoot.Instance != null) UIRoot.Instance.HidePrompt();
        }
    }
}
