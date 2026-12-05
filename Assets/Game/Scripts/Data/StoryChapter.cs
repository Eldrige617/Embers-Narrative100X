using System;
using System.Collections.Generic;
using UnityEngine;

namespace Embers.Data
{
    [Serializable]
    public class StoryLine
    {
        public string speaker;
        [TextArea(2, 6)] public string text;
        public Sprite portrait;
        public bool portraitRight = true;
    }

    [Serializable]
    public class StoryChoice
    {
        public string text;
        public string nextNodeId;
        public int trustDelta;
        public List<string> submitEvidenceIds = new List<string>();
        public bool submitRevolver;
        public string setFlag;
        public bool requiresB2;
    }

    [Serializable]
    public class StoryNode
    {
        public string id;
        public List<string> enterGrantEvidenceIds = new List<string>();
        public int enterTrustDelta;
        public string enterSetFlag;
        public List<StoryLine> lines = new List<StoryLine>();
        public List<StoryChoice> choices = new List<StoryChoice>();
        public string nextNodeId;
        /// <summary>进入节点时播放的音效：gunshot / rain_stop。</summary>
        public string enterSfx;
        /// <summary>对话结束后回到探索，不完成整章（用于 NPC/可重复事件）。</summary>
        public bool returnToExploration;
    }

    [CreateAssetMenu(menuName = "Embers/Story Chapter", fileName = "Chapter_")]
    public class StoryChapter : ScriptableObject
    {
        public string chapterId;
        public string title;
        public string location;
        public string objective;
        public string startNodeId;
        public List<StoryNode> nodes = new List<StoryNode>();

        public StoryNode GetNode(string id)
        {
            if (string.IsNullOrEmpty(id)) return null;
            return nodes.Find(n => n != null && n.id == id);
        }
    }
}
