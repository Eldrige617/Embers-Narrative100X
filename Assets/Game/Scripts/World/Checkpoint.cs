// ============================================================
// 《余烬》EMBERS · Unity 2D 叙事原型
// 文件：Checkpoint.cs
// 职责：检查点：玩家第一次进入时记录重生点并点亮灯。
// 说明：场景里的 Checkpoint_A/B；PlayerMotor2D 死亡后回到这里。
// ============================================================
using Embers.Core;
using UnityEngine;

namespace Embers.World
{
    /// <summary>检查点：玩家第一次进入时记录重生点，并把灯点亮。</summary>
    [RequireComponent(typeof(Collider2D))]
    public class Checkpoint : MonoBehaviour
    {
        public string id = "cp01";
        public Transform respawnPoint;
        public SpriteRenderer lamp;
        public Color activeColor = new Color(0.95f, 0.62f, 0.30f, 1f);

        // 只激活一次；重复进入不重复提示。
        private bool activated;

        private void Reset()
        {
            var col = GetComponent<Collider2D>();
            if (col != null) col.isTrigger = true;
        }

        // Start：确保触发器设置正确，并自动找灯/自身作为重生点。
        private void Start()
        {
            var col = GetComponent<Collider2D>();
            if (col != null) col.isTrigger = true;
            if (respawnPoint == null) respawnPoint = transform;
            if (lamp == null) lamp = GetComponent<SpriteRenderer>();
        }

        // 玩家进入：记录重生点、点亮灯、Toast 提示。
        private void OnTriggerEnter2D(Collider2D other)
        {
            if (activated) return;
            var player = other.GetComponent<PlayerMotor2D>();
            if (player == null) return;

            activated = true;
            player.SetCheckpoint(respawnPoint.position);
            if (lamp != null) lamp.color = activeColor;
            if (GameManager.Instance != null) GameManager.Instance.Toast("检查点已激活。");
        }
    }
}
