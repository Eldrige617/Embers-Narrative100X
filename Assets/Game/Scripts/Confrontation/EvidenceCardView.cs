using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Embers.Confrontation
{
    /// <summary>
    /// One physical, editable evidence card. Fan position, rotation, text and colours are serialized.
    /// Hovering only changes presentation; the existing click event still plays the evidence.
    /// </summary>
    public sealed class EvidenceCardView : MonoBehaviour, UnityEngine.EventSystems.IPointerEnterHandler, UnityEngine.EventSystems.IPointerExitHandler
    {
        [Header("Evidence")]
        public string evidenceId;
        public string category;
        public string source;
        [TextArea(2, 5)] public string description;

        [Header("Editable view references")]
        public Button button;
        public Image background;
        public Image icon;
        public TMP_Text nameText;
        public TMP_Text categoryText;
        public TMP_Text statusText;
        public GameObject usedOverlay;

        [Header("Appearance")]
        public Color availableColor = new Color(0.72f, 0.65f, 0.50f, 0.98f);
        public bool darkCard;

        [Header("Serialized fan layout")]
        public bool fanConfigured;
        public Vector2 fanPosition;
        public float fanAngle;
        public int fanSiblingIndex;
        public float hoverLift = 72f;
        public float hoverScale = 1.055f;

        private static readonly Color Disabled = new Color(0.075f, 0.080f, 0.078f, 0.96f);
        private ConfrontationUI owner;
        private RectTransform rect;
        private bool hovered;

        private void Awake()
        {
            rect = GetComponent<RectTransform>();
            if (!fanConfigured)
            {
                fanPosition = rect.anchoredPosition;
                fanAngle = rect.localEulerAngles.z;
                fanSiblingIndex = transform.GetSiblingIndex();
                fanConfigured = true;
            }
        }

        private void Update()
        {
            if (rect == null) return;
            float t = Mathf.Clamp01(Time.unscaledDeltaTime * 12f);
            Vector2 targetPosition = fanPosition + (hovered ? Vector2.up * hoverLift : Vector2.zero);
            Quaternion targetRotation = Quaternion.Euler(0, 0, hovered ? 0 : fanAngle);
            Vector3 targetScale = Vector3.one * (hovered ? hoverScale : 1f);
            rect.anchoredPosition = Vector2.Lerp(rect.anchoredPosition, targetPosition, t);
            rect.localRotation = Quaternion.Lerp(rect.localRotation, targetRotation, t);
            rect.localScale = Vector3.Lerp(rect.localScale, targetScale, t);
        }

        public void Bind(ConfrontationUI ui)
        {
            owner = ui;
        }

        public void OnPointerEnter(UnityEngine.EventSystems.PointerEventData eventData)
        {
            hovered = true;
            transform.SetAsLastSibling();
            if (owner != null)
            {
                owner.ShowEvidenceDetails(this);
                owner.NotifyCardHover();
            }
        }

        public void OnPointerExit(UnityEngine.EventSystems.PointerEventData eventData)
        {
            hovered = false;
            transform.SetSiblingIndex(fanSiblingIndex);
        }

        public void Refresh(bool owned, bool used, bool handedIn, bool encounterResolved)
        {
            bool unavailable = !owned || used || handedIn;
            if (background != null) background.color = unavailable ? Disabled : availableColor;
            if (icon != null) icon.color = unavailable ? new Color(1f, 1f, 1f, 0.24f) : Color.white;
            Color label = darkCard ? new Color(0.94f, 0.90f, 0.80f) : new Color(0.10f, 0.085f, 0.065f);
            if (nameText != null) nameText.color = unavailable ? new Color(0.50f, 0.50f, 0.47f) : label;
            if (categoryText != null) categoryText.color = unavailable ? new Color(0.45f, 0.45f, 0.42f) :
                darkCard ? new Color(0.78f, 0.65f, 0.43f) : new Color(0.30f, 0.22f, 0.13f);
            if (statusText != null)
            {
                statusText.text = handedIn ? "已上交" : used ? "本场已用" : owned ? "可出示" : "尚未持有";
                statusText.color = used || handedIn ? new Color(0.88f, 0.48f, 0.30f) : owned
                    ? darkCard ? new Color(0.48f, 0.84f, 0.70f) : new Color(0.12f, 0.38f, 0.27f)
                    : new Color(0.55f, 0.55f, 0.52f);
            }
            if (usedOverlay != null) usedOverlay.SetActive(used || handedIn);
            if (!owned || encounterResolved) hovered = false;
            if (button != null) button.interactable = owned && !used && !handedIn && !encounterResolved;
        }
    }
}

