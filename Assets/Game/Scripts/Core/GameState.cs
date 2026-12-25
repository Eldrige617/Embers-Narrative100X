// ============================================================
// 《余烬》EMBERS · Unity 2D 叙事原型
// 文件：GameState.cs
// 职责：可序列化存档数据：当前章节、信任、证据、flag、死亡数。
// 说明：纯数据类，不依赖场景；GameManager 持有它，SaveSystem 负责读写。
// ============================================================
using System;
using System.Collections.Generic;

namespace Embers.Core
{
    // 单个对手的对峙进度：每张牌每场只能用一次，出牌次数与结果都可存档。
    [Serializable]
    public class ConfrontationRecord
    {
        public string opponentId;
        public int score;
        public int playsUsed;
        public bool resolved;
        public bool success;
        public List<string> usedEvidenceIds = new List<string>();
    }

    /// <summary>
    /// 全局剧情状态。纯数据类，不依赖场景，便于存档与编辑器测试。
    /// </summary>
    [Serializable]
    public class GameState
    {
        // 当前章节 id；ContinueGame 用它决定读档后进哪个场景。
        public string currentChapter = "Chapter01_Parking";
        // 信任 0–100；B2 需要 ≥ 50。
        public int trust;
        // 已获得（持有）的证据 id。
        public List<string> evidenceOwned = new List<string>();
        // 已提交给梁警官的证据 id；与“持有”分开。
        public List<string> evidenceSubmitted = new List<string>();
        // 父亲旧左轮是否已上交；B2 前置。
        public bool revolverHandedIn;
        // 剧情 flag：ghost_talked、ending_b2 等。
        public List<string> flags = new List<string>();
        // 死亡次数；暂停界面显示。
        public int deaths;
        // 鬼哥、梁警官、周伯的对峙进度；旧存档没有该列表时会自动初始化。
        public List<ConfrontationRecord> confrontations = new List<ConfrontationRecord>();

        public ConfrontationRecord GetConfrontation(string opponentId)
        {
            if (confrontations == null) confrontations = new List<ConfrontationRecord>();
            var record = confrontations.Find(item => item != null && item.opponentId == opponentId);
            if (record == null)
            {
                record = new ConfrontationRecord { opponentId = opponentId };
                confrontations.Add(record);
            }
            if (record.usedEvidenceIds == null) record.usedEvidenceIds = new List<string>();
            return record;
        }

        // 证据阶段：0 未拿到密信，1 拿到密信，3 拿到账本+磁带。
        // 目标流程里的 0→1 与 2→3 用这个派生值展示，不额外存一份容易失同步的字段。
        public int EvidenceStage
        {
            get
            {
                if (HasEvidence("ledger") && HasEvidence("tape")) return 3;
                if (HasEvidence("letter")) return 1;
                return 0;
            }
        }

        // 只读查询：是否持有某证据。
        public bool HasEvidence(string id)
        {
            return !string.IsNullOrEmpty(id) && evidenceOwned.Contains(id);
        }

        // 只读查询：是否已提交某证据。
        public bool HasSubmitted(string id)
        {
            return !string.IsNullOrEmpty(id) && evidenceSubmitted.Contains(id);
        }

        // 只读查询：剧情 flag 是否存在。
        public bool HasFlag(string flag)
        {
            return !string.IsNullOrEmpty(flag) && flags.Contains(flag);
        }

        // 返回 false 表示重复获得或 id 为空。
        public bool AddEvidence(string id)
        {
            if (string.IsNullOrEmpty(id) || evidenceOwned.Contains(id)) return false;
            evidenceOwned.Add(id);
            return true;
        }

        // 必须先持有；重复提交返回 false。
        public bool SubmitEvidence(string id)
        {
            if (string.IsNullOrEmpty(id) || !evidenceOwned.Contains(id)) return false;
            if (evidenceSubmitted.Contains(id)) return false;
            evidenceSubmitted.Add(id);
            return true;
        }

        // 自动夹紧到 0–100，避免剧情数值溢出。
        public void AddTrust(int delta)
        {
            trust = Math.Max(0, Math.Min(100, trust + delta));
        }

        public void SetFlag(string flag)
        {
            if (!string.IsNullOrEmpty(flag) && !flags.Contains(flag)) flags.Add(flag);
        }

        // 清除一次性流程标记，例如医院卡牌对峙的待完成状态。
        public bool ClearFlag(string flag)
        {
            return !string.IsNullOrEmpty(flag) && flags.Remove(flag);
        }

        // 清空全部进度；保留给测试/新游戏使用。
        public void Reset()
        {
            currentChapter = "Chapter01_Parking";
            trust = 0;
            evidenceOwned.Clear();
            evidenceSubmitted.Clear();
            revolverHandedIn = false;
            flags.Clear();
            deaths = 0;
            if (confrontations != null) confrontations.Clear();
        }
    }
}

