using System;
using UnityEngine;

namespace Embers.Confrontation
{
    [Serializable]
    public class EvidenceReaction
    {
        [Tooltip("与 EvidenceDefinition.id 一致：letter / ledger / tape / receipt / tip / roster / revolver")]
        public string evidenceId;
        [Tooltip("心理数值变化，可以是负数。")]
        public int delta;
        [TextArea(2, 5)] public string response;
        [Tooltip("在梁警官处出示后，同时写入原证据系统的“已提交”状态。")]
        public bool submitEvidence;
        [Tooltip("上交左轮，沿用原 B2 结局条件。")]
        public bool submitRevolver;
        [Tooltip("出牌后立即写入的原剧情 flag，可为空。")]
        public string setFlag;
        [Tooltip("非空时进入特殊结局方向，例如左轮对应 ending_b1。")]
        public string immediateEndingFlag;
    }

    [CreateAssetMenu(menuName = "Embers/Confrontation Definition", fileName = "Confrontation_")]
    public sealed class ConfrontationDefinition : ScriptableObject
    {
        [Header("Identity")]
        public string opponentId;
        public string opponentName;
        public string stageTitle;
        public string psychologyLabel;
        public string sceneName;
        public string nextSceneName;

        [Header("Rules")]
        [Min(1)] public int targetScore = 50;
        [Min(1)] public int maxPlays = 3;

        [Header("Narrative")]
        [TextArea(3, 8)] public string openingText;
        [TextArea(3, 8)] public string successText;
        [TextArea(3, 8)] public string failureText;
        public string successFlag;
        public string failureFlag;

        [Header("Evidence Reactions")]
        public EvidenceReaction[] reactions;

        public EvidenceReaction GetReaction(string evidenceId)
        {
            if (reactions == null) return null;
            foreach (var reaction in reactions)
                if (reaction != null && reaction.evidenceId == evidenceId) return reaction;
            return null;
        }
    }
}

