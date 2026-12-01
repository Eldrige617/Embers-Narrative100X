using System.Collections;
using Embers.Core;
using Embers.UI;
using UnityEngine;

namespace Embers.World
{
    /// <summary>
    /// 最小 2D 平台移动：A/D 或方向键，Space 跳跃；用于探索层脚手架。
    /// 正式版可在此基础上替换成完整角色控制器/动画状态机。
    /// </summary>
    [RequireComponent(typeof(Rigidbody2D), typeof(BoxCollider2D))]
    public class PlayerMotor2D : MonoBehaviour
    {
        [Header("Move")]
        public float moveSpeed = 6f;
        public float jumpSpeed = 8.5f;
        public float gravityScale = 2.5f;
        public float coyoteTime = 0.12f;
        public float jumpBuffer = 0.10f;

        [Header("Ground")]
        public LayerMask groundMask;
        public Vector2 groundCheckSize = new Vector2(0.7f, 0.12f);
        public float groundCheckOffset = 0.06f;

        [Header("Visual")]
        public SpriteRenderer spriteRenderer;

        public bool ControlEnabled { get; private set; } = true;

        private Rigidbody2D rb;
        private float coyote;
        private float buffer;
        private bool grounded;
        private float horizontal;
        private Vector3 spawn;
        private Vector3 checkpointPosition;
        private bool dying;

        private void Awake()
        {
            rb = GetComponent<Rigidbody2D>();
            rb.gravityScale = gravityScale;
            rb.freezeRotation = true;
            spawn = transform.position;
            checkpointPosition = spawn;
        }

        public void SetControl(bool enabled)
        {
            ControlEnabled = enabled;
            if (!enabled)
            {
                horizontal = 0f;
                if (rb != null) rb.velocity = new Vector2(0f, rb.velocity.y);
            }
        }

        public void SetCheckpoint(Vector3 position)
        {
            checkpointPosition = position;
        }

        public void Respawn(Vector3 position)
        {
            transform.position = position;
            if (rb != null) rb.velocity = Vector2.zero;
        }

        private void Update()
        {
            if (Time.timeScale <= 0f) return;

            if (ControlEnabled && !dying && Input.GetKeyDown(KeyCode.R))
            {
                Respawn(checkpointPosition);
                return;
            }

            if (!ControlEnabled)
            {
                horizontal = 0f;
                return;
            }

            bool left = Input.GetKey(KeyCode.A) || Input.GetKey(KeyCode.LeftArrow);
            bool right = Input.GetKey(KeyCode.D) || Input.GetKey(KeyCode.RightArrow);
            horizontal = left == right ? 0f : (right ? 1f : -1f);

            if (spriteRenderer != null)
            {
                if (horizontal > 0.01f) spriteRenderer.flipX = true;
                else if (horizontal < -0.01f) spriteRenderer.flipX = false;
            }

            grounded = IsGrounded();
            if (grounded) coyote = coyoteTime;
            else coyote = Mathf.Max(0f, coyote - Time.deltaTime);

            if (Input.GetKeyDown(KeyCode.Space)) buffer = jumpBuffer;
            else buffer = Mathf.Max(0f, buffer - Time.deltaTime);

            if (buffer > 0f && coyote > 0f)
            {
                rb.velocity = new Vector2(rb.velocity.x, jumpSpeed);
                buffer = 0f;
                coyote = 0f;
            }

            if (transform.position.y < -9f) Die();
        }

        private void FixedUpdate()
        {
            if (rb == null) return;
            if (!ControlEnabled || Time.timeScale <= 0f)
            {
                rb.velocity = new Vector2(0f, rb.velocity.y);
                return;
            }
            rb.velocity = new Vector2(horizontal * moveSpeed, rb.velocity.y);
        }

        public void Die()
        {
            if (!dying) StartCoroutine(DieRoutine());
        }

        private IEnumerator DieRoutine()
        {
            dying = true;
            SetControl(false);
            if (rb != null) rb.velocity = Vector2.zero;

            var ui = UIRoot.Instance;
            if (ui != null && ui.Fader != null) yield return ui.Fader.FadeOut(0.22f);
            if (GameManager.Instance != null) GameManager.Instance.NotifyDeath();

            transform.position = checkpointPosition;
            if (rb != null) rb.velocity = Vector2.zero;
            yield return new WaitForSecondsRealtime(0.12f);

            if (ui != null && ui.Fader != null) yield return ui.Fader.FadeIn(0.28f);
            SetControl(true);
            dying = false;
        }

        public bool IsGrounded()
        {
            var center = (Vector2)transform.position + Vector2.down * groundCheckOffset;
            return Physics2D.OverlapBox(center, groundCheckSize, 0f, groundMask) != null;
        }

        private void OnDrawGizmosSelected()
        {
            Gizmos.color = Color.yellow;
            Gizmos.DrawWireCube((Vector2)transform.position + Vector2.down * groundCheckOffset, groundCheckSize);
        }
    }
}


