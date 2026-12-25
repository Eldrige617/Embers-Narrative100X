// ============================================================
// 《余烬》EMBERS · Unity 2D 叙事原型
// 文件：CameraFollow2D.cs
// 职责：单屏关卡跟随相机：只跟 X，Y 固定，并限制在背景安全区。
// 说明：挂在 Main Camera 上；第一章使用。
// ============================================================
using UnityEngine;

namespace Embers.World
{
    /// <summary>单屏关卡的最小跟随相机：只跟 X，Y 固定，并限制在背景安全区内。</summary>
    public class CameraFollow2D : MonoBehaviour
    {
        // 跟随目标（第一章的 Player）。
        public Transform target;
        public float smooth = 4f;
        public float minX = -0.5f;
        public float maxX = 0.5f;
        public float fixedY;
        void Start()
        {
            // 计算 Y 固定值。
            fixedY = transform.position.y;
        }

        // LateUpdate：等玩家移动完再平滑跟随，只跟 X。
        private void LateUpdate()
        {
            if (target == null) return;
            float x = Mathf.Clamp(target.position.x, minX, maxX);
            var desired = new Vector3(x, fixedY, -10f);
            transform.position = Vector3.Lerp(transform.position, desired, 1f - Mathf.Exp(-smooth * Time.deltaTime));
        }
    }
}
