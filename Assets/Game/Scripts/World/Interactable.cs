using Embers.Core;
using Embers.Story;
using Embers.UI;
using UnityEngine;

namespace Embers.World
{
    /// <summary>场景里的可交互触发器：靠近显示提示，按 E 启动一段剧情。</summary>
    [RequireComponent(typeof(Collider2D))]
    public class Interactable : MonoBehaviour
    {
        public string prompt = "按 E 查看";
        public string startNodeId = "start";
        public string requiredFlag;
        public StoryPlayer storyPlayer;
        public PlayerMotor2D player;
        public bool disableAfterUse = true;

        private bool playerInside;
        private bool used;

        private void Reset()
        {
            var col = GetComponent<Collider2D>();
            if (col != null) col.isTrigger = true;
        }

        private void Start()
        {
            var col = GetComponent<Collider2D>();
            if (col != null) col.isTrigger = true;
            if (storyPlayer == null) storyPlayer = FindObjectOfType<StoryPlayer>();
            if (player == null) player = FindObjectOfType<PlayerMotor2D>();
        }

        private void OnTriggerEnter2D(Collider2D other)
        {
            if (other.GetComponent<PlayerMotor2D>() == null) return;
            playerInside = true;
            if (!used && UIRoot.Instance != null) UIRoot.Instance.ShowPrompt(prompt);
        }

        private void OnTriggerExit2D(Collider2D other)
        {
            if (other.GetComponent<PlayerMotor2D>() == null) return;
            playerInside = false;
            if (UIRoot.Instance != null) UIRoot.Instance.HidePrompt();
        }

        private void Update()
        {
            if (!playerInside || used || Time.timeScale <= 0f) return;
            if (!Input.GetKeyDown(KeyCode.E)) return;
            if (storyPlayer != null && storyPlayer.IsPlaying) return;
            if (!string.IsNullOrEmpty(requiredFlag) && GameManager.Instance != null
                && !GameManager.Instance.State.HasFlag(requiredFlag))
            {
                GameManager.Instance.Toast("先和鬼哥谈谈。");
                return;
            }

            used = disableAfterUse;
            if (UIRoot.Instance != null) UIRoot.Instance.HidePrompt();
            if (player != null) player.SetControl(false);
            if (storyPlayer != null) storyPlayer.BeginAtNode(startNodeId);
        }
    }
}

