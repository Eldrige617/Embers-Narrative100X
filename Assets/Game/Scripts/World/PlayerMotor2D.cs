// ============================================================
// 《余烬》EMBERS · Unity 2D 叙事原型
// 文件：PlayerMotor2D.cs
// 职责：第一章玩家控制器：移动、跳跃、地面检测、检查点与死亡重生。
// 说明：挂在 Player.prefab 上；R 可回检查点。
// ============================================================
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
    [SelectionBase]
    [RequireComponent(typeof(Rigidbody2D), typeof(BoxCollider2D))]
    public class PlayerMotor2D : MonoBehaviour
    {
        [Header("Move")]
        // 移动/跳跃手感参数，全部可在 Inspector 调。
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

        // 对话/死亡时关闭输入；StoryPlayer 会用到。
        public bool ControlEnabled { get; private set; } = true;

        private Rigidbody2D rb;
        private float coyote;
        private float buffer;
        private float stepTimer;
        private bool grounded;
        private float horizontal;
        private Vector3 spawn;
        private Vector3 checkpointPosition;
        private bool dying;

        // Awake：缓存 Rigidbody、记录初始出生点。
        private void Awake()
        {
            rb = GetComponent<Rigidbody2D>();
            rb.gravityScale = gravityScale;
            rb.freezeRotation = true;
            spawn = transform.position;
            checkpointPosition = spawn;
        }

        // 开关玩家输入；关闭时立刻水平减速。
        public void SetControl(bool enabled)
        {
            ControlEnabled = enabled;
            if (!enabled)
            {
                horizontal = 0f;
                if (rb != null) rb.velocity = new Vector2(0f, rb.velocity.y);
            }
        }

        // 检查点调用：记录下一次死亡的重生位置。
        public void SetCheckpoint(Vector3 position)
        {
            checkpointPosition = position;
        }

        // 立即传送到指定位置并清速度（R 键/死亡用）。
        public void Respawn(Vector3 position)
        {
            transform.position = position;
            if (rb != null) rb.velocity = Vector2.zero;
        }

        // Update：输入、土狼时间、跳跃缓冲、R 回检查点、掉坑检测。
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
                // 动画素材默认面朝右：向右不翻转，向左翻转。
                if (horizontal > 0.01f) spriteRenderer.flipX = false;
                else if (horizontal < -0.01f) spriteRenderer.flipX = true;
            }

            grounded = IsGrounded();
            if (grounded) coyote = coyoteTime;
            else coyote = Mathf.Max(0f, coyote - Time.deltaTime);

            // 湿地面脚步：只在接地移动时播放，音量由 AudioDirector 控制。
            if (grounded && Mathf.Abs(horizontal) > 0.01f)
            {
                stepTimer -= Time.deltaTime;
                if (stepTimer <= 0f)
                {
                    stepTimer = 0.34f;
                    if (GameManager.Instance != null && GameManager.Instance.Audio != null)
                        GameManager.Instance.Audio.PlayFootstep();
                }
            }
            else
            {
                stepTimer = 0f;
            }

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

        // FixedUpdate：统一设置水平速度，保留重力产生的 Y 速度。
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

        // 死亡入口：防止重复触发，启动淡出/重生协程。
        public void Die()
        {
            if (!dying) StartCoroutine(DieRoutine());
        }

        // 死亡流程：淡出 → deaths+1 → 回检查点 → 淡入 → 恢复控制。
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

        // 用 OverlapBox 检测脚下 Ground 层，比射线更适合平台边缘。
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


