using System.Collections;
using Embers.Confrontation;
using Embers.Core;
using UnityEngine;

namespace Embers.Story
{
    /// <summary>正式对峙返回原场景后，从对应成功／失败节点继续，不重播场景开场。</summary>
    [DefaultExecutionOrder(-100)]
    public sealed class ConfrontationStoryReturn : MonoBehaviour
    {
        public StoryPlayer story;
        public string opponentId;
        public string pendingFlag;
        public string fallbackNodeId;
        public string successNodeId;
        public string failureNodeId;
        public string returnObjective;

        private string requestedNode;

        private void Start()
        {
            if (story == null) story = FindObjectOfType<StoryPlayer>();
            requestedNode = ConfrontationController.ConsumeStoryReturnNode();
            bool alreadyCompleted = GameManager.Instance != null &&
                GameManager.Instance.State.HasFlag(opponentId + "_confrontation_complete");
            if (string.IsNullOrEmpty(requestedNode) && !alreadyCompleted) return;
            if (!string.IsNullOrEmpty(requestedNode) && story != null) story.suppressIntro = true;
            StartCoroutine(BeginReturnedStory());
        }

        private IEnumerator BeginReturnedStory()
        {
            // 等 StoryPlayer 完成 chapter、UIRoot 与 Dialogue 绑定。
            yield return null;
            if (Embers.UI.UIRoot.Instance != null)
            {
                Embers.UI.UIRoot.Instance.HidePrompt();
                if (!string.IsNullOrEmpty(returnObjective) && story != null && story.chapter != null)
                    Embers.UI.UIRoot.Instance.SetLocation(story.chapter.location, returnObjective);
            }
            // 读取已完成对峙的存档时也同步目标，但不重播返回对话。
            if (string.IsNullOrEmpty(requestedNode)) yield break;
            if (GameManager.Instance != null)
            {
                if (!string.IsNullOrEmpty(pendingFlag)) GameManager.Instance.ClearFlag(pendingFlag);
                if (GameManager.Instance.State.HasFlag(opponentId + "_confrontation_success") && !string.IsNullOrEmpty(successNodeId))
                    requestedNode = successNodeId;
                else if (GameManager.Instance.State.HasFlag(opponentId + "_confrontation_failure") && !string.IsNullOrEmpty(failureNodeId))
                    requestedNode = failureNodeId;
                else if (!string.IsNullOrEmpty(fallbackNodeId)) requestedNode = fallbackNodeId;
            }
            if (story != null) story.BeginAtNode(requestedNode);
        }
    }
}

