// ============================================================
// 《余烬》EMBERS · Unity 2D 叙事原型
// 文件：EvidenceCatalog.cs
// 职责：证据总表：集中登记 4 件必要证据 + 3 件可选证据。
// 说明：作为 ScriptableObject 被 GameManager 引用，避免运行时到处找资产。
// ============================================================
using System.Collections.Generic;
using UnityEngine;

namespace Embers.Data
{
    [CreateAssetMenu(menuName = "Embers/Evidence Catalog", fileName = "EvidenceCatalog")]
    public class EvidenceCatalog : ScriptableObject
    {
        // 7 件证据：4 必要 + 3 可选，顺序按 order 字段。
        public List<EvidenceDefinition> evidence = new List<EvidenceDefinition>();

        // id 查询；找不到返回 null，调用方负责警告。
        public EvidenceDefinition Get(string id)
        {
            if (string.IsNullOrEmpty(id)) return null;
            return evidence.Find(e => e != null && e.id == id);
        }

        // B2 判定只需要遍历必要证据。
        public IEnumerable<EvidenceDefinition> Required
        {
            get
            {
                foreach (var e in evidence)
                    if (e != null && e.required)
                        yield return e;
            }
        }
    }
}
