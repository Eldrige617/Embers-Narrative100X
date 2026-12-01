using System;
using System.Collections.Generic;

namespace Embers.Core
{
    /// <summary>
    /// 全局剧情状态。纯数据类，不依赖场景，便于存档与编辑器测试。
    /// </summary>
    [Serializable]
    public class GameState
    {
        public string currentChapter = "Chapter01_Parking";
        public int trust;
        public List<string> evidenceOwned = new List<string>();
        public List<string> evidenceSubmitted = new List<string>();
        public bool revolverHandedIn;
        public List<string> flags = new List<string>();
        public int deaths;

        public bool HasEvidence(string id)
        {
            return !string.IsNullOrEmpty(id) && evidenceOwned.Contains(id);
        }

        public bool HasSubmitted(string id)
        {
            return !string.IsNullOrEmpty(id) && evidenceSubmitted.Contains(id);
        }

        public bool HasFlag(string flag)
        {
            return !string.IsNullOrEmpty(flag) && flags.Contains(flag);
        }

        public bool AddEvidence(string id)
        {
            if (string.IsNullOrEmpty(id) || evidenceOwned.Contains(id)) return false;
            evidenceOwned.Add(id);
            return true;
        }

        public bool SubmitEvidence(string id)
        {
            if (string.IsNullOrEmpty(id) || !evidenceOwned.Contains(id)) return false;
            if (evidenceSubmitted.Contains(id)) return false;
            evidenceSubmitted.Add(id);
            return true;
        }

        public void AddTrust(int delta)
        {
            trust = Math.Max(0, Math.Min(100, trust + delta));
        }

        public void SetFlag(string flag)
        {
            if (!string.IsNullOrEmpty(flag) && !flags.Contains(flag)) flags.Add(flag);
        }

        public void Reset()
        {
            currentChapter = "Chapter01_Parking";
            trust = 0;
            evidenceOwned.Clear();
            evidenceSubmitted.Clear();
            revolverHandedIn = false;
            flags.Clear();
            deaths = 0;
        }
    }
}
