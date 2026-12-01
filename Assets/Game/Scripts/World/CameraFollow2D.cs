using UnityEngine;

namespace Embers.World
{
    /// <summary>单屏关卡的最小跟随相机：只跟 X，Y 固定，并限制在背景安全区内。</summary>
    public class CameraFollow2D : MonoBehaviour
    {
        public Transform target;
        public float smooth = 4f;
        public float minX = -0.5f;
        public float maxX = 0.5f;
        public float fixedY = 0.2f;

        private void LateUpdate()
        {
            if (target == null) return;
            float x = Mathf.Clamp(target.position.x, minX, maxX);
            var desired = new Vector3(x, fixedY, -10f);
            transform.position = Vector3.Lerp(transform.position, desired, 1f - Mathf.Exp(-smooth * Time.deltaTime));
        }
    }
}
