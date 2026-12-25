using UnityEngine;
using TMPro;

namespace Embers.UI
{
    /// <summary>
    /// 可编辑的场景交互标签。节点保存在 UIRoot 预制体中，运行时只负责跟随目标。
    /// </summary>
    public class WorldInteractionPrompt : MonoBehaviour
    {
        private RectTransform rect;
        private RectTransform parentRect;
        private Canvas rootCanvas;
        private CanvasGroup group;
        private TMP_Text actionText;
        private Transform target;

        private void Awake()
        {
            rect = transform as RectTransform;
            parentRect = transform.parent as RectTransform;
            rootCanvas = GetComponentInParent<Canvas>();
            group = GetComponent<CanvasGroup>();
            var action = transform.Find("PromptText");
            if (action != null) actionText = action.GetComponent<TMP_Text>();
        }

        public void Show(string action, Transform worldTarget)
        {
            if (rect == null) Awake();
            target = worldTarget;
            if (actionText != null) actionText.text = action;
            if (!gameObject.activeSelf) gameObject.SetActive(true);
            if (group != null) group.alpha = 1f;
            UpdatePosition();
        }

        public void Hide()
        {
            target = null;
            gameObject.SetActive(false);
        }

        private void LateUpdate()
        {
            UpdatePosition();
        }

        private void UpdatePosition()
        {
            if (rect == null || parentRect == null) return;
            if (target == null)
            {
                rect.anchorMin = new Vector2(0.5f, 0f);
                rect.anchorMax = new Vector2(0.5f, 0f);
                rect.anchoredPosition = new Vector2(0f, 138f);
                return;
            }

            var camera = Camera.main;
            if (camera == null) return;

            Vector3 world = target.position + Vector3.up * 1.35f;
            var renderers = target.GetComponentsInChildren<SpriteRenderer>(false);
            bool foundRenderer = false;
            Bounds bounds = new Bounds(target.position, Vector3.zero);
            foreach (var renderer in renderers)
            {
                if (!renderer.enabled || renderer.sprite == null) continue;
                if (!foundRenderer)
                {
                    bounds = renderer.bounds;
                    foundRenderer = true;
                }
                else bounds.Encapsulate(renderer.bounds);
            }
            if (foundRenderer) world = new Vector3(bounds.center.x, bounds.max.y + 1.65f, target.position.z);

            Vector3 screen = camera.WorldToScreenPoint(world);
            if (screen.z < 0f)
            {
                if (group != null) group.alpha = 0f;
                return;
            }
            if (group != null) group.alpha = 1f;

            rect.anchorMin = new Vector2(0.5f, 0.5f);
            rect.anchorMax = new Vector2(0.5f, 0.5f);
            Camera uiCamera = rootCanvas != null && rootCanvas.renderMode != RenderMode.ScreenSpaceOverlay
                ? rootCanvas.worldCamera : null;
            Vector2 local;
            if (!RectTransformUtility.ScreenPointToLocalPointInRectangle(parentRect, screen, uiCamera, out local)) return;

            float halfWidth = rect.rect.width * 0.5f;
            float halfHeight = rect.rect.height * 0.5f;
            local.x = Mathf.Clamp(local.x, parentRect.rect.xMin + halfWidth + 28f,
                parentRect.rect.xMax - halfWidth - 28f);
            local.y = Mathf.Clamp(local.y, parentRect.rect.yMin + halfHeight + 126f,
                parentRect.rect.yMax - halfHeight - 118f);
            rect.anchoredPosition = local;
        }
    }
}
