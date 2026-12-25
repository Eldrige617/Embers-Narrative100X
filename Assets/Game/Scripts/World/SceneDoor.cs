using Embers.Core;
using Embers.UI;
using UnityEngine;

namespace Embers.World
{
    [RequireComponent(typeof(Collider2D))]
    public class SceneDoor : MonoBehaviour
    {
        public string targetScene;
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
            if (GameManager.Instance != null && GameManager.Instance.Audio != null)
                GameManager.Instance.Audio.PlayDoor();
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
            if (UIRoot.Instance != null) UIRoot.Instance.ShowPrompt(prompt, transform);
        }

        private void OnTriggerExit2D(Collider2D other)
        {
            if (!other.CompareTag("Player")) return;
            inside = false;
            if (UIRoot.Instance != null) UIRoot.Instance.HidePrompt();
        }
    }
}
