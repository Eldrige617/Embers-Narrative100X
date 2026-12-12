// ============================================================
// 《余烬》EMBERS · Unity 2D 叙事原型
// 文件：StoryChapter.cs
// 职责：剧情数据结构：章节、节点、台词、选项、进入效果。
// 说明：策划主要改这些 ScriptableObject；StoryPlayer 负责按节点播放。
// ============================================================
using System;
using System.Collections.Generic;
using UnityEngine;

namespace Embers.Data
{
    [Serializable]
    public class StoryLine
    {
        // 显示在对话框左上角的说话人名。
        public string speaker;
        // 正文；支持 TMP 富文本。
        [TextArea(2, 6)] public string text;
        // 右侧立绘；留空则隐藏立绘。
        public Sprite portrait;
        // 全屏 CG；留空则沿用场景画面。用于序章剪影、老幕僚死亡、章节卡。
        public Sprite fullscreen;
        public bool portraitRight = true;
    }

    [Serializable]
    public class StoryChoice
    {
        // 选项显示文本。
        public string text;
        // 选中后跳转的节点 id。
        public string nextNodeId;
        // 选中后即时改变的信任值。
        public int trustDelta;
        // 选中后提交的证据 id 列表。
        public List<string> submitEvidenceIds = new List<string>();
        // 选中后是否上交左轮。
        public bool submitRevolver;
        // 选中后写入的剧情 flag。
        public string setFlag;
        // 仅当 CanUnlockB2() 为 true 时才可选。
        public bool requiresB2;
    }

    [Serializable]
    public class StoryNode
    {
        // 节点唯一 id；所有跳转都靠它。
        public string id;
        // 进入节点时自动获得的证据。
        public List<string> enterGrantEvidenceIds = new List<string>();
        // 进入节点时自动改变的信任。
        public int enterTrustDelta;
        // 进入节点时写入的 flag（如 ghost_talked）。
        public string enterSetFlag;
        // 本节点的台词序列；播完后再处理选项/跳转。
        public List<StoryLine> lines = new List<StoryLine>();
        // 有选项时暂停推进，等待玩家选择。
        public List<StoryChoice> choices = new List<StoryChoice>();
        // 台词/选项处理完后自动跳转的节点；为空表示节点结束。
        public string nextNodeId;
        // 进入节点时播放的音效：gunshot / rain_stop。
        public string enterSfx;
        // true：对话结束回探索；false：完成整章/进结局。
        public bool returnToExploration;
    }

    [CreateAssetMenu(menuName = "Embers/Story Chapter", fileName = "Chapter_")]
    public class StoryChapter : ScriptableObject
    {
        // 章节唯一 id；SceneFlow 用它映射场景。
        public string chapterId;
        // HUD/暂停界面显示的章节名。
        public string title;
        // HUD 显示的地点与时间。
        public string location;
        // HUD 当前目标。
        public string objective;
        // 章节默认起点；StoryPlayer 从这里开始。
        public string startNodeId;
        // 可选的“开场自白”节点：探索场景开始时自动播一次，播完回到探索。
        public string introNodeId;
        // 本章全部节点；节点 id 必须唯一。
        public List<StoryNode> nodes = new List<StoryNode>();

        // 按 id 找节点；找不到返回 null，由 StoryPlayer 兜底。
        public StoryNode GetNode(string id)
        {
            if (string.IsNullOrEmpty(id)) return null;
            return nodes.Find(n => n != null && n.id == id);
        }
    }
}
