// ============================================================
// 《余烬》EMBERS · Unity 2D 叙事原型
// 文件：SceneActorMarker.cs
// 职责：给静态人物根节点一个 SelectionBase 标记。
// 说明：在 Scene 里点角色时优先选中根节点，避免误选带 Animator 的 Sprite 子物体。
// ============================================================
using UnityEngine;

namespace Embers.World
{
    [SelectionBase]
    public class SceneActorMarker : MonoBehaviour
    {
    }
}
