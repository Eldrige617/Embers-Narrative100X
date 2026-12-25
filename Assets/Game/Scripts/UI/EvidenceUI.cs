// ============================================================
// 《余烬》EMBERS · Unity 2D 叙事原型
// 文件：EvidenceUI.cs
// 职责：证据公文包：4 行必要证据 + 可选证据提示 + B2 条件提示。
// 说明：由 UIRoot 持有；Tab 打开，数据来自 GameManager.State 与 EvidenceCatalog。
// ============================================================
using System.Collections.Generic;
using System.Text;
using Embers.Core;
using Embers.Data;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Embers.UI
{
    public class EvidenceUI : MonoBehaviour
    {
        // 四行必要证据的 Name / Source / Stamp 文本引用。
        private readonly TMP_Text[] names = new TMP_Text[4];
        private readonly TMP_Text[] sources = new TMP_Text[4];
        private readonly TMP_Text[] stamps = new TMP_Text[4];
        private TMP_Text optionalLine;
        private TMP_Text noteText;
        private Button closeButton;

        // Awake：绑定四行文本、可选证据行、B2 提示和关闭按钮。
        private void Awake()
        {
            for (int i = 0; i < 4; i++)
            {
                names[i] = FindText("Row" + i + "/Name");
                sources[i] = FindText("Row" + i + "/Source");
                stamps[i] = FindText("Row" + i + "/Stamp");
            }
            optionalLine = FindText("OptionalLine");
            noteText = FindText("SidePanel/Note");
            var t = transform.Find("CloseButton");
            if (t != null) closeButton = t.GetComponent<Button>();
            if (closeButton != null) closeButton.onClick.AddListener(Close);
        }

        private TMP_Text FindText(string path)
        {
            var t = transform.Find(path);
            return t != null ? t.GetComponent<TMP_Text>() : null;
        }

        // 每次打开都刷新，保证提交/获得证据后立刻看到新状态。
        private void OnEnable()
        {
            Refresh();
        }

        // 重新生成证据列表：必要证据按 order 排序，可选证据显示是否获得。
        public void Refresh()
        {
            if (GameManager.Instance == null) return;
            var gm = GameManager.Instance;
            var catalog = gm.Catalog;
            if (catalog == null) return;

            var required = new List<EvidenceDefinition>();
            var optional = new List<string>();
            foreach (var def in catalog.evidence)
            {
                if (def == null) continue;
                if (def.required) required.Add(def);
                else optional.Add(def.displayName + (gm.State.HasEvidence(def.id) ? "（已获得）" : "（未获得）"));
            }
            required.Sort((a, b) => a.order.CompareTo(b.order));

            for (int i = 0; i < 4; i++)
            {
                if (names[i] == null) continue;
                if (i >= required.Count)
                {
                    names[i].text = "—";
                    sources[i].text = "";
                    stamps[i].text = "";
                    continue;
                }

                var def = required[i];
                bool owned = gm.State.HasEvidence(def.id);
                bool submitted = gm.State.HasSubmitted(def.id);
                bool revolverHanded = def.id == "revolver" && gm.State.revolverHandedIn;

                names[i].text = def.displayName;
                names[i].color = owned ? new Color32(232, 223, 201, 255) : new Color32(130, 120, 105, 255);
                sources[i].text = def.source + "   ·   " + def.description;
                sources[i].color = new Color32(150, 140, 124, 255);

                string status = !owned ? "未 获 得" : submitted ? "已 提 交" : revolverHanded ? "已 上 交" : "持 有";
                stamps[i].text = status;
                stamps[i].color = submitted ? new Color32(190, 48, 37, 255)
                    : revolverHanded ? new Color32(217, 160, 91, 255)
                    : owned ? new Color32(200, 185, 160, 255)
                    : new Color32(120, 110, 96, 255);
            }

            if (optionalLine != null)
            {
                var sb = new StringBuilder("额外证据：");
                sb.Append(optional.Count > 0 ? string.Join("  /  ", optional) : "无");
                optionalLine.text = sb.ToString();
            }

            if (noteText != null)
            {
                noteText.text = gm.CanUnlockB2()
                    ? "证据链完整。\n鸿门宴上，你可以选择配合警方。"
                    : "还差点东西。\n要么是信任，要么是证据，要么是那把左轮。";
            }
        }

        // 关闭公文包（UIRoot.HideEvidence 会恢复 TimeScale）。
        public void Close()
        {
            if (UIRoot.Instance != null) UIRoot.Instance.HideEvidence();
        }
    }
}
