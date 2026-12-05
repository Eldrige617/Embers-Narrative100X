// ============================================================
// 《余烬》EMBERS · Unity 2D 叙事原型
// 文件：NpcNameLabel.cs
// 职责：在场景角色头顶生成世界空间中文名字标签。
// 说明：使用 FontProvider 的运行时 TMP 中文字体，不需要为每个角色做 Canvas。
// ============================================================
using Embers.UI;
using TMPro;
using UnityEngine;

namespace Embers.World
{
    /// <summary>给 NPC/玩家头顶挂一个世界空间 TMP 名字。</summary>
    public class NpcNameLabel : MonoBehaviour
    {
        public string displayName = "";
        public float height = 3.62f;
        public float fontSize = 12f;
        // 世界空间 TMP 的字号按局部单位算；缩到 0.18 后约 2.1 世界单位高，接近人物身高。
        public float labelScale = 0.18f;
        public Color color = new Color(0.96f, 0.9f, 0.76f, 1f);

        private void Start()
        {
            if (string.IsNullOrEmpty(displayName)) return;

            var go = new GameObject("NameLabel", typeof(TextMeshPro));
            go.transform.SetParent(transform, false);
            go.transform.localPosition = new Vector3(0f, height, 0f);
            go.transform.localScale = Vector3.one * labelScale;

            var text = go.GetComponent<TextMeshPro>();
            text.text = displayName;
            text.font = FontProvider.Sans;
            if (text.font != null) text.fontSharedMaterial = text.font.material;
            text.fontSize = fontSize;
            text.alignment = TextAlignmentOptions.Center;
            text.color = color;
            text.sortingOrder = 8;
            text.enableWordWrapping = false;
            text.rectTransform.sizeDelta = new Vector2(40f, 12f);
        }
    }
}
