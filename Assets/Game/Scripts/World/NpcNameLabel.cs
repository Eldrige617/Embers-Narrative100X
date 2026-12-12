// ============================================================
// 《余烬》EMBERS · Unity 2D 叙事原型
// 文件：NpcNameLabel.cs
// 职责：在角色头顶显示中文名字。
// 说明：用 UIRoot 的 Screen Space Canvas + TMP 做标签，避免世界空间 TMP 被 Sprite 遮挡。
// ============================================================
using Embers.UI;
using TMPro;
using UnityEngine;

namespace Embers.World
{
    /// <summary>把角色世界坐标投影到屏幕，在 Canvas 顶部绘制名字。</summary>
    [SelectionBase]
    public class NpcNameLabel : MonoBehaviour
    {
        public string displayName = "";
        public float height = 5.4f;
        public float fontSize = 6f;
        // 保留字段兼容旧场景；UI 标签以 fontSize 的倍数计算。
        public float labelScale = 0.14f;
        public Color color = new Color(0.96f, 0.9f, 0.76f, 1f);

        private TextMeshProUGUI label;
        private RectTransform canvasRect;
        private Camera worldCamera;

        private void Start()
        {
            if (string.IsNullOrEmpty(displayName)) return;
            if (UIRoot.Instance == null) return;

            canvasRect = UIRoot.Instance.transform as RectTransform;
            worldCamera = Camera.main;
            if (canvasRect == null) return;

            var go = new GameObject("NameLabel", typeof(RectTransform), typeof(TextMeshProUGUI));
            go.transform.SetParent(canvasRect, false);
            label = go.GetComponent<TextMeshProUGUI>();
            label.text = displayName;
            label.font = FontProvider.Sans;
            if (label.font != null) label.fontSharedMaterial = label.font.material;
            label.fontSize = Mathf.Max(20f, fontSize * 4f);
            label.alignment = TextAlignmentOptions.Center;
            label.color = color;
            label.enableWordWrapping = false;
            label.overflowMode = TextOverflowModes.Overflow;
            label.raycastTarget = false;
            label.rectTransform.sizeDelta = new Vector2(420f, 90f);
            label.rectTransform.pivot = new Vector2(0.5f, 0f);
        }

        private void OnDestroy()
        {
            // 标签挂在常驻 UIRoot 下，角色销毁时要一起清掉。
            if (label != null) Destroy(label.gameObject);
        }

        private void LateUpdate()
        {
            if (label == null) return;
            if (worldCamera == null) worldCamera = Camera.main;
            if (worldCamera == null) return;

            var world = transform.position + Vector3.up * height;
            var screen = worldCamera.WorldToScreenPoint(world);
            if (screen.z < 0f)
            {
                label.enabled = false;
                return;
            }

            label.enabled = true;
            Vector2 local;
            RectTransformUtility.ScreenPointToLocalPointInRectangle(
                canvasRect, screen, null, out local);
            label.rectTransform.anchoredPosition = local;
            label.transform.SetAsLastSibling();
        }
    }
}
