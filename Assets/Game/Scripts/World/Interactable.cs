// ============================================================
// 《余烬》EMBERS · Unity 2D 叙事原型
// 文件：Interactable.cs
// 职责：可交互触发器：靠近显示提示，按 E 启动一段剧情。
// 说明：鬼哥 NPC 与第一章储物箱都使用；支持 requiredFlag 前置。
// ============================================================
using Embers.Core;
using Embers.Story;
using Embers.UI;
using UnityEngine;

namespace Embers.World
{
    /// <summary>场景里的 E 交互：可播放对白，也可在对白后或直接启动正式证据对峙。</summary>
    [RequireComponent(typeof(Collider2D))]
    public class Interactable : MonoBehaviour
    {
        [Header("Dialogue")]
        public string prompt = "按 E 看看";
        public string startNodeId = "start";
        public string requiredFlag;
        public string requiredFlagHint = "先去找鬼哥聊聊。";
        public StoryPlayer storyPlayer;
        public PlayerMotor2D player;
        public bool disableAfterUse = true;

        [Header("Optional story confrontation")]
        public bool confrontationAfterUse;
        public bool skipDialogueAndLaunchConfrontation;
        public string dialogueCompletedFlag;
        public string confrontationPrompt = "按 E 把证据亮出来";
        public string opponentId;
        public string confrontationScene;
        public string returnSceneName;
        public string returnNodeId;
        public string pendingFlag;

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
            if (skipDialogueAndLaunchConfrontation) used = true;
            else if (confrontationAfterUse && !string.IsNullOrEmpty(dialogueCompletedFlag) &&
                     GameManager.Instance != null && GameManager.Instance.State.HasFlag(dialogueCompletedFlag))
                used = true;
        }

        private void OnTriggerEnter2D(Collider2D other)
        {
            if (other.GetComponent<PlayerMotor2D>() == null) return;
            playerInside = true;
            ShowCurrentPrompt();
        }

        private void OnTriggerExit2D(Collider2D other)
        {
            if (other.GetComponent<PlayerMotor2D>() == null) return;
            playerInside = false;
            if (UIRoot.Instance != null) UIRoot.Instance.HidePrompt();
        }

        private void Update()
        {
            if (playerInside && CanLaunchConfrontation() &&
                (storyPlayer == null || !storyPlayer.IsPlaying) && UIRoot.Instance != null)
                UIRoot.Instance.ShowPrompt(confrontationPrompt);
            if (Input.GetKeyDown(KeyCode.E)) TryInteract();
        }

        /// <summary>Update 接收 E；公开此方法便于剧情验收复用完全相同的交互检查。</summary>
        public void TryInteract()
        {
            if (!playerInside || Time.timeScale <= 0f || SceneFlow.IsTransitioning) return;
            if (storyPlayer != null && storyPlayer.IsPlaying) return;
            if (CanLaunchConfrontation())
            {
                LaunchConfrontation();
                return;
            }
            if (used) return;
            if (!string.IsNullOrEmpty(requiredFlag) && GameManager.Instance != null
                && !GameManager.Instance.State.HasFlag(requiredFlag))
            {
                GameManager.Instance.Toast(requiredFlagHint);
                return;
            }

            used = disableAfterUse;
            if (UIRoot.Instance != null) UIRoot.Instance.HidePrompt();
            if (player != null) player.SetControl(false);
            if (storyPlayer != null) storyPlayer.BeginAtNode(startNodeId);
        }

        public bool CanLaunchConfrontation()
        {
            if (!confrontationAfterUse && !skipDialogueAndLaunchConfrontation) return false;
            if (!skipDialogueAndLaunchConfrontation && !used) return false;
            if (string.IsNullOrEmpty(opponentId) || string.IsNullOrEmpty(confrontationScene)) return false;
            return GameManager.Instance == null ||
                   !GameManager.Instance.State.HasFlag(opponentId + "_confrontation_complete");
        }

        private void ShowCurrentPrompt()
        {
            if (UIRoot.Instance == null) return;
            if (CanLaunchConfrontation()) UIRoot.Instance.ShowPrompt(confrontationPrompt);
            else if (!used) UIRoot.Instance.ShowPrompt(prompt);
        }

        private void LaunchConfrontation()
        {
            if (UIRoot.Instance != null) UIRoot.Instance.HidePrompt();
            if (player != null) player.SetControl(false);
            if (GameManager.Instance != null && !string.IsNullOrEmpty(pendingFlag))
                GameManager.Instance.SetFlag(pendingFlag);
            Embers.Confrontation.ConfrontationController.LaunchFromStory(
                opponentId, confrontationScene, returnSceneName, returnNodeId);
        }
    }
}

