using Embers.UI;
using UnityEngine;

namespace Embers.World
{
    /// <summary>进入新区域时更新 HUD 地点/目标，作为多房间的最轻量提示。</summary>
    [RequireComponent(typeof(Collider2D))]
    public class RoomZone : MonoBehaviour
    {
        public string location = "后巷 · 23:58";
        public string objective = "找到鬼哥的储物箱。";

        private bool entered;

        private void Reset()
        {
            var col = GetComponent<Collider2D>();
            if (col != null) col.isTrigger = true;
        }

        private void OnTriggerEnter2D(Collider2D other)
        {
            if (entered || other.GetComponent<PlayerMotor2D>() == null) return;
            entered = true;
            if (UIRoot.Instance != null) UIRoot.Instance.SetLocation(location, objective);
        }
    }
}
