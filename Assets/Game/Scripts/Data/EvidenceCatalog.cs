using System.Collections.Generic;
using UnityEngine;

namespace Embers.Data
{
    [CreateAssetMenu(menuName = "Embers/Evidence Catalog", fileName = "EvidenceCatalog")]
    public class EvidenceCatalog : ScriptableObject
    {
        public List<EvidenceDefinition> evidence = new List<EvidenceDefinition>();

        public EvidenceDefinition Get(string id)
        {
            if (string.IsNullOrEmpty(id)) return null;
            return evidence.Find(e => e != null && e.id == id);
        }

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
