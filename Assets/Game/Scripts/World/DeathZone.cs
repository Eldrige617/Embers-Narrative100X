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

        private void OnTriggerEnter2D(Collider2D other)
        {
            var player = other.GetComponent<PlayerMotor2D>();
            if (player != null) player.Die();
        }
    }
}
