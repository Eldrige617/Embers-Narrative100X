// ============================================================
// 《余烬》EMBERS · Unity 2D 叙事原型
// 文件：RoomZone.cs
// 职责：区域触发器：进入后更新 HUD 的地点与目标。
// 说明：第一章后巷/仓库外各放一个，不参与剧情分支。
// ============================================================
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

        // 只更新一次 HUD，避免每帧写文本。
        private bool entered;

        private void Reset()
        {
            var col = GetComponent<Collider2D>();
            if (col != null) col.isTrigger = true;
        }

        // 玩家进入区域：更新地点/目标。
        private void OnTriggerEnter2D(Collider2D other)
        {
            if (entered || other.GetComponent<PlayerMotor2D>() == null) return;
            entered = true;
            if (UIRoot.Instance != null) UIRoot.Instance.SetLocation(location, objective);
        }
    }
}
