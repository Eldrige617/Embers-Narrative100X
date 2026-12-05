// ============================================================
// 《余烬》EMBERS · Unity 2D 叙事原型
// 文件：EvidenceDefinition.cs
// 职责：单件证据的数据定义：id、名称、描述、来源、是否必要、排序。
// 说明：由 EvidenceCatalog 统一持有；证据 UI 与 B2 判定都读这里。
// ============================================================
using System.Collections.Generic;
using UnityEngine;

namespace Embers.Data
{
    [CreateAssetMenu(menuName = "Embers/Evidence Definition", fileName = "Evidence_")]
    public class EvidenceDefinition : ScriptableObject
    {
        // 剧情/存档使用的稳定 id，例如 letter / ledger / tape。
        public string id;
        // UI 显示名称。
        public string displayName;
        // 证据列表中的一句说明。
        [TextArea(3, 8)] public string description;
        // 来源，方便玩家回忆在哪里拿到的。
        public string source;
        // true：B2 必要证据；false：可选证据。
        public bool required = true;
        // 证据列表排序，数值越小越靠前。
        public int order;
    }

}
