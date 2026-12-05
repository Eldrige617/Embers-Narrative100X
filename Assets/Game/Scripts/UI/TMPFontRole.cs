// ============================================================
// 《余烬》EMBERS · Unity 2D 叙事原型
// 文件：TMPFontRole.cs
// 职责：标记一个 TMP 文本使用宋体/标题字体，而不是默认的等线正文。
// 说明：必须与 MonoBehaviour 类同名独立成文件，否则打包后 m_Script 为 0，会丢失脚本。
// ============================================================
using UnityEngine;

namespace Embers.UI
{
    /// <summary>标记一个 TMP 文本使用宋体/标题字体。</summary>
    public class TMPFontRole : MonoBehaviour
    {
        public bool serif;
        public bool title;
    }
}
