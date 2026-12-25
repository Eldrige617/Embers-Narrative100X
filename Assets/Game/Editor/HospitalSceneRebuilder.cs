using System.IO;
using Embers.World;
using TMPro;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.UI;

namespace Embers.EditorTools
{
    /// <summary>
    /// 医院场景美术与行走区域重构。
    /// 所有背景、灯光、角色、接地阴影和碰撞体都保存为场景内可编辑节点。
    /// </summary>
    public static class HospitalSceneRebuilder
    {
        private const string ScenePath = "Assets/Game/Scenes/Chapter02_Hospital.unity";
        private const string LightingFolder = "Assets/Game/Art/Lighting";
        private const float FloorY = -4.10f;
        private const float ActorScale = 0.32f;
        private const float ActorCenterY = 1.92f;

        [MenuItem("Embers/Scenes/Rebuild Hospital Art Pass")]
        public static void Build()
        {
            var scene = EditorSceneManager.OpenScene(ScenePath, OpenSceneMode.Single);
            EnsureFolder(LightingFolder);
            var glow = CreateGlowSprite();
            var shadow = CreateShadowSprite();
            var vignette = CreateVignetteSprite();

            var environment = Root("Environment_Hospital");
            var background = GameObject.Find("Background");
            if (background == null) background = GameObject.Find("Background_Original_Hospital");
            if (background == null) throw new System.Exception("Hospital Background is missing.");
            background.transform.SetParent(environment.transform, true);
            background.name = "Background_Original_Hospital";
            background.transform.position = Vector3.zero;
            background.transform.localScale = Vector3.one * 1.03f;
            var backgroundRenderer = background.GetComponent<SpriteRenderer>();
            backgroundRenderer.sortingOrder = -100;
            backgroundRenderer.color = new Color(0.91f, 0.89f, 0.85f, 1f);

            var oldLighting = GameObject.Find("Lighting_Hospital");
            if (oldLighting != null) Object.DestroyImmediate(oldLighting);
            var lighting = Root("Lighting_Hospital");
            lighting.transform.SetParent(environment.transform, false);
            SpriteNode("Window_Cool_Fill", glow, lighting.transform,
                new Vector3(0.0f, 0.8f, 0f), new Vector3(5.8f, 6.5f, 1f),
                new Color(0.28f, 0.52f, 0.72f, 0.11f), -95);
            SpriteNode("Lamp_Warm_Pool", glow, lighting.transform,
                new Vector3(-2.15f, -0.70f, 0f), new Vector3(3.3f, 3.3f, 1f),
                new Color(1f, 0.58f, 0.24f, 0.19f), -94);
            SpriteNode("Door_Cold_Rim", glow, lighting.transform,
                new Vector3(6.15f, 0.2f, 0f), new Vector3(3.0f, 5.6f, 1f),
                new Color(0.22f, 0.43f, 0.62f, 0.08f), -93);
            SpriteNode("Editable_Vignette", vignette, lighting.transform,
                Vector3.zero, new Vector3(4.15f, 4.35f, 1f),
                new Color(0.015f, 0.02f, 0.025f, 0.72f), -90);

            var geometry = Root("Walkable_Geometry_Hospital");
            var ground = GameObject.Find("Ground_Hospital");
            if (ground == null) throw new System.Exception("Hospital ground is missing.");
            ground.transform.SetParent(geometry.transform, true);
            ground.transform.position = new Vector3(4.35f, FloorY - 0.48f, 0f);
            ground.transform.localScale = Vector3.one;
            ground.layer = 11;
            var groundCollider = ground.GetComponent<BoxCollider2D>();
            groundCollider.size = new Vector2(10.4f, 0.96f);
            groundCollider.offset = Vector2.zero;
            var groundRenderer = ground.GetComponent<SpriteRenderer>();
            if (groundRenderer != null) groundRenderer.enabled = false;

            SetupBoundary("Boundary_Left", new Vector3(-0.25f, 0f, 0f), geometry.transform);
            SetupBoundary("Boundary_Right", new Vector3(9.25f, 0f, 0f), geometry.transform);

            SetupActor("Player", new Vector3(0.85f, FloorY, 0f), true, shadow);
            SetupActor("NPC_阿七", new Vector3(2.55f, FloorY, 0f), false, shadow);
            SetupActor("NPC_红姐", new Vector3(4.65f, FloorY, 0f), false, shadow);
            SetupActor("NPC_梁警官", new Vector3(6.95f, FloorY, 0f), false, shadow);

            var player = GameObject.Find("Player");
            var motor = player.GetComponent<PlayerMotor2D>();
            motor.moveSpeed = 3.1f;
            motor.jumpSpeed = 0f;
            motor.groundMask = 1 << 11;
            motor.groundCheckSize = new Vector2(0.65f, 0.12f);
            motor.groundCheckOffset = 0.06f;

            var camera = Camera.main;
            if (camera == null) throw new System.Exception("Hospital main camera is missing.");
            camera.transform.position = new Vector3(0f, 0f, -10f);
            camera.orthographic = true;
            camera.orthographicSize = 5.44f;
            camera.backgroundColor = new Color(0.008f, 0.012f, 0.016f, 1f);
            var follow = camera.GetComponent<CameraFollow2D>();
            if (follow != null)
            {
                follow.target = null;
                follow.enabled = false;
            }

            var room = GameObject.Find("Room_Liang");
            if (room != null)
            {
                room.transform.position = new Vector3(5.6f, -1.5f, 0f);
                var zoneCollider = room.GetComponent<BoxCollider2D>();
                zoneCollider.isTrigger = true;
                zoneCollider.offset = Vector2.zero;
                zoneCollider.size = new Vector2(5.3f, 5.2f);
                var zone = room.GetComponent<RoomZone>();
                zone.location = "永昌泰医院 · 病房门口 · 02:14";
                zone.objective = "与梁警官谈谈，决定证据的去向。";
            }

            var story = UnityEngine.Object.FindObjectOfType<Embers.Story.StoryPlayer>();
            if (story != null)
            {
                story.chapterId = "Chapter02_Hospital";
                story.chapter = UnityEngine.Resources.Load<Embers.Data.StoryChapter>("Story/Chapter02_Hospital");
                PrefabUtility.RecordPrefabInstancePropertyModifications(story);
            }

            BuildSceneUI();
            EditorSceneManager.MarkSceneDirty(scene);
            EditorSceneManager.SaveScene(scene);
            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();
            Debug.Log("[Embers] Hospital art pass saved: aligned camera, floor, actors, editable lighting and UI.");
        }

        private static void SetupActor(string name, Vector3 position, bool isPlayer, Sprite shadow)
        {
            var actor = GameObject.Find(name);
            if (actor == null) throw new System.Exception("Missing actor: " + name);
            actor.transform.position = position;
            var visual = actor.transform.Find("Sprite");
            if (visual == null) throw new System.Exception("Missing actor visual: " + name);
            visual.localPosition = new Vector3(0f, ActorCenterY, 0f);
            visual.localScale = Vector3.one * ActorScale;
            var renderer = visual.GetComponent<SpriteRenderer>();
            renderer.sortingOrder = isPlayer ? 12 : 10;
            renderer.color = new Color(0.76f, 0.75f, 0.70f, 1f);

            var label = actor.GetComponent<NpcNameLabel>();
            if (label != null)
            {
                label.height = 4.18f;
                label.fontSize = 5f;
                label.color = new Color(0.80f, 0.77f, 0.68f, 0.92f);
            }

            var oldShadow = actor.transform.Find("ContactShadow");
            if (oldShadow != null) Object.DestroyImmediate(oldShadow.gameObject);
            var contact = SpriteNode("ContactShadow", shadow, actor.transform,
                new Vector3(0f, 0.035f, 0f), new Vector3(0.76f, 0.30f, 1f),
                new Color(0f, 0f, 0f, 0.58f), 3);
            contact.transform.localPosition = new Vector3(0f, 0.035f, 0f);
        }

        private static void SetupBoundary(string name, Vector3 position, Transform parent)
        {
            var boundary = GameObject.Find(name);
            if (boundary == null)
            {
                boundary = new GameObject(name, typeof(BoxCollider2D));
                boundary.transform.SetParent(parent, false);
            }
            boundary.transform.position = position;
            boundary.transform.localScale = Vector3.one;
            boundary.layer = 11;
            var collider = boundary.GetComponent<BoxCollider2D>();
            collider.size = new Vector2(1f, 12f);
            collider.offset = Vector2.zero;
        }

        private static void BuildSceneUI()
        {
            var ui = GameObject.Find("UIRoot");
            if (ui == null) return;
            var hud = ui.transform.Find("HUDPanel");
            if (hud == null) return;

            var objective = hud.Find("ObjectiveBox") as RectTransform;
            if (objective != null)
            {
                SetRect(objective, new Vector2(0f, 0f), new Vector2(0f, 0f),
                    new Vector2(72f, 66f), new Vector2(470f, 82f));
                var image = objective.GetComponent<Image>();
                if (image != null) image.color = new Color(0.018f, 0.022f, 0.024f, 0.62f);
                PrefabUtility.RecordPrefabInstancePropertyModifications(objective);
                if (image != null) PrefabUtility.RecordPrefabInstancePropertyModifications(image);
            }

            var chapterText = hud.Find("ChapterText");
            if (chapterText != null)
            {
                var text = chapterText.GetComponent<TMP_Text>();
                if (text != null)
                {
                    text.text = "第二章 · 裂痕";
                    PrefabUtility.RecordPrefabInstancePropertyModifications(text);
                }
            }

            var hint = hud.Find("HintText") as RectTransform;
            if (hint != null)
            {
                SetRect(hint, new Vector2(0f, 0f), new Vector2(0f, 0f),
                    new Vector2(72f, 26f), new Vector2(900f, 26f));
                var text = hint.GetComponent<TMP_Text>();
                if (text != null)
                {
                    text.text = "A / D  移动      E  互动      TAB  证据      ESC  暂停";
                    PrefabUtility.RecordPrefabInstancePropertyModifications(text);
                }
                PrefabUtility.RecordPrefabInstancePropertyModifications(hint);
            }

            var time = hud.Find("TimeText");
            if (time != null)
            {
                time.gameObject.SetActive(false);
                PrefabUtility.RecordPrefabInstancePropertyModifications(time.gameObject);
            }
            var topLine = hud.Find("TopLine");
            if (topLine != null)
            {
                topLine.gameObject.SetActive(false);
                PrefabUtility.RecordPrefabInstancePropertyModifications(topLine.gameObject);
            }
            var topLineSoft = hud.Find("TopLineSoft");
            if (topLineSoft != null)
            {
                topLineSoft.gameObject.SetActive(false);
                PrefabUtility.RecordPrefabInstancePropertyModifications(topLineSoft.gameObject);
            }

            var locationTime = hud.Find("LocationCard/LocationTime");
            if (locationTime != null)
            {
                var text = locationTime.GetComponent<TMP_Text>();
                if (text != null)
                {
                    text.text = "临州  ·  雨夜  ·  02:14";
                    PrefabUtility.RecordPrefabInstancePropertyModifications(text);
                }
            }
        }

        private static GameObject Root(string name)
        {
            var root = GameObject.Find(name);
            if (root == null) root = new GameObject(name);
            root.transform.position = Vector3.zero;
            root.transform.localScale = Vector3.one;
            return root;
        }

        private static GameObject SpriteNode(string name, Sprite sprite, Transform parent,
            Vector3 localPosition, Vector3 localScale, Color color, int order)
        {
            var go = new GameObject(name, typeof(SpriteRenderer));
            go.transform.SetParent(parent, false);
            go.transform.localPosition = localPosition;
            go.transform.localScale = localScale;
            var renderer = go.GetComponent<SpriteRenderer>();
            renderer.sprite = sprite;
            renderer.color = color;
            renderer.sortingOrder = order;
            return go;
        }

        private static Sprite CreateGlowSprite()
        {
            const string path = LightingFolder + "/soft_radial_glow.png";
            CreateTexture(path, 256, 256, (u, v) =>
            {
                float d = Mathf.Sqrt(u * u + v * v);
                float a = Mathf.Pow(Mathf.Clamp01(1f - d), 2.4f);
                return new Color(1f, 1f, 1f, a);
            });
            return LoadSprite(path);
        }

        private static Sprite CreateShadowSprite()
        {
            const string path = LightingFolder + "/character_contact_shadow.png";
            CreateTexture(path, 256, 128, (u, v) =>
            {
                float d = Mathf.Sqrt(u * u + v * v);
                float a = Mathf.Pow(Mathf.Clamp01(1f - d), 1.8f);
                return new Color(1f, 1f, 1f, a);
            });
            return LoadSprite(path);
        }

        private static Sprite CreateVignetteSprite()
        {
            const string path = LightingFolder + "/hospital_vignette.png";
            CreateTexture(path, 512, 256, (u, v) =>
            {
                float d = Mathf.Sqrt(u * u + v * v);
                float a = Mathf.SmoothStep(0.12f, 0.95f, d);
                return new Color(1f, 1f, 1f, a * 0.72f);
            });
            return LoadSprite(path);
        }

        private static void CreateTexture(string path, int width, int height, System.Func<float, float, Color> shade)
        {
            var texture = new Texture2D(width, height, TextureFormat.RGBA32, false);
            var pixels = new Color[width * height];
            for (int y = 0; y < height; y++)
            for (int x = 0; x < width; x++)
            {
                float u = ((x + 0.5f) / width) * 2f - 1f;
                float v = ((y + 0.5f) / height) * 2f - 1f;
                pixels[y * width + x] = shade(u, v);
            }
            texture.SetPixels(pixels);
            texture.Apply();
            File.WriteAllBytes(path, texture.EncodeToPNG());
            Object.DestroyImmediate(texture);
            AssetDatabase.ImportAsset(path, ImportAssetOptions.ForceSynchronousImport);
            var importer = AssetImporter.GetAtPath(path) as TextureImporter;
            importer.textureType = TextureImporterType.Sprite;
            importer.spriteImportMode = SpriteImportMode.Single;
            importer.alphaIsTransparency = true;
            importer.mipmapEnabled = false;
            importer.wrapMode = TextureWrapMode.Clamp;
            importer.filterMode = FilterMode.Bilinear;
            importer.SaveAndReimport();
        }

        private static Sprite LoadSprite(string path)
        {
            var sprite = AssetDatabase.LoadAssetAtPath<Sprite>(path);
            if (sprite == null) throw new System.Exception("Could not load generated lighting sprite: " + path);
            return sprite;
        }

        private static void EnsureFolder(string path)
        {
            if (AssetDatabase.IsValidFolder(path)) return;
            string parent = Path.GetDirectoryName(path).Replace('\\', '/');
            string name = Path.GetFileName(path);
            AssetDatabase.CreateFolder(parent, name);
        }

        private static void SetRect(RectTransform rect, Vector2 anchor, Vector2 pivot,
            Vector2 position, Vector2 size)
        {
            rect.anchorMin = anchor;
            rect.anchorMax = anchor;
            rect.pivot = pivot;
            rect.anchoredPosition = position;
            rect.sizeDelta = size;
        }
    }
}
