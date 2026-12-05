// ============================================================
// 《余烬》EMBERS · Unity 2D 叙事原型
// 文件：DeathZone.cs
// 职责：死亡区域：掉进深坑或碰到危险区时让玩家死亡。
// 说明：配合 PlayerMotor2D.Die 使用，触发黑屏重生。
// ============================================================
using UnityEngine;

namespace Embers.World
{
    /// <summary>掉进坑/危险区域时触发死亡并重生。</summary>
    [RequireComponent(typeof(Collider2D))]
    public class DeathZone : MonoBehaviour
    {
        private void Reset()
        {
            var col = GetComponent<Collider2D>();
            if (col != null) col.isTrigger = true;
        }

        // 玩家进入危险区：交给 PlayerMotor2D.Die 做淡出重生。
        private void OnTriggerEnter2D(Collider2D other)
        {
            var player = other.GetComponent<PlayerMotor2D>();
            if (player != null) player.Die();
        }
    }
}
