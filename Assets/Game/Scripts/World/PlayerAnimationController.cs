// ============================================================
// 《余烬》EMBERS · Unity 2D 叙事原型
// 文件：PlayerAnimationController.cs
// 职责：根据 PlayerMotor2D 的移动/落地状态播放待机、行走、空中动画，并翻转朝向。
// 说明：挂在 Player.prefab 的 Sprite 子物体上，Animator 也挂同一物体。
// ============================================================
using UnityEngine;
using Embers.World;

/// <summary>
/// 玩家动画桥接：只读 PlayerMotor2D 状态，不参与移动/碰撞逻辑。
/// </summary>
public class PlayerAnimationController : MonoBehaviour
{
    [Header("引用")]
    public Animator animator;              // 拖入 Animator
    public PlayerMotor2D playerMotor;      // 拖入 PlayerMotor2D（或自动找）
    public SpriteRenderer spriteRenderer;  // 拖入 SpriteRenderer
    
    [Header("动画名称")]
    public string idleAnim = "沈烬待机";
    public string runAnim = "沈烬行走";
    
    private void Start()
    {
        // 自动找引用
        if (animator == null) animator = GetComponent<Animator>();
        if (playerMotor == null) playerMotor = GetComponent<PlayerMotor2D>();
        if (spriteRenderer == null) spriteRenderer = GetComponent<SpriteRenderer>();
    }
    
    private void Update()
    {
        if (animator == null || playerMotor == null) return;
        
        // 获取玩家状态
        bool grounded = playerMotor.IsGrounded();
        float horizontal = Input.GetAxis("Horizontal");
        
        // 翻转角色
        if (spriteRenderer != null)
        {
            if (horizontal > 0.01f) spriteRenderer.flipX = false;
            else if (horizontal < -0.01f) spriteRenderer.flipX = true;
        }
        
        // 切换动画
        if (grounded)
        {
            if (Mathf.Abs(horizontal) > 0.01f)
                PlayAnim(runAnim);
            else
                PlayAnim(idleAnim);
        }
        else
        {
            // 空中用跑步动画（或留空）
            PlayAnim(runAnim);
        }
    }
    
    private void PlayAnim(string animName)
    {
        if (string.IsNullOrEmpty(animName)) return;
        
        // 只有当前不是这个动画时才切换（防止重复调用）
        if (!animator.GetCurrentAnimatorStateInfo(0).IsName(animName))
        {
            animator.Play(animName);
        }
    }
}