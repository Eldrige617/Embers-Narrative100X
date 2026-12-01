using TMPro;
using UnityEngine;
using UnityEngine.TextCore.LowLevel;

namespace Embers.UI
{
    /// <summary>标记一个 TMP 文本使用宋体/标题字体，而不是默认的等线正文。</summary>
    public class TMPFontRole : MonoBehaviour
    {
        public bool serif;
        public bool title;
    }

    /// <summary>
    /// 运行时生成 TMP 动态字体资产，避免把 40MB 中文字体贴图序列化进 Prefab。
    /// 第一次进入游戏时创建一次，之后复用；换字体只需替换 Resources/Fonts 下的 TTF。
    /// </summary>
    public static class FontProvider
    {
        private static TMP_FontAsset sans;
        private static TMP_FontAsset serif;
        private static TMP_FontAsset title;

        public static TMP_FontAsset Sans { get { Ensure(); return sans; } }
        public static TMP_FontAsset Serif { get { Ensure(); return serif; } }
        public static TMP_FontAsset Title { get { Ensure(); return title; } }

        public static void Ensure()
        {
            if (sans != null) return;

            sans = Create("Fonts/Deng");
            serif = Create("Fonts/STSONG");
            title = Create("Fonts/STZHONGS");
        }

        private static TMP_FontAsset Create(string resourcePath)
        {
            var font = Resources.Load<Font>(resourcePath);
            if (font == null)
            {
                Debug.LogWarning("[Embers] 缺少字体资源: Resources/" + resourcePath);
                return null;
            }
            return TMP_FontAsset.CreateFontAsset(font, 90, 9, GlyphRenderMode.SDFAA, 2048, 2048, AtlasPopulationMode.Dynamic, true);
        }

        public static void Apply(GameObject root)
        {
            Ensure();
            foreach (var text in root.GetComponentsInChildren<TMP_Text>(true))
            {
                var role = text.GetComponent<TMPFontRole>();
                if (role != null && role.serif)
                {
                    text.font = role.title ? title : serif;
                }
                else
                {
                    text.font = sans;
                }
                text.ForceMeshUpdate();
            }
        }
    }
}

