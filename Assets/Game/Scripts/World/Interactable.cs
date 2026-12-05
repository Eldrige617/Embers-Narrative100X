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
    /// <summary>场景里的可交互触发器：靠近显示提示，按 E 启动一段剧情。</summary>
    [RequireComponent(typeof(Collider2D))]
    public class Interactable : MonoBehaviour
    {
        public string prompt = "按 E 查看";
        public string startNodeId = "start";
        // 非空时，必须先拥有该 flag 才能交互（储物箱需要 ghost_talked）。
        public string requiredFlag;
        // 前置条件不满足时的提示，不同 NPC 可以写不同的话。
        public string requiredFlagHint = "先和鬼哥谈谈。";
        public StoryPlayer storyPlayer;
        public PlayerMotor2D player;
        public bool disableAfterUse = true;

        // 玩家是否在触发器内；决定 E 是否有效。
        private bool playerInside;
        private bool used;

        private void Reset()
        {
            var col = GetComponent<Collider2D>();
            if (col != null) col.isTrigger = true;
        }

        // Start：强制触发器，并自动找 StoryPlayer / PlayerMotor2D。
        private void Start()
        {
            var col = GetComponent<Collider2D>();
            if (col != null) col.isTrigger = true;
            if (storyPlayer == null) storyPlayer = FindObjectOfType<StoryPlayer>();
            if (player == null) player = FindObjectOfType<PlayerMotor2D>();
        }

        // 玩家进入：显示“按 E ...”提示。
        private void OnTriggerEnter2D(Collider2D other)
        {
            if (other.GetComponent<PlayerMotor2D>() == null) return;
            playerInside = true;
            if (!used && UIRoot.Instance != null) UIRoot.Instance.ShowPrompt(prompt);
        }

        // 玩家离开：收起提示。
        private void OnTriggerExit2D(Collider2D other)
        {
            if (other.GetComponent<PlayerMotor2D>() == null) return;
            playerInside = false;
            if (UIRoot.Instance != null) UIRoot.Instance.HidePrompt();
        }

        // Update：E 交互；检查 requiredFlag，锁定玩家并启动剧情。
        private void Update()
        {
            if (!playerInside || used || Time.timeScale <= 0f) return;
            if (!Input.GetKeyDown(KeyCode.E)) return;
            if (storyPlayer != null && storyPlayer.IsPlaying) return;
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
    }
}

