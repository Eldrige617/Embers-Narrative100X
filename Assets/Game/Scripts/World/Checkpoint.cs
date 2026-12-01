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

        private bool activated;

        private void Reset()
        {
            var col = GetComponent<Collider2D>();
            if (col != null) col.isTrigger = true;
        }

        private void Start()
        {
            var col = GetComponent<Collider2D>();
            if (col != null) col.isTrigger = true;
            if (respawnPoint == null) respawnPoint = transform;
            if (lamp == null) lamp = GetComponent<SpriteRenderer>();
        }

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
