// ============================================================
// 《余烬》EMBERS · Unity 2D 叙事原型
// 文件：ScaffoldRender.cs
// 职责：编辑器截图工具：在 Edit Mode 渲染 UIRoot 的 6 屏 PNG。
// 说明：仅用于视觉 QA，不是运行时依赖。
// ============================================================
using System.IO;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using TMPro;
using Embers.UI;
using UnityEngine.UI;

namespace Embers.EditorTools
{
    /// <summary>
    /// 仅用于自动化视觉检查：在 Edit Mode 把 UIRoot 预制体渲染成 PNG。
    /// 不是运行时依赖。
    /// </summary>
    public static class ScaffoldRender
    {
        private const int W = 1920;
        private const int H = 1080;

        public static void RenderAll()
        {
            Directory.CreateDirectory("Captures");
            Render("TitlePanel", "Captures/title.png", null);
            Render("HUDPanel", "Captures/hud.png", (root) =>
            {
                SetText(root, "ChapterText", "第一章 · 潜伏东兴");
                SetText(root, "LocationText", "雨夜停车场 · 23:47");
                SetText(root, "EvidenceText", "证据  01    TAB 查看");
                SetText(root, "ObjectiveText", "目标：找到鬼哥的储物箱。");
            });
            Render("DialoguePanel", "Captures/dialogue.png", (root) =>
            {
                SetText(root, "NameText", "梁警官");
                SetText(root, "BodyText", "仇恨，不能当作证据。\n单凭一封密信，还不足以送他上法庭。");
                SetText(root, "ContinueHint", "SPACE / 点击  继续");
            });
            Render("EvidencePanel", "Captures/evidence.png", (root) =>
            {
                SetTextPath(root, "EvidencePanel/Row0/Name", "周伯手写密信");
                SetTextPath(root, "EvidencePanel/Row0/Source", "鬼哥储物箱 · 证明勾结外部势力");
                SetTextPath(root, "EvidencePanel/Row0/Stamp", "已 提 交");
                SetTextPath(root, "EvidencePanel/Row1/Name", "财务账本残页");
                SetTextPath(root, "EvidencePanel/Row1/Source", "红姐交付 · 挪用山联资产");
                SetTextPath(root, "EvidencePanel/Row1/Stamp", "持 有");
                SetTextPath(root, "EvidencePanel/Row2/Name", "目击证人录音磁带");
                SetTextPath(root, "EvidencePanel/Row2/Source", "和胜联据点 · 周伯酒后自白");
                SetTextPath(root, "EvidencePanel/Row2/Stamp", "持 有");
                SetTextPath(root, "EvidencePanel/Row3/Name", "父亲旧左轮");
                SetTextPath(root, "EvidencePanel/Row3/Source", "随身携带 · 本案凶器");
                SetTextPath(root, "EvidencePanel/Row3/Stamp", "持 有");
                SetTextPath(root, "EvidencePanel/OptionalLine", "可选证据：鬼哥收条  /  帮派花名册  /  匿名告密信");
            });
            Render("PausePanel", "Captures/pause.png", null);
            Render("EndingPanel", "Captures/ending.png", (root) =>
            {
                SetText(root, "EndingKicker", "ENDING B2  ·  THE FIRE");
                SetText(root, "EndingTitle", "生 火");
                SetText(root, "EndingBody", "雨停了。\n沈烬把证据交给梁警官，也把后背交给了阿七和红姐。\n法庭的灯亮起时，他终于不再站在雨里。");
                SetText(root, "EndingState", "信任达成 · 证据提交 · 弧光完整");
            });
            Debug.Log("[Embers] RenderAll done");
            EditorApplication.Exit(0);
        }

        private static void Render(string activePanel, string path, System.Action<Transform> decorate)
        {
            var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            var camGo = new GameObject("CaptureCamera", typeof(Camera));
            var cam = camGo.GetComponent<Camera>();
            cam.orthographic = true;
            cam.orthographicSize = 5.4f;
            cam.clearFlags = CameraClearFlags.SolidColor;
            cam.backgroundColor = Color.black;
            camGo.transform.position = new Vector3(0f, 0f, -10f);

            // 背景板，让半透明 UI 有东西可压
            var bg = new GameObject("BG", typeof(SpriteRenderer));
            bg.GetComponent<SpriteRenderer>().sprite = AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Game/Art/Backgrounds/bg_parking.png");
            bg.GetComponent<SpriteRenderer>().sortingOrder = -10;

            var uiPrefab = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Game/Prefabs/UIRoot.prefab");
            var ui = (GameObject)PrefabUtility.InstantiatePrefab(uiPrefab);
            var canvas = ui.GetComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceCamera;
            canvas.worldCamera = cam;
            canvas.planeDistance = 2f;

            foreach (var panelName in new[] { "TitlePanel", "HUDPanel", "DialoguePanel", "EvidencePanel", "PausePanel", "EndingPanel" })
            {
                var t = ui.transform.Find(panelName);
                if (t != null) t.gameObject.SetActive(panelName == activePanel);
            }
            if (decorate != null) decorate(ui.transform);

            FontProvider.Ensure();
            FontProvider.Apply(ui);
            foreach (var tmp in ui.GetComponentsInChildren<TMP_Text>(true)) tmp.ForceMeshUpdate();
            Canvas.ForceUpdateCanvases();
            var rt = new RenderTexture(W, H, 24, RenderTextureFormat.ARGB32);
            cam.targetTexture = rt;
            cam.Render();

            RenderTexture.active = rt;
            var tex = new Texture2D(W, H, TextureFormat.RGB24, false);
            tex.ReadPixels(new Rect(0, 0, W, H), 0, 0);
            tex.Apply();
            File.WriteAllBytes(path, tex.EncodeToPNG());
            RenderTexture.active = null;
            cam.targetTexture = null;
            Object.DestroyImmediate(rt);
            Object.DestroyImmediate(tex);
            Object.DestroyImmediate(ui);
            Object.DestroyImmediate(camGo);
            Object.DestroyImmediate(bg);
            Debug.Log("[Embers] Rendered " + path);
        }

        private static void SetText(Transform root, string name, string value)
        {
            var t = FindDeep(root, name);
            if (t != null)
            {
                var text = t.GetComponent<TMP_Text>();
                if (text != null) text.text = value;
            }
        }

        private static void SetTextPath(Transform root, string path, string value)
        {
            var t = root.Find(path);
            if (t != null)
            {
                var text = t.GetComponent<TMP_Text>();
                if (text != null) text.text = value;
            }
        }

        private static Transform FindDeep(Transform root, string name)
        {
            if (root.name == name) return root;
            foreach (Transform child in root)
            {
                var found = FindDeep(child, name);
                if (found != null) return found;
            }
            return null;
        }
    }
}





