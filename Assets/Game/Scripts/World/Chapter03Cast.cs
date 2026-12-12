// ============================================================
// 《余烬》EMBERS · Unity 2D 叙事原型
// 文件：Chapter03Cast.cs
// 职责：鸿门宴的场景人物条件出场：阿七/红姐按信任值决定是否到场。
// 说明：只控制 active；台词与结局由 StoryPlayer / GameManager 处理。
// ============================================================
using Embers.Core;
using UnityEngine;

namespace Embers.World
{
    public class Chapter03Cast : MonoBehaviour
    {
        public GameObject qi;
        public GameObject hong;
        public int companionTrustThreshold = 50;

        private void Start()
        {
            bool present = GameManager.Instance != null &&
                           GameManager.Instance.State.trust >= companionTrustThreshold;
            if (qi != null) qi.SetActive(present);
            if (hong != null) hong.SetActive(present);
        }
    }
}
