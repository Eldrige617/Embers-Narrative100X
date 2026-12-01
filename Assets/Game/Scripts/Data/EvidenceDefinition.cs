using System.Collections.Generic;
using UnityEngine;

namespace Embers.Data
{
    [CreateAssetMenu(menuName = "Embers/Evidence Definition", fileName = "Evidence_")]
    public class EvidenceDefinition : ScriptableObject
    {
        public string id;
        public string displayName;
        [TextArea(3, 8)] public string description;
        public string source;
        public bool required = true;
        public int order;
    }

}
