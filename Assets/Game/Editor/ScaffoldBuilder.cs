// ============================================================
// 《余烬》EMBERS · Unity 2D 叙事原型
// 文件：ScaffoldBuilder.cs
// 职责：编辑器一键生成/验证工具：证据、剧情、Prefab、5 个场景、Build Settings。
// 说明：菜单 Embers/1、2；修改生成规则后重新 Build Scaffold。
// ============================================================
using System;
using System.Collections.Generic;
using System.IO;
using Embers.Core;
using Embers.Data;
using Embers.Story;
using Embers.UI;
using Embers.World;
using TMPro;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using Object = UnityEngine.Object;

namespace Embers.EditorTools
{
    /// <summary>
    /// 一键生成《余烬》的可玩脚手架：数据资产、Prefab、5 个场景、Build Settings。
    /// 菜单：Embers / 1. Build Scaffold。
    /// </summary>
    public static class ScaffoldBuilder
    {
        private const string Root = "Assets/Game";
        private const string Art = Root + "/Art";
        private const string Data = Root + "/Data";
        private const string Prefabs = Root + "/Prefabs";
        private const string Scenes = Root + "/Scenes";

        private static Font font;
        private static TMP_FontAsset defaultTmpFont;

        [MenuItem("Embers/1. Build Scaffold", priority = 1)]
        // 主入口：清空/重建证据、剧情、Prefab、5 个场景与 Build Settings。
        public static void BuildAll()
        {
            try
            {
                EnsureFolders();
                ConfigureProject();

                defaultTmpFont = AssetDatabase.LoadAssetAtPath<TMP_FontAsset>("Assets/TextMesh Pro/Resources/Fonts & Materials/LiberationSans SDF.asset");
                if (defaultTmpFont == null) throw new Exception("缺少 TMP 默认字体，请先导入 TMP Essential Resources");

                var sprites = ImportArt();
                var catalog = BuildEvidence();
                var chapters = BuildChapters(sprites);
                var gameManagerPrefab = BuildGameManagerPrefab(catalog);
                var uiPrefab = BuildUIRootPrefab(sprites);
                var playerPrefab = BuildPlayerPrefab(sprites);

                BuildScenes(uiPrefab, gameManagerPrefab, playerPrefab, sprites);
                ConfigureBuildSettings();

                AssetDatabase.SaveAssets();
                AssetDatabase.Refresh();
                Debug.Log("[Embers] Scaffold build complete. Scenes: Boot, Prologue, Chapter01_Parking, Chapter01_Casino, Chapter02_Shop, Chapter02_Storehouse, Chapter02_Hospital, Chapter02_Stronghold, Chapter03_Warehouse, Ending");
            }
            catch (Exception e)
            {
                Debug.LogException(e);
                if (Application.isBatchMode) EditorApplication.Exit(1);
            }
        }

        [MenuItem("Embers/1b. Build Prologue Only", priority = 2)]
        // 只生成序章场景与序章/第一章剧情资产，不触碰现有三章场景。
        public static void BuildPrologueOnly()
        {
            try
            {
                EnsureFolders();
                var s = ImportArt();

                var prologue = BuildPrologue(s);
                var chapter01 = BuildChapter01(s);
                EditorUtility.SetDirty(prologue);
                EditorUtility.SetDirty(chapter01);
                AssetDatabase.SaveAssets();

                var uiPrefab = AssetDatabase.LoadAssetAtPath<GameObject>(Prefabs + "/UIRoot.prefab");
                var gmPrefab = AssetDatabase.LoadAssetAtPath<GameObject>(Prefabs + "/GameManager.prefab");
                if (uiPrefab == null || gmPrefab == null)
                    throw new Exception("缺少 UIRoot/GameManager Prefab，请先跑一次完整 Build Scaffold 或手动补齐。");

                BuildScene("Prologue", s["study"], "Prologue", false, false, false, uiPrefab, gmPrefab, null, s);
                ConfigureBuildSettings();

                AssetDatabase.SaveAssets();
                AssetDatabase.Refresh();
                Debug.Log("[Embers] Prologue build complete: Boot, Prologue, Chapter01...");
                if (Application.isBatchMode) EditorApplication.Exit(0);
            }
            catch (Exception e)
            {
                Debug.LogException(e);
                if (Application.isBatchMode) EditorApplication.Exit(1);
            }
        }

        [MenuItem("Embers/1c. Build Chapter01 + Casino", priority = 2)]
        // 只重建第一章及赌场后台，不覆盖第二/三章。
        public static void BuildChapter01AndCasino()
        {
            try
            {
                EnsureFolders();
                var s = ImportArt();
                var chapter01 = BuildChapter01(s);
                var casino = BuildCasinoStory(s);
                EditorUtility.SetDirty(chapter01);
                EditorUtility.SetDirty(casino);
                AssetDatabase.SaveAssets();

                var uiPrefab = AssetDatabase.LoadAssetAtPath<GameObject>(Prefabs + "/UIRoot.prefab");
                var gmPrefab = AssetDatabase.LoadAssetAtPath<GameObject>(Prefabs + "/GameManager.prefab");
                var playerPrefab = AssetDatabase.LoadAssetAtPath<GameObject>(Prefabs + "/Player.prefab");
                if (uiPrefab == null || gmPrefab == null || playerPrefab == null)
                    throw new Exception("缺少 UIRoot/GameManager/Player Prefab。");

                BuildScene("Chapter01_Parking", s["parking"], "Chapter01_Parking", false, false, true, uiPrefab, gmPrefab, playerPrefab, s);
                BuildScene("Chapter01_Casino", s["casino"], "Chapter01_Casino", false, false, true, uiPrefab, gmPrefab, playerPrefab, s);
                ConfigureBuildSettings();

                AssetDatabase.SaveAssets();
                AssetDatabase.Refresh();
                Debug.Log("[Embers] Chapter01 + Casino build complete.");
                if (Application.isBatchMode) EditorApplication.Exit(0);
            }
            catch (Exception e)
            {
                Debug.LogException(e);
                if (Application.isBatchMode) EditorApplication.Exit(1);
            }
        }

        [MenuItem("Embers/1d. Build Chapter03 Only", priority = 2)]
        // 只重建第三章，补鬼哥/龙套/条件同伴，不覆盖第一/二章。
        public static void BuildChapter03Only()
        {
            try
            {
                EnsureFolders();
                var s = ImportArt();
                var chapter03 = BuildChapter03(s);
                EditorUtility.SetDirty(chapter03);
                AssetDatabase.SaveAssets();

                var uiPrefab = AssetDatabase.LoadAssetAtPath<GameObject>(Prefabs + "/UIRoot.prefab");
                var gmPrefab = AssetDatabase.LoadAssetAtPath<GameObject>(Prefabs + "/GameManager.prefab");
                var playerPrefab = AssetDatabase.LoadAssetAtPath<GameObject>(Prefabs + "/Player.prefab");
                if (uiPrefab == null || gmPrefab == null || playerPrefab == null)
                    throw new Exception("缺少 UIRoot/GameManager/Player Prefab。");

                BuildScene("Chapter03_Warehouse", s["warehouse"], "Chapter03_Warehouse", false, false, true, uiPrefab, gmPrefab, playerPrefab, s);
                ConfigureBuildSettings();

                AssetDatabase.SaveAssets();
                AssetDatabase.Refresh();
                Debug.Log("[Embers] Chapter03 build complete.");
                if (Application.isBatchMode) EditorApplication.Exit(0);
            }
            catch (Exception e)
            {
                Debug.LogException(e);
                if (Application.isBatchMode) EditorApplication.Exit(1);
            }
        }

        [MenuItem("Embers/1e. Build Chapter02 Chain", priority = 2)]
        // 只补第二章场景链：街边小店 → 敌对货仓 → 医院 → 和胜联据点。
        public static void BuildChapter02ChainOnly()
        {
            try
            {
                EnsureFolders();
                var s = ImportArt();
                var shop = BuildChapter02ShopStory(s);
                var store = BuildChapter02StorehouseStory(s);
                var strong = BuildChapter02StrongholdStory(s);
                EditorUtility.SetDirty(shop);
                EditorUtility.SetDirty(store);
                EditorUtility.SetDirty(strong);
                AssetDatabase.SaveAssets();

                var uiPrefab = AssetDatabase.LoadAssetAtPath<GameObject>(Prefabs + "/UIRoot.prefab");
                var gmPrefab = AssetDatabase.LoadAssetAtPath<GameObject>(Prefabs + "/GameManager.prefab");
                var playerPrefab = AssetDatabase.LoadAssetAtPath<GameObject>(Prefabs + "/Player.prefab");
                if (uiPrefab == null || gmPrefab == null || playerPrefab == null)
                    throw new Exception("缺少 UIRoot/GameManager/Player Prefab。");

                BuildScene("Chapter02_Shop", s["shop"], "Chapter02_Shop", false, false, true, uiPrefab, gmPrefab, playerPrefab, s);
                BuildScene("Chapter02_Storehouse", s["hostile"], "Chapter02_Storehouse", false, false, true, uiPrefab, gmPrefab, playerPrefab, s);
                BuildScene("Chapter02_Stronghold", s["stronghold"], "Chapter02_Stronghold", false, false, true, uiPrefab, gmPrefab, playerPrefab, s);
                ConfigureBuildSettings();

                AssetDatabase.SaveAssets();
                AssetDatabase.Refresh();
                Debug.Log("[Embers] Chapter02 chain build complete.");
                if (Application.isBatchMode) EditorApplication.Exit(0);
            }
            catch (Exception e)
            {
                Debug.LogException(e);
                if (Application.isBatchMode) EditorApplication.Exit(1);
            }
        }

        [MenuItem("Embers/2. Validate Scaffold", priority = 2)]
        // 校验入口：检查场景、章节、证据目录、UI 关键节点、剧情图与状态逻辑。
        public static void ValidateAll()
        {
            var errors = new List<string>();

            if (AssetDatabase.LoadAssetAtPath<EvidenceCatalog>(Data + "/EvidenceCatalog.asset") == null)
                errors.Add("Missing EvidenceCatalog");

            foreach (var chapter in new[] { "Prologue", "Chapter01_Parking", "Chapter01_Casino", "Chapter02_Shop", "Chapter02_Storehouse", "Chapter02_Hospital", "Chapter02_Stronghold", "Chapter03_Warehouse" })
            {
                var asset = AssetDatabase.LoadAssetAtPath<StoryChapter>(Root + "/Resources/Story/" + chapter + ".asset");
                if (asset == null) errors.Add("Missing story: " + chapter);
                else if (asset.nodes == null || asset.nodes.Count == 0) errors.Add("Empty story: " + chapter);
                else ValidateStoryGraph(asset, errors);
            }

            foreach (var scene in new[] { "Boot", "Prologue", "Chapter01_Parking", "Chapter01_Casino", "Chapter02_Shop", "Chapter02_Storehouse", "Chapter02_Hospital", "Chapter02_Stronghold", "Chapter03_Warehouse", "Ending" })
            {
                if (AssetDatabase.LoadAssetAtPath<SceneAsset>(Scenes + "/" + scene + ".unity") == null)
                    errors.Add("Missing scene: " + scene);
            }

            var uiPrefab = AssetDatabase.LoadAssetAtPath<GameObject>(Prefabs + "/UIRoot.prefab");
            if (uiPrefab == null) errors.Add("Missing UIRoot prefab");
            else
            {
                foreach (var path in new[]
                {
                    "TitlePanel/NewGameButton", "TitlePanel/ContinueButton", "TitlePanel/QuitButton",
                    "HUDPanel/ChapterText", "HUDPanel/EvidenceText",
                    "DialoguePanel/NameText", "DialoguePanel/BodyText", "DialoguePanel/Choices/Choice0",
                    "EvidencePanel/Row0/Name", "EvidencePanel/Row3/Stamp", "EvidencePanel/CloseButton", "PausePanel/ResumeButton", "EndingPanel/EndingTitle", "Toast/ToastText"
                })
                {
                    if (uiPrefab.transform.Find(path) == null) errors.Add("UIRoot missing: " + path);
                }
                if (uiPrefab.GetComponent<UIRoot>() == null) errors.Add("UIRoot component missing");
            }

            var gmPrefab = AssetDatabase.LoadAssetAtPath<GameObject>(Prefabs + "/GameManager.prefab");
            if (gmPrefab == null) errors.Add("Missing GameManager prefab");
            else if (gmPrefab.GetComponent<GameManager>() == null || gmPrefab.GetComponent<SceneFlow>() == null)
                errors.Add("GameManager prefab components missing");

            var state = new GameState();
            state.AddEvidence("letter");
            state.SubmitEvidence("letter");
            state.AddEvidence("ledger");
            state.SubmitEvidence("ledger");
            state.AddEvidence("tape");
            state.SubmitEvidence("tape");
            state.revolverHandedIn = true;
            state.trust = 50;
            if (!state.HasSubmitted("tape")) errors.Add("GameState submit logic failed");
            if (state.trust != 50) errors.Add("GameState trust logic failed");

            if (errors.Count == 0)
            {
                Debug.Log("[Embers] Validation passed: 10 scenes, 8 chapters, evidence catalog, state logic.");
                if (Application.isBatchMode) EditorApplication.Exit(0);
            }
            else
            {
                foreach (var e in errors) Debug.LogError("[Embers] Validation: " + e);
                if (Application.isBatchMode) EditorApplication.Exit(1);
            }
        }

        // 剧情图校验：节点 id 唯一、startNode 存在、所有跳转目标存在。
        private static void ValidateStoryGraph(StoryChapter chapter, List<string> errors)
        {
            var ids = new HashSet<string>();
            foreach (var node in chapter.nodes)
            {
                if (node == null || string.IsNullOrEmpty(node.id))
                {
                    errors.Add(chapter.chapterId + ": 存在空节点或空 id");
                    continue;
                }
                if (!ids.Add(node.id)) errors.Add(chapter.chapterId + ": 重复节点 " + node.id);
            }

            if (!ids.Contains(chapter.startNodeId))
                errors.Add(chapter.chapterId + ": startNodeId 不存在: " + chapter.startNodeId);

            foreach (var node in chapter.nodes)
            {
                if (node == null) continue;
                if (!string.IsNullOrEmpty(node.nextNodeId) && !ids.Contains(node.nextNodeId))
                    errors.Add(chapter.chapterId + "/" + node.id + ": nextNodeId 不存在: " + node.nextNodeId);

                if (node.choices != null)
                {
                    foreach (var choice in node.choices)
                    {
                        if (choice == null) continue;
                        if (!string.IsNullOrEmpty(choice.nextNodeId) && !ids.Contains(choice.nextNodeId))
                            errors.Add(chapter.chapterId + "/" + node.id + ": choice 目标不存在: " + choice.nextNodeId);
                    }
                }
            }
        }

        [MenuItem("Embers/3. Delete Save File", priority = 20)]
        public static void DeleteSave()
        {
            SaveSystem.Delete();
            Debug.Log("[Embers] Save deleted: " + SaveSystem.Path);
        }

        // ------------------------------------------------------------------ folders / settings
        private static void EnsureFolders()
        {
            foreach (var d in new[]
            {
                Art + "/Backgrounds", Art + "/Characters", Art + "/Props", Art + "/UI",
                Data + "/Evidence", Data + "/Story", Prefabs, Scenes, Root + "/Resources/Story",
                Root + "/Scripts/Core", Root + "/Scripts/Data", Root + "/Scripts/Story", Root + "/Scripts/UI",
                Root + "/Editor", Root + "/Audio", Root + "/Fonts"
            })
            {
                if (!Directory.Exists(d)) Directory.CreateDirectory(d);
            }
            AssetDatabase.Refresh();
        }

        private static void ConfigureProject()
        {
            PlayerSettings.companyName = "Group X";
            PlayerSettings.productName = "余烬 Embers";
            PlayerSettings.defaultScreenWidth = 1920;
            PlayerSettings.defaultScreenHeight = 1080;
            PlayerSettings.fullScreenMode = FullScreenMode.Windowed;
            PlayerSettings.resizableWindow = true;
            PlayerSettings.colorSpace = ColorSpace.Gamma;
            EditorSettings.serializationMode = SerializationMode.ForceText;
        }

        // ------------------------------------------------------------------ art
        // 统一导入 Art 下的 Sprite，并设置 PPU/Filter，避免每张图手动改导入设置。
        private static Dictionary<string, Sprite> ImportArt()
        {
            var result = new Dictionary<string, Sprite>();
            var paths = new Dictionary<string, string>
            {
                { "parking", Art + "/Backgrounds/bg_parking.png" },
                { "hospital", Art + "/Backgrounds/bg_hospital.png" },
                { "warehouse", Art + "/Backgrounds/bg_warehouse.png" },
                { "shop", Art + "/Backgrounds/bg_shop.png" },
                { "study", Art + "/Backgrounds/bg_study.png" },
                { "casino", Art + "/Backgrounds/bg_casino.png" },
                { "stronghold", Art + "/Backgrounds/bg_stronghold.png" },
                { "hostile", Art + "/Backgrounds/bg_hostile_warehouse.png" },
                { "briefcase", Art + "/Backgrounds/briefcase.png" },
                // 立绘使用待机帧，避免把“行走动画帧”误当静态人物。
                { "liang", "Assets/Game/Animation/梁警官/待机/梁警官_待机_01.png" },
                { "gui", "Assets/Game/Animation/鬼哥/待机/鬼哥_待机_01.png" },
                { "hong", "Assets/Game/Animation/红姐/待机/红姐_待机_01.png" },
                { "zhou", "Assets/Game/Animation/周伯/待机/周伯_待机_01.png" },
                { "qi", "Assets/Game/Animation/阿七/待机/阿七_待机_01.png" },
                { "young", Art + "/Characters/char_shen_young.png" },
                { "father", Art + "/Characters/char_father.png" },
                { "advisor", Art + "/Characters/char_advisor.png" },
                { "gang", Art + "/Characters/char_gang.png" },
                { "gui_portrait", Art + "/Characters/char_gui_portrait.png" },
                { "shen_2d", Art + "/Characters/char_shen_2d.png" },
                { "face_calm", Art + "/Characters/face_calm.png" },
                { "face_sad", Art + "/Characters/face_sad.png" },
                { "face_angry", Art + "/Characters/face_angry.png" },
                { "face_alert", Art + "/Characters/face_alert.png" },
                { "face_smile", Art + "/Characters/face_smile.png" },
                { "face_shock", Art + "/Characters/face_shock.png" },
                { "face_blank", Art + "/Characters/face_blank.png" },
                { "shen_hero", Art + "/Characters/char_shen_hero.png" },
                { "shen_sprite", Art + "/Characters/char_shen_sprite.png" },
                // 新增角色立绘：只用于对话立绘，不直接替换场景待机帧。
                { "zhou_portrait", Art + "/Portraits/char_zhou_portrait.png" },
                { "hong_portrait", Art + "/Portraits/char_hong_portrait.png" },
                { "qi_normal", Art + "/Portraits/char_qi_normal.png" },
                { "qi_injured", Art + "/Portraits/char_qi_injured.png" },
                // 老幕僚死亡演出 / 序章 CG / 章节卡。
                { "advisor_death_01", Art + "/CG/advisor_death_01.png" },
                { "advisor_death_02", Art + "/CG/advisor_death_02.png" },
                { "advisor_death_03", Art + "/CG/advisor_death_03.png" },
                { "advisor_death_04", Art + "/CG/advisor_death_04.png" },
                { "prologue_01", Art + "/CG/prologue_01.png" },
                { "prologue_02", Art + "/CG/prologue_02.png" },
                { "prologue_03", Art + "/CG/prologue_03.png" },
                { "prologue_04", Art + "/CG/prologue_04.png" },
                { "prologue_05", Art + "/CG/prologue_05.png" },
                { "fx_gunfire", Art + "/CG/fx_gunfire.png" },
                { "fx_blood", Art + "/CG/fx_blood.png" },
                { "card_00", Art + "/CG/chapter_card_00.png" },
                { "card_01", Art + "/CG/chapter_card_01.png" },
                { "card_02", Art + "/CG/chapter_card_02.png" },
                { "card_03", Art + "/CG/chapter_card_03.png" },
                // 赌场道具。
                { "casino_chips", Art + "/Props/casino_chips.png" },
                { "casino_dice", Art + "/Props/casino_dice.png" },
                { "casino_cards", Art + "/Props/casino_cards.png" },
                { "casino_mahjong", Art + "/Props/casino_mahjong.png" },
                { "casino_glass", Art + "/Props/casino_glass.png" },
                { "casino_ashtray", Art + "/Props/casino_ashtray.png" },
                { "gun", Art + "/Props/gun.png" },
                { "tape", Art + "/Props/tape.png" },
                { "papers", Art + "/Props/papers.png" },
                { "platform", Art + "/Props/platform.png" },
                { "crate", Art + "/Props/crate.png" },
                { "checkpoint", Art + "/Props/checkpoint.png" },
                { "pit", Art + "/Props/pit.png" },
                { "logo", Art + "/UI/logo.png" },
            };

            foreach (var kv in paths)
            {
                var sprite = ImportSprite(kv.Value);
                if (sprite != null) result[kv.Key] = sprite;
                else Debug.LogWarning("[Embers] 无法导入: " + kv.Value);
            }
            return result;
        }

        private static Sprite ImportSprite(string path)
        {
            var importer = AssetImporter.GetAtPath(path) as TextureImporter;
            if (importer == null) return null;
            importer.textureType = TextureImporterType.Sprite;
            importer.spriteImportMode = SpriteImportMode.Single;
            importer.spritePixelsPerUnit = 100f;
            importer.mipmapEnabled = false;
            importer.alphaIsTransparency = true;
            importer.maxTextureSize = 2048;
            importer.textureCompression = TextureImporterCompression.Uncompressed;
            importer.SaveAndReimport();
            return AssetDatabase.LoadAssetAtPath<Sprite>(path);
        }

        // ------------------------------------------------------------------ evidence
        private static EvidenceCatalog BuildEvidence()
        {
            var letter = MakeEvidence("Evidence_Letter", "letter", "周伯手写密信", "周伯勾结外部势力、策划山联内乱的手写密信。", "鬼哥储物箱", true, 1);
            var ledger = MakeEvidence("Evidence_Ledger", "ledger", "财务账本残页", "周伯挪用山联资产、收买内线的账目残页。", "红姐交付", true, 2);
            var tape = MakeEvidence("Evidence_Tape", "tape", "目击证人录音磁带", "老幕僚录下的周伯酒后自白。", "和胜联据点", true, 3);
            var revolver = MakeEvidence("Evidence_Revolver", "revolver", "父亲旧左轮", "沈父遗物，也是本案凶器。上交或扣下，决定结局。", "随身携带", true, 4);
            var receipt = MakeEvidence("Evidence_Receipt", "receipt", "鬼哥收受好处的收条", "揭露鬼哥与周伯利益交易的收条。", "赌场后台", false, 5);
            var roster = MakeEvidence("Evidence_Roster", "roster", "帮派人员花名册", "周伯团伙骨干名单。", "红姐情报", false, 6);
            var tip = MakeEvidence("Evidence_Tip", "tip", "匿名告密信", "侧面佐证周伯残暴，无法律效力。", "街边混混", false, 7);

            var catalog = LoadOrCreate<EvidenceCatalog>(Data + "/EvidenceCatalog.asset");
            catalog.evidence = new List<EvidenceDefinition> { letter, ledger, tape, revolver, receipt, roster, tip };
            EditorUtility.SetDirty(catalog);
            return catalog;
        }

        private static EvidenceDefinition MakeEvidence(string file, string id, string name, string desc, string source, bool required, int order)
        {
            var path = Data + "/Evidence/" + file + ".asset";
            var def = LoadOrCreate<EvidenceDefinition>(path);
            def.id = id;
            def.displayName = name;
            def.description = desc;
            def.source = source;
            def.required = required;
            def.order = order;
            EditorUtility.SetDirty(def);
            return def;
        }

        // ------------------------------------------------------------------ story
        // 生成三章 StoryChapter 资产（第一章也包含鬼哥/储物箱分支）。
        private static Dictionary<string, StoryChapter> BuildChapters(Dictionary<string, Sprite> s)
        {
            var chapters = new Dictionary<string, StoryChapter>();
            chapters["Prologue"] = BuildPrologue(s);
            chapters["Chapter01_Parking"] = BuildChapter01(s);
            chapters["Chapter01_Casino"] = BuildCasinoStory(s);
            chapters["Chapter02_Shop"] = BuildChapter02ShopStory(s);
            chapters["Chapter02_Storehouse"] = BuildChapter02StorehouseStory(s);
            chapters["Chapter02_Hospital"] = BuildChapter02(s);
            chapters["Chapter02_Stronghold"] = BuildChapter02StrongholdStory(s);
            chapters["Chapter03_Warehouse"] = BuildChapter03(s);
            Debug.Log("[Embers] BuildChapters: " + (chapters["Prologue"] != null) + "/" + (chapters["Chapter01_Parking"] != null) + "/" + (chapters["Chapter02_Hospital"] != null) + "/" + (chapters["Chapter03_Warehouse"] != null));
            return chapters;
        }

        private static StoryChapter NewChapter(string id, string title, string location, string objective)
        {
            var path = Root + "/Resources/Story/" + id + ".asset";
            var ch = LoadOrCreate<StoryChapter>(path);
            ch.chapterId = id;
            ch.title = title;
            ch.location = location;
            ch.objective = objective;
            ch.startNodeId = "start";
            ch.introNodeId = "";
            ch.nodes = new List<StoryNode>();
            return ch;
        }

        private static StoryLine L(string speaker, string text, Sprite portrait = null, Sprite fullscreen = null)
        {
            return new StoryLine
            {
                speaker = speaker,
                text = text,
                portrait = portrait,
                fullscreen = fullscreen,
                portraitRight = true
            };
        }

        private static StoryChoice C(string text, string next, int trust = 0, string[] submit = null, bool revolver = false, string flag = null, bool requiresB2 = false)
        {
            var c = new StoryChoice
            {
                text = text,
                nextNodeId = next,
                trustDelta = trust,
                submitRevolver = revolver,
                setFlag = flag,
                requiresB2 = requiresB2
            };
            if (submit != null) c.submitEvidenceIds.AddRange(submit);
            return c;
        }

        private static StoryNode N(string id)
        {
            return new StoryNode { id = id, enterGrantEvidenceIds = new List<string>() };
        }

        // 序章：不可操作的书房剪影演出。播放完由 GameManager 自动进入第一章。
        private static StoryChapter BuildPrologue(Dictionary<string, Sprite> s)
        {
            var ch = NewChapter("Prologue", "序章 · 残夜", "沈家老宅 · 书房 · 1990年代", "看完这一夜。");

            var start = N("start");
            start.lines.Add(L("旁白", "临州，1990年代。沈家老宅的书房，雨下了一整夜。", null, s["card_00"]));
            start.lines.Add(L("旁白", "桌上放着一把旧左轮。父亲说，那是沈家最后一件干净的东西。", null, s["prologue_01"]));
            start.lines.Add(L("沈父", "阿烬，记住，枪不是用来报仇的。", s["father"]));
            start.lines.Add(L("少年沈烬", "那是用来做什么的？", s["young"]));
            start.lines.Add(L("沈父", "用来让活着的人，还有得选。", s["father"]));
            start.lines.Add(L("旁白", "门外传来脚步声。周伯的影子停在门缝里。"));
            start.lines.Add(L("周伯", "大哥，和胜联的人到了。", s["zhou_portrait"]));
            start.lines.Add(L("沈父", "让他们在楼下等。", s["father"]));
            start.lines.Add(L("旁白", "枪响的时候，少年沈烬正躲在书柜后面。", null, s["prologue_02"]));
            start.lines.Add(L("旁白", "他看见父亲倒下，看见周伯的鞋从血里退开。", null, s["prologue_04"]));
            start.lines.Add(L("杀手", "东西找到了吗？", s["gang"]));
            start.lines.Add(L("周伯", "没有。搜。", s["zhou_portrait"]));
            start.lines.Add(L("少年沈烬", "……", s["young"]));
            start.lines.Add(L("旁白", "那一夜之后，沈家只剩一个名字。", null, s["prologue_05"]));
            start.lines.Add(L("沈烬", "十年。现在，轮到我问一句为什么。", s["face_calm"]));

            ch.nodes.Add(start);
            EditorUtility.SetDirty(ch);
            return ch;
        }

        // 第一章可选子地图：赌场后台。只做短遭遇和收条拾取，不推进章节。
        private static StoryChapter BuildCasinoStory(Dictionary<string, Sprite> s)
        {
            var ch = NewChapter("Chapter01_Casino", "第一章 · 赌场后台", "合发夜总会 · 后台", "看看周伯在做什么。");
            ch.startNodeId = "zhou";

            var zhou = N("zhou");
            zhou.returnToExploration = true;
            zhou.lines.Add(L("旁白", "后台的灯是绿的，桌上摊着账本和筹码。"));
            zhou.lines.Add(L("周伯", "你不该来这儿。", s["zhou_portrait"]));
            zhou.lines.Add(L("沈烬", "我只是来拿鬼哥落下的东西。", s["face_calm"]));
            zhou.lines.Add(L("周伯", "有些人，拿了东西就再也走不出去。", s["zhou_portrait"]));
            zhou.lines.Add(L("旁白", "周伯把一枚筹码推到桌边，没有再看沈烬。"));

            var receipt = N("receipt");
            receipt.returnToExploration = true;
            receipt.enterGrantEvidenceIds.Add("receipt");
            receipt.lines.Add(L("旁白", "桌角压着一张收条，墨迹还没干。"));
            receipt.lines.Add(L("沈烬", "周伯的印。鬼哥说得没错。", s["face_alert"]));

            ch.nodes.AddRange(new[] { zhou, receipt });
            EditorUtility.SetDirty(ch);
            return ch;
        }

        private static StoryChapter BuildChapter01(Dictionary<string, Sprite> s)
        {
            var ch = NewChapter("Chapter01_Parking", "第一章 · 潜伏东兴", "雨夜停车场 · 23:47", "先和鬼哥谈谈，再去仓库外开箱。");

            var intro = N("intro");
            intro.returnToExploration = true;
            intro.lines.Add(L("旁白", "雨夜停车场。霓虹被雨水泡成一条红线。", null, s["card_01"]));
            ch.introNodeId = "intro";

            var ghost = N("npc_ghost");
            ghost.enterSetFlag = "ghost_talked";
            ghost.lines.Add(L("鬼哥", "货在仓库外的储物箱里。拿了就走，别多问。", s["gui"]));
            ghost.lines.Add(L("沈烬", "你今晚一直在看码头。", s["face_alert"]));
            ghost.lines.Add(L("鬼哥", "周伯的人来了。别从正门走。", s["gui"]));
            ghost.lines.Add(L("沈烬", "他给了你什么？", s["face_calm"]));
            ghost.lines.Add(L("鬼哥", "……一张收条。够我闭嘴，也够你保命。", s["gui"]));
            ghost.choices.Add(C("收下那张收条。", "ghost_receipt"));
            ghost.choices.Add(C("不问了，转身离开。", "ghost_leave"));

            var ghostReceipt = N("ghost_receipt");
            ghostReceipt.returnToExploration = true;
            ghostReceipt.enterGrantEvidenceIds.Add("receipt");
            ghostReceipt.lines.Add(L("鬼哥", "周伯给的钱，我一分没花。收条上有他的印。", s["gui"]));
            ghostReceipt.lines.Add(L("沈烬", "你留着命，比留着钱有用。", s["face_calm"]));
            ghostReceipt.lines.Add(L("旁白", "鬼哥把收条塞进他手里，转身走进雨里。"));

            var ghostLeave = N("ghost_leave");
            ghostLeave.returnToExploration = true;
            ghostLeave.lines.Add(L("旁白", "鬼哥没有再说。他把帽檐压低，退回雨里。"));
            ghostLeave.lines.Add(L("沈烬", "每个人都有自己的价码。", s["face_sad"]));

            var start = N("start");
            start.lines.Add(L("旁白", "鬼哥说的储物箱就在仓库外。"));
            start.lines.Add(L("旁白", "箱子是旧的，锁却换过。雨水顺着铁皮往下淌。"));
            start.lines.Add(L("沈烬", "先看看里面有什么。", s["face_calm"]));
            start.choices.Add(C("打开储物箱。", "open"));
            start.choices.Add(C("先观察四周。", "observe"));

            var observe = N("observe");
            observe.lines.Add(L("旁白", "雨里停着一辆没熄火的车。车窗后有人影。"));
            observe.lines.Add(L("沈烬", "……有人在盯我。", s["face_alert"]));
            observe.lines.Add(L("旁白", "他数了三秒。车没有动，人影也没有动。"));
            observe.nextNodeId = "open";

            var open = N("open");
            open.enterGrantEvidenceIds.Add("letter");
            open.enterTrustDelta = 10;
            open.enterSetFlag = "crate_opened";
            open.lines.Add(L("旁白", "储物箱里是一封手写密信，和一张旧照片。"));
            open.lines.Add(L("旁白", "照片上，父亲、周伯、还有一个年轻时的鬼哥，站在山联招牌下。"));
            open.lines.Add(L("沈烬", "周伯的字。他亲手把山联卖给了和胜联。", s["face_calm"]));
            open.lines.Add(L("沈烬", "十年。他终于肯自己写下来。", s["face_alert"]));
            open.choices.Add(C("把密信收好，去见梁警官。", "end"));

            var end = N("end");
            end.returnToExploration = true;
            end.lines.Add(L("旁白", "雨更大了。仓库外，一辆没有警灯的车停在路边。"));
            end.lines.Add(L("沈烬", "梁警官。", s["face_calm"]));
            end.lines.Add(L("旁白", "他站在雨里，像已经等了很久。"));

            // 梁警官的剧情全部集中在他自己的交互节点里。
            var liang = N("liang");
            liang.lines.Add(L("梁警官", "你拿到了什么？", s["liang"]));
            liang.lines.Add(L("沈烬", "周伯的手写密信。", s["face_calm"]));
            liang.lines.Add(L("梁警官", "仇恨，不能当作证据。", s["liang"]));
            liang.choices.Add(C("把密信交给梁警官。", "liang_submit", 5, new[] { "letter" }));
            liang.choices.Add(C("把密信留在身上。", "liang_keep"));

            var liangSubmit = N("liang_submit");
            liangSubmit.lines.Add(L("梁警官", "单凭一封密信，还不足以送他上法庭。", s["liang"]));
            liangSubmit.lines.Add(L("梁警官", "但至少，能让他睡不着。", s["liang"]));
            liangSubmit.lines.Add(L("沈烬", "我要的不是他睡不着。", s["face_calm"]));
            liangSubmit.nextNodeId = "liang_case";

            var liangKeep = N("liang_keep");
            liangKeep.lines.Add(L("沈烬", "还不到时候。", s["face_calm"]));
            liangKeep.lines.Add(L("旁白", "他把信折好，贴着胸口放进内袋。纸页被雨打湿了一角。"));
            liangKeep.nextNodeId = "liang_case";

            var liangCase = N("liang_case");
            liangCase.lines.Add(L("梁警官", "周伯最近在转移山联的资产，还和和胜联的人接触。", s["liang"]));
            liangCase.lines.Add(L("梁警官", "我来，是因为他的行为已经越过了线。", s["liang"]));
            liangCase.lines.Add(L("梁警官", "我需要你帮我收集证据。", s["liang"]));
            liangCase.lines.Add(L("沈烬", "你要一个黑帮的人帮你？", s["face_alert"]));
            liangCase.lines.Add(L("梁警官", "我要一个证人。别用你的方式。", s["liang"]));
            liangCase.lines.Add(L("旁白", "远处传来警笛。梁警官没有回头。"));

            ch.nodes.AddRange(new[] { intro, ghost, ghostReceipt, ghostLeave, start, observe, open, end, liang, liangSubmit, liangKeep, liangCase });
            EditorUtility.SetDirty(ch);
            return ch;
        }

        private static StoryChapter BuildChapter02ShopStory(Dictionary<string, Sprite> s)
        {
            var ch = NewChapter("Chapter02_Shop", "第二章 · 街边小店", "临州 · 街边小店", "穿过小店，去货仓。");
            ch.introNodeId = "start";
            var start = N("start");
            start.returnToExploration = true;
            start.lines.Add(L("旁白", "雨把街边小店的塑料帘子打得发亮。柜台后面没有人。", null, s["card_02"]));
            start.lines.Add(L("旁白", "阿七靠在货架边，身上还没有伤。"));
            start.lines.Add(L("阿七", "哥，货仓那边的门没锁。", s["qi_normal"]));
            start.lines.Add(L("沈烬", "这里也不安全了。", s["face_alert"]));
            ch.nodes.Add(start);
            EditorUtility.SetDirty(ch);
            return ch;
        }

        private static StoryChapter BuildChapter02StorehouseStory(Dictionary<string, Sprite> s)
        {
            var ch = NewChapter("Chapter02_Storehouse", "第二章 · 敌对货仓", "和胜联 · 货仓", "穿过货仓，去医院。");
            ch.introNodeId = "start";
            var start = N("start");
            start.returnToExploration = true;
            start.enterSetFlag = "advisor_dead";
            start.lines.Add(L("旁白", "货仓里只剩被翻乱的木箱，和一股潮湿的铁锈味。"));
            start.lines.Add(L("旁白", "老幕僚靠在货仓门口，捂着肋下的伤口。", null, s["advisor_death_01"]));
            start.lines.Add(L("旁白", "他想站起来，腿却先软了下去。", null, s["advisor_death_02"]));
            start.lines.Add(L("老幕僚", "……别让阿七……走我的路……", s["advisor"], s["advisor_death_03"]));
            start.lines.Add(L("阿七", "叔——！", s["qi_normal"]));
            start.lines.Add(L("旁白", "血在雨里散开。老幕僚没有再回答。", null, s["advisor_death_04"]));
            start.lines.Add(L("沈烬", "把他记着。现在先把他们转走的东西找出来。", s["face_alert"]));
            ch.nodes.Add(start);
            EditorUtility.SetDirty(ch);
            return ch;
        }

        private static StoryChapter BuildChapter02StrongholdStory(Dictionary<string, Sprite> s)
        {
            var ch = NewChapter("Chapter02_Stronghold", "第二章 · 梁警官布场", "和胜联 · 旧唐楼外", "把证据交给梁警官。");
            ch.startNodeId = "liang_pre";

            // 最后上交证物放在布场；交付后直接进入只有沈烬/周伯的鸿门宴。
            var liangPre = N("liang_pre");
            liangPre.enterSetFlag = "liang_final_talked";
            liangPre.lines.Add(L("梁警官", "东西带来了吗？", s["liang"]));
            liangPre.lines.Add(L("沈烬", "带来了。", s["face_calm"]));
            liangPre.lines.Add(L("梁警官", "现在交，还来得及。", s["liang"]));
            liangPre.lines.Add(L("梁警官", "交出去之后，就不能再拿它做筹码。", s["liang"]));
            liangPre.choices.Add(C("把证据和左轮都交给梁警官。", "liang_pre_give", 10, new[] { "letter", "ledger", "tape" }, true));
            liangPre.choices.Add(C("只交证据，左轮留下。", "liang_pre_evidence", 5, new[] { "letter", "ledger", "tape" }));
            liangPre.choices.Add(C("什么都不交。", "liang_pre_keep", -5));

            var give = N("liang_pre_give");
            give.lines.Add(L("旁白", "梁警官把证据和左轮分别装进证物袋。"));
            give.lines.Add(L("梁警官", "进去吧。我在门外。", s["liang"]));

            var evidence = N("liang_pre_evidence");
            evidence.lines.Add(L("旁白", "梁警官收下证据，左轮仍留在沈烬身上。"));
            evidence.lines.Add(L("梁警官", "枪别带进去。至少今晚别。", s["liang"]));

            var keep = N("liang_pre_keep");
            keep.lines.Add(L("梁警官", "你还是要自己选。", s["liang"]));
            keep.lines.Add(L("沈烬", "一直都是。", s["face_calm"]));

            ch.nodes.AddRange(new[] { liangPre, give, evidence, keep });
            EditorUtility.SetDirty(ch);
            return ch;
        }

        private static StoryChapter BuildChapter02(Dictionary<string, Sprite> s)
        {
            var ch = NewChapter("Chapter02_Hospital", "第二章 · 裂痕", "永昌泰医院 · 病房 7 · 02:14", "和阿七谈谈，再去见梁警官。");

            var start = N("start");
            start.enterSetFlag = "qi_talked";
            start.lines.Add(L("旁白", "永昌泰医院，凌晨两点。走廊尽头只有一间病房还亮着。"));
            start.lines.Add(L("旁白", "阿七靠在床头，左手缠着渗血的纱布。窗外的雨把霓虹泡成一片红。"));
            start.lines.Add(L("沈烬", "医生说你要观察二十四小时。", s["face_sad"]));
            start.lines.Add(L("阿七", "死不了。哥，你先回答我。", s["qi_injured"]));
            start.lines.Add(L("阿七", "十年前沈家出事那晚，你为什么没来找我？", s["qi_injured"]));
            start.lines.Add(L("沈烬", "……", s["face_sad"]));
            start.choices.Add(C("把计划全部告诉他。", "truth", 25));
            start.choices.Add(C("继续隐瞒。", "hide", -15));

            var truth = N("truth");
            truth.lines.Add(L("沈烬", "因为我不知道还能信谁。", s["face_calm"]));
            truth.lines.Add(L("沈烬", "周伯的人在警局里。我找谁，谁死。", s["face_alert"]));
            truth.lines.Add(L("阿七", "那你现在信我？", s["qi_injured"]));
            truth.lines.Add(L("沈烬", "我信。所以我把命交给你。", s["face_calm"]));
            truth.lines.Add(L("阿七", "那就别再一个人扛。", s["qi_injured"]));
            truth.lines.Add(L("阿七", "红姐让我把这个给你。她说，周伯的账不止一本。", s["qi_injured"]));
            truth.choices.Add(C("收下阿七给的告密信。", "tip"));
            truth.choices.Add(C("让他留着，别把他也拖进来。", "submit"));

            var tip = N("tip");
            tip.enterGrantEvidenceIds.Add("tip");
            tip.lines.Add(L("阿七", "一个街边混混写的。他不敢署名。", s["qi_injured"]));
            tip.lines.Add(L("沈烬", "匿名信不能上法庭，但能让我知道该找谁。", s["face_calm"]));
            tip.lines.Add(L("阿七", "哥，别再一个人去。", s["qi_injured"]));
            tip.nextNodeId = "submit";

            var hide = N("hide");
            hide.lines.Add(L("沈烬", "还不是时候。", s["face_calm"]));
            hide.lines.Add(L("阿七", "我懂了。", s["qi_injured"]));
            hide.lines.Add(L("阿七", "你谁都不信，包括我。", s["qi_injured"]));
            hide.lines.Add(L("旁白", "他把脸转向窗外。吊瓶里的液体一滴一滴往下掉。"));
            hide.nextNodeId = "submit";

            var submit = N("submit");
            submit.enterGrantEvidenceIds.Add("ledger");
            submit.enterGrantEvidenceIds.Add("tape");
            submit.lines.Add(L("旁白", "红姐把账本和磁带放在床头柜上，没进门。"));
            submit.lines.Add(L("沈烬", "山联的账。还有老幕僚死前录的那段话。", s["face_calm"]));
            submit.lines.Add(L("旁白", "证据先收好。走廊尽头，梁警官还在等。"));
            submit.nextNodeId = "red";

            var red = N("red");
            red.lines.Add(L("旁白", "走廊尽头，红姐靠着自动售货机，手里夹着一支没点的烟。"));
            red.lines.Add(L("红姐", "花名册在我这儿。周伯的人，今晚都会去鸿门宴。", s["hong_portrait"]));
            red.lines.Add(L("红姐", "你要不要？", s["hong_portrait"]));
            red.choices.Add(C("收下花名册。", "red_take", 5));
            red.choices.Add(C("不连累她。", "red_refuse"));

            var redTake = N("red_take");
            redTake.enterGrantEvidenceIds.Add("roster");
            redTake.lines.Add(L("红姐", "别死。死了，就没人记得他们了。", s["hong_portrait"]));
            redTake.lines.Add(L("沈烬", "你也是。", s["face_calm"]));
            redTake.nextNodeId = "end";

            var redRefuse = N("red_refuse");
            redRefuse.lines.Add(L("沈烬", "你留着。今晚之后，临州需要有人活着作证。", s["face_calm"]));
            redRefuse.lines.Add(L("红姐", "……好。", s["hong_portrait"]));
            redRefuse.nextNodeId = "end";

            var end = N("end");
            end.returnToExploration = true;
            end.lines.Add(L("沈烬", "今晚之后，临州要么换一种规矩，要么换一个死人。", s["face_calm"]));
            end.lines.Add(L("旁白", "走廊尽头，梁警官还在等。"));

            // 第二章的“交证据/走法庭”也全部放到梁警官的交互节点里。
            var liang = N("liang");
            liang.lines.Add(L("梁警官", "账本和磁带呢？", s["liang"]));
            liang.lines.Add(L("沈烬", "在这里。", s["face_calm"]));
            liang.lines.Add(L("梁警官", "单有这些还不够。周伯会说是伪造的。", s["liang"]));
            liang.choices.Add(C("全部交给梁警官。", "liang_submit", 10, new[] { "ledger", "tape" }));
            liang.choices.Add(C("只交账本，磁带留下。", "liang_submit", 5, new[] { "ledger" }));
            liang.choices.Add(C("再等等。", "liang_submit", -5));

            var liangSubmit = N("liang_submit");
            liangSubmit.lines.Add(L("梁警官", "够了。剩下的交给法庭。", s["liang"]));
            liangSubmit.lines.Add(L("沈烬", "如果法庭没用呢？", s["face_alert"]));
            liangSubmit.lines.Add(L("梁警官", "那就先让法庭试一次。", s["liang"]));
            liangSubmit.nextNodeId = "liang_case";

            var liangCase = N("liang_case");
            liangCase.lines.Add(L("梁警官", "周伯不会坐以待毙。今晚他会去鸿门宴。", s["liang"]));
            liangCase.lines.Add(L("梁警官", "别用你的方式。", s["liang"]));
            liangCase.lines.Add(L("旁白", "雨声里，远处传来警笛。"));

            ch.nodes.AddRange(new[] { start, truth, tip, hide, submit, red, redTake, redRefuse, end, liang, liangSubmit, liangCase });
            EditorUtility.SetDirty(ch);
            return ch;
        }

        private static StoryChapter BuildChapter03(Dictionary<string, Sprite> s)
        {
            var ch = NewChapter("Chapter03_Warehouse", "第三章 · 鸿门宴", "鸿门宴仓库 · 雨夜", "");
            ch.startNodeId = "start";

            // 最终场景只保留沈烬和周伯；梁警官与其他人已经在上一场布场。
            var start = N("start");
            start.lines.Add(L("旁白", "鸿门宴仓库。长桌。两把椅子。一盏吊灯。", null, s["card_03"]));
            start.lines.Add(L("旁白", "桌上是热茶，墙上是旧山联旗。门外停着两辆没熄火的车。"));
            start.lines.Add(L("周伯", "坐。你父亲当年也坐这个位置。", s["zhou_portrait"]));
            start.lines.Add(L("沈烬", "他坐的时候，你站在他身后。", s["face_alert"]));
            start.lines.Add(L("周伯", "江湖，本就是人走茶凉。", s["zhou_portrait"]));
            start.nextNodeId = "final";

            var final = N("final");
            final.lines.Add(L("旁白", "周伯把茶杯推过来。杯底压着一张旧照片。"));
            final.lines.Add(L("周伯", "阿七在医院，红姐在门外。你以为你还有别的路？", s["zhou_portrait"]));
            final.lines.Add(L("梁警官", "把东西给我，我保他们。", s["liang"]));
            final.lines.Add(L("周伯", "或者，坐下。椅子还是热的。", s["zhou_portrait"]));
            final.lines.Add(L("旁白", "三个人。三种规矩。"));
            final.lines.Add(L("沈烬", "这一次，我选。", s["face_calm"]));
            final.choices.Add(C("交出证据，配合警方。", "ending_b2", 0, new[] { "letter", "ledger", "tape" }, true, "ending_b2", true));
            final.choices.Add(C("扣下扳机，亲手了结。", "ending_b1", 0, null, false, "ending_b1"));
            final.choices.Add(C("出卖同伴，投靠周伯。", "ending_a", 0, null, false, "ending_a"));

            var endingB2 = N("ending_b2");
            endingB2.enterSfx = "rain_stop";
            endingB2.lines.Add(L("旁白", "枪被放在桌上。梁把证据一件件装进证物袋。"));
            endingB2.lines.Add(L("周伯", "你以为一张法庭传票，能杀得了我？", s["zhou_portrait"]));
            endingB2.lines.Add(L("梁警官", "不能。但能让你坐在这里，听别人念你的名字。", s["liang"]));
            endingB2.lines.Add(L("旁白", "门外，阿七扶着墙站着；红姐把伞递给他。"));
            endingB2.lines.Add(L("旁白", "雨停了。天光从铁窗的缝里漏进来。"));

            var endingB1 = N("ending_b1");
            endingB1.enterSfx = "gunshot";
            endingB1.lines.Add(L("旁白", "枪响。周伯倒下时，茶还是热的。"));
            endingB1.lines.Add(L("梁警官", "沈烬。把枪放下。", s["liang"]));
            endingB1.lines.Add(L("旁白", "阿七在门外喊他的名字。他没有回头。"));
            endingB1.lines.Add(L("旁白", "雨没有停。临州多了一个死人，少了一个答案。"));

            var endingA = N("ending_a");
            endingA.lines.Add(L("周伯", "聪明。椅子是你的了。", s["zhou_portrait"]));
            endingA.lines.Add(L("旁白", "梁被按在桌上。阿七的电话再也没人接。"));
            endingA.lines.Add(L("旁白", "沈烬坐下。窗外的雨声，像很多年前那一夜。"));

            ch.nodes.AddRange(new[] { start, final, endingB2, endingB1, endingA });
            EditorUtility.SetDirty(ch);
            return ch;
        }

        // ------------------------------------------------------------------ prefabs
        // 生成第一章玩家 Prefab：Rigidbody2D + Collider + Sprite + PlayerMotor2D。
        private static GameObject BuildPlayerPrefab(Dictionary<string, Sprite> s)
        {
            var root = new GameObject("Player");
            root.tag = "Player";
            root.layer = 6;
            // BETA 观感但可玩：只放大 Sprite，不缩放根节点/Collider。
            root.transform.localScale = Vector3.one;

            var playerLabel = root.AddComponent<NpcNameLabel>();
            playerLabel.displayName = "沈烬";

            var spriteGo = new GameObject("Sprite", typeof(SpriteRenderer));
            spriteGo.transform.SetParent(root.transform, false);
            var sr = spriteGo.GetComponent<SpriteRenderer>();
            sr.sprite = s["shen_sprite"];
            sr.sortingOrder = 5;
            // 2 倍 BETA 观感；只放大 Sprite，2.448 是半高，脚底仍落在根节点。
            spriteGo.transform.localScale = Vector3.one * 0.408f;
            spriteGo.transform.localPosition = new Vector3(0f, 2.448f, 0f);

            var rb = root.AddComponent<Rigidbody2D>();
            rb.gravityScale = 2.5f;
            rb.freezeRotation = true;
            rb.collisionDetectionMode = CollisionDetectionMode2D.Continuous;
            rb.interpolation = RigidbodyInterpolation2D.Interpolate;

            var col = root.AddComponent<BoxCollider2D>();
            col.size = new Vector2(0.9f, 2.0f);
            col.offset = new Vector2(0f, 1.0f);

            var motor = root.AddComponent<PlayerMotor2D>();
            motor.spriteRenderer = sr;
            motor.groundMask = 1 << 11;
            motor.moveSpeed = 6f;
            motor.jumpSpeed = 8.5f;
            motor.gravityScale = 2.5f;

            // 动画状态机与桥接脚本放在 Sprite 子物体上；控制器来自队友的动画资源。
            var animator = spriteGo.AddComponent<Animator>();
            var controller = AssetDatabase.LoadAssetAtPath<RuntimeAnimatorController>(
                "Assets/Game/Animation/少年沈烬/沈状态机.controller");
            if (controller != null) animator.runtimeAnimatorController = controller;
            animator.applyRootMotion = false;
            var animation = spriteGo.AddComponent<PlayerAnimationController>();
            animation.animator = animator;
            animation.playerMotor = motor;
            animation.spriteRenderer = sr;
            animation.idleAnim = "沈烬待机";
            animation.runAnim = "沈烬行走";

            var idleFrame = AssetDatabase.LoadAssetAtPath<Sprite>(
                "Assets/Game/Animation/少年沈烬/待机/少年沈烬_待机_01.png");
            if (idleFrame != null) sr.sprite = idleFrame;

            var path = Prefabs + "/Player.prefab";
            var prefab = PrefabUtility.SaveAsPrefabAsset(root, path);
            Object.DestroyImmediate(root);
            return prefab;
        }
        private static GameObject BuildGameManagerPrefab(EvidenceCatalog catalog)
        {
            var root = new GameObject("GameManager");
            var gm = root.AddComponent<GameManager>();
            gm.evidenceCatalog = catalog;
            root.AddComponent<SceneFlow>();
            var audio = root.AddComponent<AudioDirector>();
            audio.rainLoop = AssetDatabase.LoadAssetAtPath<AudioClip>(Root + "/Audio/rain_loop.wav");
            audio.gunshot = AssetDatabase.LoadAssetAtPath<AudioClip>(Root + "/Audio/gunshot.wav");
            audio.uiClick = AssetDatabase.LoadAssetAtPath<AudioClip>(Root + "/Audio/ui_click.wav");
            root.AddComponent<AudioSource>();

            var path = Prefabs + "/GameManager.prefab";
            var prefab = PrefabUtility.SaveAsPrefabAsset(root, path);
            Object.DestroyImmediate(root);
            return prefab;
        }

        // 生成常驻 UIRoot Prefab：标题/HUD/对话/证据/暂停/结局/Toast/FadePanel。
        private static GameObject BuildUIRootPrefab(Dictionary<string, Sprite> s)
        {
            var root = new GameObject("UIRoot", typeof(RectTransform), typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
            var canvas = root.GetComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvas.sortingOrder = 10;
            var scaler = root.GetComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            // 参考分辨率调小 = 所有 UI 文字/文本框整体放大 25%。
            scaler.referenceResolution = new Vector2(1536, 864);
            scaler.matchWidthOrHeight = 0.5f;
            root.AddComponent<UIRoot>();

            var eventSystem = new GameObject("EventSystem", typeof(EventSystem), typeof(StandaloneInputModule));
            eventSystem.transform.SetParent(root.transform, false);

            BuildTitlePanel(root.transform, s);
            BuildHudPanel(root.transform);
            BuildDialoguePanel(root.transform);
            BuildEvidencePanel(root.transform, s);
            BuildPausePanel(root.transform);
            BuildEndingPanel(root.transform, s);
            BuildToast(root.transform);
            BuildFader(root.transform);

            var path = Prefabs + "/UIRoot.prefab";
            var prefab = PrefabUtility.SaveAsPrefabAsset(root, path);
            Object.DestroyImmediate(root);
            return prefab;
        }

        // ------------------------------------------------------------------ UI helpers
        private static readonly Color Bone = new Color32(232, 223, 201, 255);
        private static readonly Color Red = new Color32(190, 48, 37, 255);
        private static readonly Color Muted = new Color32(157, 145, 128, 255);
        private static readonly Color Ink = new Color32(8, 8, 10, 255);
        private static readonly Color Gold = new Color32(217, 160, 91, 255);

        private static RectTransform NewRect(string name, Transform parent, params Type[] components)
        {
            var go = new GameObject(name, typeof(RectTransform));
            if (components != null && components.Length > 0)
            {
                foreach (var c in components) go.AddComponent(c);
            }
            var rt = go.GetComponent<RectTransform>();
            rt.SetParent(parent, false);
            return rt;
        }

        private static void Stretch(RectTransform rt, float l = 0f, float b = 0f, float r = 0f, float t = 0f)
        {
            rt.anchorMin = Vector2.zero;
            rt.anchorMax = Vector2.one;
            rt.pivot = new Vector2(0.5f, 0.5f);
            rt.offsetMin = new Vector2(l, b);
            rt.offsetMax = new Vector2(-r, -t);
        }

        private static void Place(RectTransform rt, float x, float y, float w, float h)
        {
            rt.anchorMin = rt.anchorMax = new Vector2(0f, 1f);
            rt.pivot = new Vector2(0f, 1f);
            rt.anchoredPosition = new Vector2(x, -y);
            rt.sizeDelta = new Vector2(w, h);
        }

        private static void PlaceRight(RectTransform rt, float x, float y, float w, float h)
        {
            rt.anchorMin = rt.anchorMax = new Vector2(1f, 1f);
            rt.pivot = new Vector2(1f, 1f);
            rt.anchoredPosition = new Vector2(-x, -y);
            rt.sizeDelta = new Vector2(w, h);
        }

        private static void PlaceBottom(RectTransform rt, float x, float bottom, float w, float h)
        {
            rt.anchorMin = rt.anchorMax = new Vector2(0f, 0f);
            rt.pivot = new Vector2(0f, 0f);
            rt.anchoredPosition = new Vector2(x, bottom);
            rt.sizeDelta = new Vector2(w, h);
        }

        private static void PlaceBottomRight(RectTransform rt, float x, float bottom, float w, float h)
        {
            rt.anchorMin = rt.anchorMax = new Vector2(1f, 0f);
            rt.pivot = new Vector2(1f, 0f);
            rt.anchoredPosition = new Vector2(-x, bottom);
            rt.sizeDelta = new Vector2(w, h);
        }

        private static Image AddImage(Transform parent, string name, Sprite sprite, Color color, bool raycast = false)
        {
            var go = new GameObject(name, typeof(RectTransform), typeof(Image));
            go.transform.SetParent(parent, false);
            var img = go.GetComponent<Image>();
            img.sprite = sprite;
            img.color = color;
            img.raycastTarget = raycast;
            img.preserveAspect = false;
            return img;
        }

        private static TextMeshProUGUI AddText(Transform parent, string name, string value, int size, Color color,
            TextAnchor anchor = TextAnchor.MiddleLeft, bool serif = false, bool title = false, FontStyles style = FontStyles.Normal)
        {
            var go = new GameObject(name, typeof(RectTransform), typeof(TextMeshProUGUI));
            go.transform.SetParent(parent, false);
            var text = go.GetComponent<TextMeshProUGUI>();
            text.font = defaultTmpFont;
            text.fontSize = size;
            text.color = color;
            text.alignment = anchor == TextAnchor.MiddleCenter ? TextAlignmentOptions.Center
                : anchor == TextAnchor.MiddleRight ? TextAlignmentOptions.Right
                : TextAlignmentOptions.Left;
            text.text = value;
            text.enableWordWrapping = true;
            text.overflowMode = TextOverflowModes.Overflow;
            text.lineSpacing = 5f;
            text.richText = true;
            text.raycastTarget = false;
            text.fontStyle = style;
            if (serif || title)
            {
                var role = go.AddComponent<TMPFontRole>();
                role.serif = true;
                role.title = title;
            }
            return text;
        }

        private static Button AddButton(Transform parent, string name, string label, int size, Color color, Color labelColor)
        {
            var go = new GameObject(name, typeof(RectTransform), typeof(Image), typeof(Button));
            go.transform.SetParent(parent, false);
            var img = go.GetComponent<Image>();
            img.color = color;
            var btn = go.GetComponent<Button>();
            btn.targetGraphic = img;
            btn.transition = Selectable.Transition.ColorTint;
            var colors = btn.colors;
            colors.normalColor = Color.white;
            colors.highlightedColor = new Color(1.08f, 1.05f, 1f, 1f);
            colors.pressedColor = new Color(0.8f, 0.75f, 0.7f, 1f);
            colors.disabledColor = new Color(0.55f, 0.55f, 0.55f, 0.7f);
            btn.colors = colors;
            var nav = btn.navigation;
            nav.mode = Navigation.Mode.None;
            btn.navigation = nav;

            var text = AddText(go.transform, "Label", label, size, labelColor, TextAnchor.MiddleCenter);
            Stretch(text.rectTransform, 18f, 0f, 18f, 0f);
            return btn;
        }

        private static GameObject AddPanel(Transform parent, string name, Sprite bg, Color overlay, bool active = false)
        {
            var image = AddImage(parent, name, bg, bg != null ? Color.white : new Color(0f, 0f, 0f, 0f), true);
            var rt = image.rectTransform;
            Stretch(rt);
            if (overlay.a > 0.001f)
            {
                var dim = AddImage(rt, "Overlay", null, overlay, true);
                Stretch(dim.rectTransform);
            }
            image.gameObject.SetActive(active);
            return image.gameObject;
        }

        // ------------------------------------------------------------------ panels
        private static void BuildTitlePanel(Transform root, Dictionary<string, Sprite> s)
        {
            var panel = AddPanel(root, "TitlePanel", s["parking"], new Color(0f, 0f, 0f, 0.62f), true);
            panel.AddComponent<TitleUI>();

            var kicker = AddText(panel.transform, "Kicker", "GROUP X   ·   NARRATIVE 100X   ·   ASSIGNMENT 08", 15, Red, TextAnchor.MiddleLeft, serif: false);
            Place(kicker.rectTransform, 90f, 64f, 900f, 28f);
            var topRight = AddText(panel.transform, "TopRight", "ASSIGNMENT 08   ·   2026", 13, Muted, TextAnchor.MiddleRight);
            PlaceRight(topRight.rectTransform, 90f, 64f, 600f, 28f);

            var logo = AddImage(panel.transform, "Logo", s["logo"], Color.white, false);
            Place(logo.rectTransform, 86f, 240f, 620f, 262f);
            logo.preserveAspect = true;

            var tagline = AddText(panel.transform, "Tagline", "不让人站在你身后，就不会被背后捅刀。\n但也永远，没有人替你挡刀。", 20, Muted, TextAnchor.MiddleLeft, serif: true);
            Place(tagline.rectTransform, 96f, 560f, 760f, 92f);
            tagline.lineSpacing = 8f;

            var line = AddImage(panel.transform, "VerticalLine", null, new Color(Red.r, Red.g, Red.b, 0.55f), false);
            Place(line.rectTransform, 930f, 220f, 1f, 590f);

            AddMenuButton(panel.transform, "NewGameButton", "开 始 新 游 戏", "NEW GAME", "01", 1030f, 300f, true);
            AddMenuButton(panel.transform, "ContinueButton", "继 续", "CONTINUE", "02", 1030f, 408f, false);
            AddMenuButton(panel.transform, "QuitButton", "退 出", "QUIT", "03", 1030f, 516f, false);

            var warning = AddText(panel.transform, "Warning", "本作含暴力、创伤与犯罪题材描写。建议 16 岁以上体验。", 14, Muted);
            PlaceBottom(warning.rectTransform, 90f, 48f, 900f, 50f);
            var version = AddText(panel.transform, "Version", "v0.2  ·  UI PASS  ·  1920×1080  ·  2D NARRATIVE ACTION", 12, Muted, TextAnchor.MiddleRight);
            PlaceBottomRight(version.rectTransform, 90f, 48f, 700f, 40f);
        }

        private static Button AddMenuButton(Transform parent, string name, string cn, string en, string number, float x, float y, bool active)
        {
            var go = new GameObject(name, typeof(RectTransform), typeof(Image), typeof(Button));
            go.transform.SetParent(parent, false);
            var img = go.GetComponent<Image>();
            img.color = active ? new Color(0.05f, 0.045f, 0.045f, 0.86f) : new Color(0.03f, 0.03f, 0.04f, 0.52f);
            var btn = go.GetComponent<Button>();
            btn.targetGraphic = img;
            btn.transition = Selectable.Transition.ColorTint;
            var colors = btn.colors;
            colors.normalColor = Color.white;
            colors.highlightedColor = new Color(1.15f, 1.08f, 1f, 1f);
            colors.pressedColor = new Color(0.8f, 0.75f, 0.7f, 1f);
            btn.colors = colors;
            var nav = btn.navigation;
            nav.mode = Navigation.Mode.None;
            btn.navigation = nav;
            Place(go.GetComponent<RectTransform>(), x, y, 620f, 92f);

            var no = AddText(go.transform, "Number", number, 12, active ? Red : Muted);
            Place(no.rectTransform, 24f, 18f, 80f, 24f);
            var cnText = AddText(go.transform, "CN", cn, 28, active ? Bone : Muted, TextAnchor.MiddleLeft, serif: true);
            Place(cnText.rectTransform, 72f, 12f, 430f, 44f);
            var enText = AddText(go.transform, "EN", en, 10, active ? new Color(0.72f, 0.66f, 0.56f) : new Color(0.52f, 0.47f, 0.40f));
            Place(enText.rectTransform, 74f, 58f, 430f, 20f);
            enText.characterSpacing = 12f;

            if (active)
            {
                var bar = AddImage(go.transform, "ActiveBar", null, Red, false);
                Place(bar.rectTransform, 0f, 0f, 3f, 92f);
            }
            return btn;
        }
        private static void BuildHudPanel(Transform root)
        {
            var panel = AddPanel(root, "HUDPanel", null, Color.clear);
            panel.GetComponent<Image>().raycastTarget = false;
            panel.AddComponent<HUDUI>();
            var rt = panel.GetComponent<RectTransform>();
            Stretch(rt);

            var chapter = AddText(panel.transform, "ChapterText", "第一章 · 潜伏东兴", 30, Bone, TextAnchor.MiddleLeft, serif: true, title: true);
            Place(chapter.rectTransform, 80f, 40f, 900f, 46f);
            var location = AddText(panel.transform, "LocationText", "雨夜停车场 · 23:47", 14, Muted);
            Place(location.rectTransform, 82f, 90f, 800f, 28f);
            location.characterSpacing = 2f;

            var evidence = AddText(panel.transform, "EvidenceText", "证据  00      TAB 查看", 16, Bone, TextAnchor.MiddleRight);
            PlaceRight(evidence.rectTransform, 80f, 44f, 520f, 34f);
            evidence.characterSpacing = 4f;
            var time = AddText(panel.transform, "TimeText", "23:47", 26, Bone, TextAnchor.MiddleRight, serif: true);
            PlaceRight(time.rectTransform, 80f, 82f, 260f, 34f);

            var objectiveBox = AddImage(panel.transform, "ObjectiveBox", null, new Color(0.03f, 0.03f, 0.04f, 0.62f), false);
            PlaceBottomRight(objectiveBox.rectTransform, 80f, 58f, 520f, 96f);
            var objectiveLabel = AddText(objectiveBox.transform, "ObjectiveLabel", "CURRENT OBJECTIVE", 9, Red);
            Place(objectiveLabel.rectTransform, 18f, 12f, 300f, 20f);
            objectiveLabel.characterSpacing = 8f;
            var objective = AddText(objectiveBox.transform, "ObjectiveText", "目标：找到鬼哥的储物箱。", 15, Bone, TextAnchor.MiddleRight);
            PlaceBottomRight(objective.rectTransform, 18f, 16f, 480f, 44f);

            var hint = AddText(panel.transform, "HintText", "A / D  移动      SPACE  跳跃 / 互动      TAB  证据      ESC  暂停", 12, Muted);
            PlaceBottom(hint.rectTransform, 80f, 52f, 1100f, 30f);
            hint.characterSpacing = 2f;

            var line = AddImage(panel.transform, "TopLine", null, new Color(Red.r, Red.g, Red.b, 0.45f), false);
            Place(line.rectTransform, 80f, 140f, 380f, 1f);
            var line2 = AddImage(panel.transform, "TopLineSoft", null, new Color(Bone.r, Bone.g, Bone.b, 0.12f), false);
            Place(line2.rectTransform, 80f, 141f, 1760f, 1f);

            var prompt = AddImage(panel.transform, "PromptPanel", null, new Color(0.03f, 0.03f, 0.04f, 0.86f), false);
            var prt = prompt.rectTransform;
            prt.anchorMin = prt.anchorMax = new Vector2(0.5f, 0f);
            prt.pivot = new Vector2(0.5f, 0f);
            prt.anchoredPosition = new Vector2(0f, 138f);
            prt.sizeDelta = new Vector2(560f, 54f);
            var promptText = AddText(prompt.transform, "PromptText", "按 E 查看储物箱", 15, Bone, TextAnchor.MiddleCenter);
            Stretch(promptText.rectTransform, 18f, 0f, 18f, 0f);
            prompt.gameObject.SetActive(false);

            panel.SetActive(false);
        }
        private static void BuildDialoguePanel(Transform root)
        {
            var panel = AddPanel(root, "DialoguePanel", null, Color.clear);
            panel.GetComponent<Image>().raycastTarget = false;
            panel.AddComponent<DialogueUI>();

            var topBar = AddImage(panel.transform, "TopBar", null, new Color(0f, 0f, 0f, 0.92f), false);
            Place(topBar.rectTransform, 0f, 0f, 1920f, 74f);
            var bottomBar = AddImage(panel.transform, "BottomBar", null, new Color(0f, 0f, 0f, 0.92f), false);
            PlaceBottom(bottomBar.rectTransform, 0f, 0f, 1920f, 26f);

            var loc = AddText(panel.transform, "LocLabel", "雨夜 · 东兴后巷      DIALOGUE", 10, Muted);
            Place(loc.rectTransform, 80f, 92f, 700f, 22f);
            loc.characterSpacing = 5f;

            var box = AddImage(panel.transform, "Box", null, new Color(0.025f, 0.025f, 0.03f, 0.94f), true);
            PlaceBottom(box.rectTransform, 60f, 38f, 1800f, 380f);
            var topEdge = AddImage(box.transform, "TopEdge", null, new Color(Bone.r, Bone.g, Bone.b, 0.18f), false);
            Place(topEdge.rectTransform, 0f, 0f, 1800f, 1f);
            var leftEdge = AddImage(box.transform, "LeftEdge", null, Red, false);
            Place(leftEdge.rectTransform, 0f, 0f, 2f, 380f);

            var name = AddText(panel.transform, "NameText", "梁警官", 20, Red);
            PlaceBottom(name.rectTransform, 100f, 342f, 700f, 30f);
            name.characterSpacing = 8f;
            var body = AddText(panel.transform, "BodyText", "", 30, Bone, TextAnchor.MiddleLeft, serif: true);
            PlaceBottom(body.rectTransform, 100f, 195f, 1140f, 130f);
            body.lineSpacing = 10f;

            var hint = AddText(panel.transform, "ContinueHint", "SPACE / 点击  继续", 12, Muted, TextAnchor.MiddleRight);
            PlaceBottomRight(hint.rectTransform, 104f, 54f, 420f, 26f);

            // 立绘框只露出上半身：RectMask2D 裁切，Portrait 放大后顶部对齐。
            var frame = AddImage(panel.transform, "PortraitFrame", null, new Color(0f, 0f, 0f, 0.5f), false);
            PlaceBottomRight(frame.rectTransform, 60f, 34f, 380f, 570f);
            // UI 整体放大 25%，立绘框反向缩放 0.8，保持立绘视觉大小/位置不变。
            frame.rectTransform.localScale = Vector3.one * 0.8f;
            frame.rectTransform.anchoredPosition *= 0.8f;
            frame.gameObject.AddComponent<RectMask2D>();

            var portrait = AddImage(frame.transform, "Portrait", null, Color.white, false);
            var prt = portrait.rectTransform;
            prt.anchorMin = prt.anchorMax = new Vector2(0.5f, 1f);
            prt.pivot = new Vector2(0.5f, 1f);
            prt.sizeDelta = new Vector2(540f, 810f);
            prt.anchoredPosition = Vector2.zero;
            portrait.preserveAspect = true;
            portrait.enabled = false;

            var choices = NewRect("Choices", panel.transform);
            PlaceBottom(choices, 100f, 52f, 1120f, 160f);
            for (int i = 0; i < 3; i++)
            {
                var b = AddButton(choices, "Choice" + i, (i + 1).ToString("00") + "   选项", 19, new Color(0.07f, 0.065f, 0.06f, 0.94f), Bone);
                var brt = b.GetComponent<RectTransform>();
                PlaceBottom(brt, 0f, 108f - i * 54f, 1080f, 46f);
                var label = b.GetComponentInChildren<TMP_Text>();
                if (label != null)
                {
                    label.alignment = TextAlignmentOptions.Left;
                    Stretch(label.rectTransform, 24f, 0f, 24f, 0f);
                }
                var bar = AddImage(b.transform, "Accent", null, new Color(Red.r, Red.g, Red.b, 0.55f), false);
                Place(bar.rectTransform, 0f, 0f, 2f, 46f);
                b.gameObject.SetActive(false);
            }
            choices.gameObject.SetActive(false);

            panel.SetActive(false);
        }
        private static void BuildEvidencePanel(Transform root, Dictionary<string, Sprite> s)
        {
            var panel = AddPanel(root, "EvidencePanel", s["briefcase"], new Color(0f, 0f, 0f, 0.72f));
            panel.AddComponent<EvidenceUI>();

            var left = AddImage(panel.transform, "LeftPanel", null, new Color(0.02f, 0.02f, 0.025f, 0.66f), true);
            Place(left.rectTransform, 0f, 0f, 1080f, 1080f);

            var title = AddText(panel.transform, "EvidenceTitle", "证 据  /  EVIDENCE", 40, Bone, TextAnchor.MiddleLeft, serif: true, title: true);
            Place(title.rectTransform, 80f, 56f, 900f, 56f);
            var sub = AddText(panel.transform, "EvidenceSub", "CASE FILE   ·   山联灭门 / 1996   ·   提交对象：梁警官", 12, Red);
            Place(sub.rectTransform, 82f, 116f, 900f, 26f);
            sub.characterSpacing = 4f;

            for (int i = 0; i < 4; i++)
            {
                var row = AddImage(panel.transform, "Row" + i, null, new Color(0.04f, 0.04f, 0.045f, 0.58f), false);
                Place(row.rectTransform, 70f, 180f + i * 118f, 940f, 104f);
                var hair = AddImage(row.transform, "Hair", null, new Color(Bone.r, Bone.g, Bone.b, 0.12f), false);
                PlaceBottom(hair.rectTransform, 0f, 0f, 940f, 1f);

                var idx = AddText(row.transform, "Index", (i + 1).ToString("00"), 12, Muted);
                Place(idx.rectTransform, 20f, 22f, 50f, 22f);
                var nm = AddText(row.transform, "Name", "—", 23, Bone, TextAnchor.MiddleLeft, serif: true);
                Place(nm.rectTransform, 70f, 14f, 620f, 34f);
                var src = AddText(row.transform, "Source", "", 11, Muted);
                Place(src.rectTransform, 70f, 54f, 650f, 36f);
                var stamp = AddText(row.transform, "Stamp", "未 提 交", 10, Muted, TextAnchor.MiddleRight);
                PlaceRight(stamp.rectTransform, 18f, 34f, 180f, 26f);
                stamp.characterSpacing = 4f;
            }

            var optional = AddText(panel.transform, "OptionalLine", "可选证据：鬼哥收条 / 帮派花名册 / 匿名告密信", 11, Muted);
            Place(optional.rectTransform, 80f, 690f, 920f, 28f);

            var side = AddImage(panel.transform, "SidePanel", null, new Color(0.025f, 0.025f, 0.03f, 0.62f), false);
            Place(side.rectTransform, 1130f, 180f, 700f, 560f);
            var hand = AddText(side.transform, "HandLabel", "HAND IN TO", 9, Red);
            Place(hand.rectTransform, 30f, 24f, 300f, 20f);
            hand.characterSpacing = 8f;

            var portrait = AddImage(side.transform, "LiangPortrait", s["liang"], Color.white, false);
            Place(portrait.rectTransform, 30f, 62f, 120f, 160f);
            portrait.preserveAspect = true;
            var who = AddText(side.transform, "Who", "梁 警 官", 26, Bone, TextAnchor.MiddleLeft, serif: true);
            Place(who.rectTransform, 172f, 70f, 420f, 36f);
            var role = AddText(side.transform, "Role", "山联旧案负责人\n只谈证据，不谈感情", 11, Muted);
            Place(role.rectTransform, 174f, 112f, 420f, 50f);

            var quote = AddText(side.transform, "Quote", "“仇恨，不能当作证据。”", 21, Bone, TextAnchor.MiddleLeft, serif: true);
            Place(quote.rectTransform, 30f, 260f, 620f, 48f);
            var note = AddText(side.transform, "Note", "必要证据会随剧情自动进入背包。\n持有 ≠ 提交。是否交出去，才是选择。", 12, Muted);
            Place(note.rectTransform, 30f, 320f, 620f, 80f);

            var close = AddButton(panel.transform, "CloseButton", "关 闭   TAB", 16, new Color(0.05f, 0.045f, 0.04f, 0.9f), Bone);
            PlaceRight(close.GetComponent<RectTransform>(), 86f, 60f, 240f, 52f);

            panel.SetActive(false);
        }
        private static void BuildPausePanel(Transform root)
        {
            var panel = AddPanel(root, "PausePanel", null, new Color(0f, 0f, 0f, 0.9f));
            panel.AddComponent<PauseUI>();

            var zan = AddText(panel.transform, "PauseZan", "暂", 120, Bone, TextAnchor.MiddleLeft, serif: true, title: true);
            Place(zan.rectTransform, 96f, 160f, 200f, 160f);
            var ting = AddText(panel.transform, "PauseTing", "停", 120, Bone, TextAnchor.MiddleLeft, serif: true, title: true);
            Place(ting.rectTransform, 96f, 320f, 200f, 160f);
            var paused = AddText(panel.transform, "PauseEn", "PAUSED", 11, Red);
            Place(paused.rectTransform, 104f, 520f, 220f, 22f);
            paused.characterSpacing = 12f;

            var resume = AddButton(panel.transform, "ResumeButton", "继 续 游 戏", 22, new Color(0.06f, 0.055f, 0.05f, 0.9f), Bone);
            Place(resume.GetComponent<RectTransform>(), 600f, 330f, 420f, 64f);
            var evidence = AddButton(panel.transform, "EvidenceButton", "证 据", 22, new Color(0.06f, 0.055f, 0.05f, 0.9f), Bone);
            Place(evidence.GetComponent<RectTransform>(), 600f, 410f, 420f, 64f);
            var titleBtn = AddButton(panel.transform, "TitleButton", "返 回 标 题", 22, new Color(0.06f, 0.055f, 0.05f, 0.9f), Muted);
            Place(titleBtn.GetComponent<RectTransform>(), 600f, 490f, 420f, 64f);

            var record = AddImage(panel.transform, "RecordPanel", null, new Color(0.03f, 0.03f, 0.035f, 0.55f), false);
            Place(record.rectTransform, 1140f, 250f, 650f, 520f);
            var rk = AddText(record.transform, "RecordKicker", "CURRENT RECORD", 9, Red);
            Place(rk.rectTransform, 30f, 24f, 300f, 20f);
            rk.characterSpacing = 8f;
            var ch = AddText(record.transform, "RecordChapter", "第二章 · 裂痕", 28, Bone, TextAnchor.MiddleLeft, serif: true);
            Place(ch.rectTransform, 30f, 58f, 560f, 40f);
            var loc = AddText(record.transform, "RecordLocation", "永昌泰医院 · 病房 7 · 02:14", 12, Muted);
            Place(loc.rectTransform, 30f, 102f, 560f, 28f);

            var deaths = AddText(record.transform, "Deaths", "03", 34, Bone, TextAnchor.MiddleLeft, serif: true);
            Place(deaths.rectTransform, 30f, 160f, 130f, 46f);
            var deathsL = AddText(record.transform, "DeathsLabel", "DEATHS", 9, Muted);
            Place(deathsL.rectTransform, 32f, 208f, 130f, 20f);
            deathsL.characterSpacing = 6f;

            var ev = AddText(record.transform, "EvidenceCount", "04", 34, Bone, TextAnchor.MiddleLeft, serif: true);
            Place(ev.rectTransform, 190f, 160f, 130f, 46f);
            var evL = AddText(record.transform, "EvidenceLabel", "EVIDENCE", 9, Muted);
            Place(evL.rectTransform, 192f, 208f, 150f, 20f);
            evL.characterSpacing = 6f;

            var chap = AddText(record.transform, "ChapterCount", "02", 34, Bone, TextAnchor.MiddleLeft, serif: true);
            Place(chap.rectTransform, 360f, 160f, 130f, 46f);
            var chapL = AddText(record.transform, "ChapterLabel", "CHAPTER", 9, Muted);
            Place(chapL.rectTransform, 362f, 208f, 130f, 20f);
            chapL.characterSpacing = 6f;

            var quote = AddText(record.transform, "PauseQuote", "“有些人，只能背对着说话。”", 18, Bone, TextAnchor.MiddleLeft, serif: true);
            Place(quote.rectTransform, 30f, 300f, 580f, 60f);
            var hint = AddText(panel.transform, "PauseHint", "ESC 返回游戏      ↑ ↓ 选择      ENTER 确认", 11, Muted);
            PlaceBottom(hint.rectTransform, 96f, 48f, 900f, 26f);

            panel.SetActive(false);
        }
        private static void BuildEndingPanel(Transform root, Dictionary<string, Sprite> s)
        {
            var panel = AddPanel(root, "EndingPanel", s["parking"], new Color(0f, 0f, 0f, 0.62f));
            panel.AddComponent<EndingUI>();

            var warm = AddImage(panel.transform, "Warm", null, new Color(0.36f, 0.22f, 0.12f, 0.14f), false);
            Stretch(warm.rectTransform);

            var kicker = AddText(panel.transform, "EndingKicker", "ENDING B2   ·   THE FIRE", 12, Red, TextAnchor.MiddleCenter);
            Place(kicker.rectTransform, 0f, 170f, 1920f, 28f);
            kicker.characterSpacing = 8f;

            var title = AddText(panel.transform, "EndingTitle", "生 火", 150, Bone, TextAnchor.MiddleCenter, serif: true, title: true);
            Place(title.rectTransform, 0f, 210f, 1920f, 200f);
            var body = AddText(panel.transform, "EndingBody", "", 24, Bone, TextAnchor.MiddleCenter, serif: true);
            Place(body.rectTransform, 420f, 440f, 1080f, 170f);
            body.lineSpacing = 10f;
            var state = AddText(panel.transform, "EndingState", "", 14, Gold, TextAnchor.MiddleCenter);
            Place(state.rectTransform, 0f, 620f, 1920f, 30f);
            state.characterSpacing = 4f;

            var sealBg = AddImage(panel.transform, "SealBg", null, new Color(0.08f, 0.03f, 0.03f, 0.88f), false);
            Place(sealBg.rectTransform, 1540f, 470f, 110f, 110f);
            foreach (var edge in new[] { "Top", "Bottom", "Left", "Right" })
            {
                var e = AddImage(sealBg.transform, "Edge" + edge, null, new Color(Red.r, Red.g, Red.b, 0.85f), false);
                if (edge == "Top") Place(e.rectTransform, 0f, 0f, 110f, 2f);
                else if (edge == "Bottom") PlaceBottom(e.rectTransform, 0f, 0f, 110f, 2f);
                else if (edge == "Left") Place(e.rectTransform, 0f, 0f, 2f, 110f);
                else PlaceRight(e.rectTransform, 0f, 0f, 2f, 110f);
            }
            var seal = AddText(panel.transform, "SealText", "烬", 46, Red, TextAnchor.MiddleCenter, serif: true);
            Place(seal.rectTransform, 1540f, 470f, 110f, 110f);
            seal.rectTransform.localRotation = Quaternion.Euler(0f, 0f, -6f);

            var replay = AddButton(panel.transform, "ReplayButton", "重 新 开 始", 19, new Color(0.06f, 0.055f, 0.05f, 0.9f), Bone);
            Place(replay.GetComponent<RectTransform>(), 640f, 740f, 300f, 56f);
            var back = AddButton(panel.transform, "ReturnTitleButton", "返 回 标 题", 19, new Color(0.06f, 0.055f, 0.05f, 0.9f), Muted);
            Place(back.GetComponent<RectTransform>(), 980f, 740f, 300f, 56f);

            panel.SetActive(false);
        }
        private static void BuildFader(Transform root)
        {
            var go = new GameObject("FadePanel", typeof(RectTransform), typeof(Image), typeof(CanvasGroup), typeof(ScreenFader));
            go.transform.SetParent(root, false);
            Stretch(go.GetComponent<RectTransform>());
            var img = go.GetComponent<Image>();
            img.color = Color.black;
            img.raycastTarget = false;
            var group = go.GetComponent<CanvasGroup>();
            group.alpha = 0f;
            group.blocksRaycasts = false;
            group.interactable = false;
        }
        private static void BuildToast(Transform root)
        {
            var rt = NewRect("Toast", root);
            rt.anchorMin = rt.anchorMax = new Vector2(0.5f, 1f);
            rt.pivot = new Vector2(0.5f, 1f);
            rt.anchoredPosition = new Vector2(0f, -150f);
            rt.sizeDelta = new Vector2(900f, 56f);
            var group = rt.gameObject.AddComponent<CanvasGroup>();
            group.alpha = 0f;
            group.blocksRaycasts = false;
            group.interactable = false;
            rt.gameObject.AddComponent<ToastUI>();

            var bg = AddImage(rt, "ToastBG", null, new Color(0.04f, 0.03f, 0.03f, 0.9f), false);
            Stretch(bg.rectTransform);
            var text = AddText(rt, "ToastText", "", 20, Bone, TextAnchor.MiddleCenter);
            Stretch(text.rectTransform, 20f, 0f, 20f, 0f);
        }

        // ------------------------------------------------------------------ scenes
        // 生成 5 个场景；只有第一章带探索层。
        private static void BuildScenes(GameObject uiPrefab, GameObject gmPrefab, GameObject playerPrefab, Dictionary<string, Sprite> s)
        {
            BuildScene("Boot", s["parking"], null, true, false, false, uiPrefab, gmPrefab, playerPrefab, s);
            BuildScene("Prologue", s["study"], "Prologue", false, false, false, uiPrefab, gmPrefab, null, s);
            BuildScene("Chapter01_Parking", s["parking"], "Chapter01_Parking", false, false, true, uiPrefab, gmPrefab, playerPrefab, s);
            BuildScene("Chapter01_Casino", s["casino"], "Chapter01_Casino", false, false, true, uiPrefab, gmPrefab, playerPrefab, s);
            BuildScene("Chapter02_Shop", s["shop"], "Chapter02_Shop", false, false, true, uiPrefab, gmPrefab, playerPrefab, s);
            BuildScene("Chapter02_Storehouse", s["hostile"], "Chapter02_Storehouse", false, false, true, uiPrefab, gmPrefab, playerPrefab, s);
            BuildScene("Chapter02_Hospital", s["hospital"], "Chapter02_Hospital", false, false, true, uiPrefab, gmPrefab, playerPrefab, s);
            BuildScene("Chapter02_Stronghold", s["stronghold"], "Chapter02_Stronghold", false, false, true, uiPrefab, gmPrefab, playerPrefab, s);
            BuildScene("Chapter03_Warehouse", s["warehouse"], "Chapter03_Warehouse", false, false, true, uiPrefab, gmPrefab, playerPrefab, s);
            BuildScene("Ending", s["parking"], null, false, true, false, uiPrefab, gmPrefab, playerPrefab, s);
        }

        // 单个场景：相机、背景、GameManager、UIRoot、StoryPlayer/探索层。
        private static void BuildScene(string name, Sprite background, string chapterId, bool boot, bool ending, bool exploration,
            GameObject uiPrefab, GameObject gmPrefab, GameObject playerPrefab, Dictionary<string, Sprite> sprites)
        {
            var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);

            var camGo = new GameObject("Main Camera", typeof(Camera), typeof(AudioListener));
            camGo.tag = "MainCamera";
            var cam = camGo.GetComponent<Camera>();
            cam.orthographic = true;
            // 探索场景降低机位/拉远，给 3 倍 Sprite 留出空间；序章仍用 5.4。
            cam.orthographicSize = 5.4f;
            cam.clearFlags = CameraClearFlags.SolidColor;
            cam.backgroundColor = Color.black;
            camGo.transform.position = new Vector3(0f, 0f, -10f);

            var bgGo = new GameObject("Background", typeof(SpriteRenderer));
            var sr = bgGo.GetComponent<SpriteRenderer>();
            sr.sprite = background;
            sr.sortingOrder = -10;
            bgGo.transform.position = Vector3.zero;

            var gm = (GameObject)PrefabUtility.InstantiatePrefab(gmPrefab);
            gm.name = "GameManager";

            var ui = (GameObject)PrefabUtility.InstantiatePrefab(uiPrefab);
            ui.name = "UIRoot";

            if (!string.IsNullOrEmpty(chapterId))
            {
                var spGo = new GameObject("StoryPlayer");
                var sp = spGo.AddComponent<StoryPlayer>();
                sp.chapterId = chapterId;
                sp.autoStart = !exploration;
                sp.hideHud = chapterId == "Prologue";

                if (exploration && playerPrefab != null)
                {
                    if (chapterId == "Chapter01_Parking")
                        BuildExploration(camGo, sp, playerPrefab, sprites);
                    else if (chapterId == "Chapter02_Hospital")
                        BuildHospitalExploration(camGo, sp, playerPrefab, sprites);
                    else if (chapterId == "Chapter03_Warehouse")
                        BuildWarehouseExploration(camGo, sp, playerPrefab, sprites);
                    else if (chapterId == "Chapter01_Casino")
                        BuildCasinoExploration(camGo, sp, playerPrefab, sprites);
                    else if (chapterId == "Chapter02_Shop")
                        BuildLinkExploration(camGo, sp, playerPrefab, sprites, "Chapter02_Storehouse",
                            "临州 · 街边小店", "穿过小店，去货仓。");
                    else if (chapterId == "Chapter02_Storehouse")
                        BuildLinkExploration(camGo, sp, playerPrefab, sprites, "Chapter02_Hospital",
                            "和胜联 · 货仓", "穿过去医院。");
                    else if (chapterId == "Chapter02_Stronghold")
                        BuildStrongholdExploration(camGo, sp, playerPrefab, sprites);
                }
                else if (chapterId == "Prologue")
                {
                    BuildPrologueActors(sprites);
                }
                else
                {
                    BuildNpcs(chapterId, sprites);
                }
                Debug.Log("[Embers] Scene " + name + " story=" + chapterId + " exploration=" + exploration);
            }

            if (boot) new GameObject("BootController").AddComponent<BootController>();
            if (ending) new GameObject("EndingController").AddComponent<EndingController>();

            OrganizeSceneHierarchy();

            EditorSceneManager.MarkSceneDirty(scene);
            EditorSceneManager.SaveScene(scene, Scenes + "/" + name + ".unity");
        }

        // 所有场景统一挂到“场景”根下，按环境/人物/交互/区域/系统分组。
        private static void OrganizeSceneHierarchy()
        {
            var scene = SceneManager.GetActiveScene();
            var sceneRoot = new GameObject("场景").transform;
            var groups = new Dictionary<string, Transform>();

            Transform Group(string name)
            {
                if (groups.TryGetValue(name, out var existing)) return existing;
                var go = new GameObject(name);
                go.transform.SetParent(sceneRoot, false);
                groups[name] = go.transform;
                return go.transform;
            }

            var roots = scene.GetRootGameObjects();
            foreach (var go in roots)
            {
                if (go == null || go.transform == sceneRoot) continue;
                if (go.name == "GameManager" || go.name == "UIRoot") continue;

                string group = null;
                var n = go.name;
                if (n.StartsWith("Background") || n.StartsWith("背景") ||
                    n.StartsWith("Ground") || n.StartsWith("Boundary"))
                    group = "环境";
                else if (n == "Player" || n.StartsWith("NPC_") || n.StartsWith("序章_") ||
                         n == "GhostNPC" || n == "赌场_龙套" || n == "帮派龙套" ||
                         n.StartsWith("据点_"))
                    group = "人物";
                else if (n.StartsWith("Checkpoint") || n == "StorageBox" ||
                         n == "Parking_CasinoDoor" || n == "Casino_Exit" ||
                         n == "Link_Exit" || n == "赌场_收条")
                    group = "交互";
                else if (n.StartsWith("区域_"))
                    group = "区域";
                else if (n == "Main Camera" || n == "StoryPlayer" ||
                         n == "BootController" || n == "EndingController" ||
                         n == "Chapter03_Cast")
                    group = "系统";

                if (group != null) go.transform.SetParent(Group(group), true);
            }
        }

        // 第一章探索层：三段地面/两个坑/两个检查点/鬼哥/储物箱/相机。
        private static void BuildExploration(GameObject camGo, StoryPlayer story, GameObject playerPrefab, Dictionary<string, Sprite> s)
        {
            // 三块背景：停车场 → 后巷 → 仓库外，保证走到最右侧仍有画面。
            for (int i = 1; i <= 2; i++)
            {
                var bg = new GameObject(i == 1 ? "背景_后巷" : "背景_仓库外", typeof(SpriteRenderer));
                var bgsr = bg.GetComponent<SpriteRenderer>();
                bgsr.sprite = s["parking"];
                bgsr.color = Color.white;
                bgsr.sortingOrder = -10;
                // 交替镜像：相邻背景的边缘像素对齐，消除图2里的竖向裂缝/“坑”。
                bgsr.flipX = i % 2 == 1;
                bg.transform.position = new Vector3(19.2f * i, 0f, 0f);
            }

            // 连续地面：去掉深坑，保留检查点；玩家可以一路走到章末的梁警官。
            CreateGround("Ground_A", 11.2f, 41.6f, s);
            // 从组员 BETA 场景里保留的合理意图：左右边界加不可见挡墙，防止走出关卡。
            CreateBoundaryWall("Boundary_Left", -9.55f, -4f, 10f);
            CreateBoundaryWall("Boundary_Right", 31.7f, -4f, 10f);

            var player = (GameObject)PrefabUtility.InstantiatePrefab(playerPrefab);
            player.name = "Player";
            player.transform.position = new Vector3(-6.5f, -3.2f, 0f);
            var motor = player.GetComponent<PlayerMotor2D>();
            motor.groundMask = 1 << 11;

            CreateNpc("GhostNPC", -0.5f, -3.2f, story, motor, s);
            CreateSceneDoor("Parking_CasinoDoor", s["platform"], new Vector3(-8.2f, -3.2f, 0f),
                "Chapter01_Casino", "按 E 进入赌场后台", "赌场后台");

            var liang = BuildNpc("梁警官", "梁警官", new Vector3(30.2f, -3.2f, 0f));
            BindNpcInteractable(liang, story, motor, "liang", "按 E 和梁警官说话", "crate_opened", "先打开储物箱，再和梁警官说话。");

            CreateCheckpoint("Checkpoint_A", 4f, -3.2f, "cp01", s);
            CreateCheckpoint("Checkpoint_B", 17f, -3.2f, "cp02", s);

            var crate = new GameObject("StorageBox", typeof(SpriteRenderer), typeof(BoxCollider2D), typeof(Interactable));
            crate.transform.position = new Vector3(28f, -2.42f, 0f);
            crate.transform.localScale = Vector3.one * 0.65f;
            var csr = crate.GetComponent<SpriteRenderer>();
            csr.sprite = s["crate"];
            csr.sortingOrder = 4;
            var ccol = crate.GetComponent<BoxCollider2D>();
            ccol.isTrigger = true;
            ccol.size = new Vector2(2.2f, 2.2f);
            var inter = crate.GetComponent<Interactable>();
            inter.prompt = "按 E 查看储物箱";
            inter.requiredFlag = "ghost_talked";
            inter.storyPlayer = story;
            inter.player = motor;
            inter.startNodeId = "start";

            CreateRoomZone("区域_后巷", 12.2f, "后巷 · 23:58", "找到鬼哥的储物箱。");
            CreateRoomZone("区域_仓库外", 22.6f, "仓库外 · 00:06", "找到鬼哥的储物箱。");
            CreateRoomZone("区域_梁警官_停车场", 29.2f, "仓库外 · 00:10", "和梁警官说话。");

            var follow = camGo.AddComponent<CameraFollow2D>();
            follow.target = player.transform;
            follow.minX = -0.2f;
            follow.maxX = 22f;
            follow.fixedY = 1.2f;
        }

        private static void BuildHospitalExploration(GameObject camGo, StoryPlayer story, GameObject playerPrefab, Dictionary<string, Sprite> s)
        {
            CreateGround("Ground_Hospital", 0f, 19.2f, s);
            CreateBoundaryWall("Boundary_Left", -9.55f, -4f, 10f);
            CreateBoundaryWall("Boundary_Right", 9.55f, -4f, 10f);

            var player = (GameObject)PrefabUtility.InstantiatePrefab(playerPrefab);
            player.name = "Player";
            player.transform.position = new Vector3(-6.5f, -3.2f, 0f);
            var motor = player.GetComponent<PlayerMotor2D>();
            motor.groundMask = 1 << 11;

            var qi = BuildNpc("阿七", "阿七", new Vector3(-3.8f, -3.2f, 0f));
            BindNpcInteractable(qi, story, motor, "start", "按 E 和阿七说话", "");

            BuildNpc("红姐", "红姐", new Vector3(0.6f, -3.2f, 0f));

            var liang = BuildNpc("梁警官", "梁警官", new Vector3(5.0f, -3.2f, 0f));
            BindNpcInteractable(liang, story, motor, "liang", "按 E 和梁警官说话", "qi_talked", "先和阿七谈谈。");
            CreateRoomZone("区域_梁警官_医院", 4.2f, "走廊 · 02:40", "和梁警官说话。");

            var follow = camGo.AddComponent<CameraFollow2D>();
            follow.target = player.transform;
            follow.minX = -0.2f;
            follow.maxX = 0.2f;
            follow.fixedY = 1.2f;
        }

        private static void BuildWarehouseExploration(GameObject camGo, StoryPlayer story, GameObject playerPrefab, Dictionary<string, Sprite> s)
        {
            CreateGround("Ground_Warehouse", 0f, 19.2f, s);
            CreateBoundaryWall("Boundary_Left", -9.55f, -4f, 10f);
            CreateBoundaryWall("Boundary_Right", 9.55f, -4f, 10f);

            var player = (GameObject)PrefabUtility.InstantiatePrefab(playerPrefab);
            player.name = "Player";
            player.transform.position = new Vector3(-6.5f, -3.2f, 0f);
            var motor = player.GetComponent<PlayerMotor2D>();
            // 可玩版恢复地面检测；BETA 观感靠机位和 Sprite 尺寸保留。
            motor.groundMask = 1 << 11;

            // 最终场景只保留沈烬和周伯；其他人物全部在上一场布场。
            var zhou = BuildNpc("周伯", "周伯", new Vector3(3.8f, -3.2f, 0f));
            BindNpcInteractable(zhou, story, motor, "start", "按 E 入席", "");

            var follow = camGo.AddComponent<CameraFollow2D>();
            follow.target = player.transform;
            follow.minX = -0.2f;
            follow.maxX = 0.2f;
            follow.fixedY = 1.2f;
        }

        // 序章静态剪影：不挂 Collider、不挂 Animator，只做书房里的人影。
        private static void BuildPrologueActors(Dictionary<string, Sprite> s)
        {
            CreatePrologueActor("序章_沈父", s["father"], new Vector3(-2.3f, -3.2f, 0f),
                new Color(0.55f, 0.5f, 0.45f, 0.96f), 5);
            CreatePrologueActor("序章_少年沈烬", s["young"], new Vector3(-4.8f, -3.2f, 0f),
                new Color(0.8f, 0.76f, 0.68f, 1f), 6);
            CreatePrologueActor("序章_周伯剪影", s["zhou"], new Vector3(4.8f, -3.2f, 0f),
                new Color(0.12f, 0.14f, 0.18f, 0.96f), 4);
            CreatePrologueActor("序章_杀手", s["gang"], new Vector3(6.4f, -3.2f, 0f),
                new Color(0.06f, 0.06f, 0.08f, 0.96f), 4);
        }

        private static GameObject CreatePrologueActor(string name, Sprite sprite, Vector3 position, Color color, int sortingOrder, float rootScale = 1f)
        {
            var root = new GameObject(name);
            root.transform.position = position;
            root.AddComponent<SceneActorMarker>();
            // BETA 观感但可玩：根节点保持 1，只放大 Sprite 并重新对齐脚底。
            root.transform.localScale = Vector3.one;
            var gameVisual = rootScale > 1.01f;
            var visualScale = gameVisual ? 0.204f * rootScale : 0.14f;
            var visualY = gameVisual ? 6f * visualScale : 0.75f;

            var spriteGo = new GameObject("Sprite", typeof(SpriteRenderer));
            spriteGo.transform.SetParent(root.transform, false);
            spriteGo.transform.localScale = Vector3.one * visualScale;
            spriteGo.transform.localPosition = new Vector3(0f, visualY, 0f);
            var sr = spriteGo.GetComponent<SpriteRenderer>();
            sr.sprite = sprite;
            sr.color = color;
            sr.sortingOrder = sortingOrder;
            return root;
        }

        private static void BuildLinkExploration(GameObject camGo, StoryPlayer story, GameObject playerPrefab,
            Dictionary<string, Sprite> s, string nextScene, string location, string objective)
        {
            CreateGround("Ground_Link", 0f, 19.2f, s);
            CreateBoundaryWall("Boundary_Left", -9.55f, -4f, 10f);
            CreateBoundaryWall("Boundary_Right", 9.55f, -4f, 10f);

            var player = (GameObject)PrefabUtility.InstantiatePrefab(playerPrefab);
            player.name = "Player";
            player.transform.position = new Vector3(-6.5f, -3.2f, 0f);
            var motor = player.GetComponent<PlayerMotor2D>();
            motor.groundMask = 1 << 11;

            CreateSceneDoor("Link_Exit", s["platform"], new Vector3(8.4f, -3.2f, 0f),
                nextScene, "按 E 继续", "继续前进", nextScene);
            CreateRoomZone("区域_过渡", 0f, location, objective);

            var follow = camGo.AddComponent<CameraFollow2D>();
            follow.target = player.transform;
            follow.minX = -0.2f;
            follow.maxX = 0.2f;
            follow.fixedY = 1.2f;
        }

        // 布场：所有非周伯角色集中在这里；最后一场只剩沈烬/周伯。
        private static void BuildStrongholdExploration(GameObject camGo, StoryPlayer story, GameObject playerPrefab, Dictionary<string, Sprite> s)
        {
            CreateGround("Ground_Stronghold", 0f, 19.2f, s);
            CreateBoundaryWall("Boundary_Left", -9.55f, -4f, 10f);
            CreateBoundaryWall("Boundary_Right", 9.55f, -4f, 10f);

            var player = (GameObject)PrefabUtility.InstantiatePrefab(playerPrefab);
            player.name = "Player";
            player.transform.position = new Vector3(-6.5f, -3.2f, 0f);
            var motor = player.GetComponent<PlayerMotor2D>();
            motor.groundMask = 1 << 11;

            var liang = BuildNpc("梁警官", "梁警官", new Vector3(-3.8f, -3.2f, 0f));
            BindNpcInteractable(liang, story, motor, "liang_pre", "按 E 把证据交给梁警官", "");

            CreatePrologueActor("NPC_鬼哥", s["gui"], new Vector3(-8.2f, -3.2f, 0f),
                new Color(0.7f, 0.66f, 0.6f, 0.95f), 4, 2.0f);
            CreatePrologueActor("帮派龙套", s["gang"], new Vector3(6.8f, -3.2f, 0f),
                new Color(0.55f, 0.5f, 0.45f, 0.95f), 4, 2.0f);
            var qi = CreatePrologueActor("NPC_阿七", s["qi"], new Vector3(-1.2f, -3.2f, 0f),
                new Color(0.85f, 0.8f, 0.72f, 1f), 4, 2.0f);
            var hong = CreatePrologueActor("NPC_红姐", s["hong"], new Vector3(1.2f, -3.2f, 0f),
                new Color(0.9f, 0.72f, 0.7f, 1f), 4, 2.0f);
            var castGo = new GameObject("Chapter03_Cast");
            var cast = castGo.AddComponent<Chapter03Cast>();
            cast.qi = qi;
            cast.hong = hong;

            CreateRoomZone("区域_布场", -2f, "和胜联 · 旧唐楼外", "把证据交给梁警官。");

            var follow = camGo.AddComponent<CameraFollow2D>();
            follow.target = player.transform;
            follow.minX = -0.2f;
            follow.maxX = 0.2f;
            follow.fixedY = 1.2f;
        }

        private static void BuildCasinoExploration(GameObject camGo, StoryPlayer story, GameObject playerPrefab, Dictionary<string, Sprite> s)
        {
            CreateGround("Ground_Casino", 0f, 19.2f, s);
            CreateBoundaryWall("Boundary_Left", -9.55f, -4f, 10f);
            CreateBoundaryWall("Boundary_Right", 9.55f, -4f, 10f);

            var player = (GameObject)PrefabUtility.InstantiatePrefab(playerPrefab);
            player.name = "Player";
            player.transform.position = new Vector3(-6.5f, -3.2f, 0f);
            var motor = player.GetComponent<PlayerMotor2D>();
            motor.groundMask = 1 << 11;

            var zhou = BuildNpc("周伯", "周伯", new Vector3(2.0f, -3.2f, 0f));
            BindNpcInteractable(zhou, story, motor, "zhou", "按 E 和周伯说话", "");
            CreatePrologueActor("赌场_龙套", s["gang"], new Vector3(4.6f, -3.2f, 0f),
                new Color(0.75f, 0.7f, 0.62f, 0.9f), 4, 2.0f);

            // 背景已经画了完整桌面道具，不再叠加独立筹码/骰子/酒杯，避免层叠杂乱。
            CreateEvidencePickup("赌场_收条", s["papers"], new Vector3(-3.8f, -2.6f, 0f),
                story, motor, "receipt", "按 E 拿起收条");
            CreateSceneDoor("Casino_Exit", s["platform"], new Vector3(8.4f, -3.2f, 0f),
                "Chapter01_Parking", "按 E 回到停车场", "后台出口");

            var follow = camGo.AddComponent<CameraFollow2D>();
            follow.target = player.transform;
            follow.minX = -0.2f;
            follow.maxX = 0.2f;
            follow.fixedY = 1.2f;
        }

        private static void CreateEvidencePickup(string name, Sprite sprite, Vector3 position,
            StoryPlayer story, PlayerMotor2D player, string nodeId, string prompt)
        {
            var root = new GameObject(name, typeof(BoxCollider2D), typeof(Interactable));
            root.transform.position = position;
            var col = root.GetComponent<BoxCollider2D>();
            col.isTrigger = true;
            col.size = new Vector2(1.4f, 1.6f);
            col.offset = new Vector2(0f, 0.6f);
            var spriteGo = new GameObject("Sprite", typeof(SpriteRenderer));
            spriteGo.transform.SetParent(root.transform, false);
            spriteGo.transform.localScale = Vector3.one * 0.35f;
            spriteGo.transform.localPosition = new Vector3(0f, 0.35f, 0f);
            var sr = spriteGo.GetComponent<SpriteRenderer>();
            sr.sprite = sprite;
            sr.sortingOrder = 4;
            var inter = root.GetComponent<Interactable>();
            inter.startNodeId = nodeId;
            inter.prompt = prompt;
            inter.storyPlayer = story;
            inter.player = player;
        }

        private static void CreateSceneDoor(string name, Sprite sprite, Vector3 position,
            string targetScene, string prompt, string label, string targetChapter = "")
        {
            var root = new GameObject(name, typeof(BoxCollider2D), typeof(SceneDoor));
            root.transform.position = position;
            var col = root.GetComponent<BoxCollider2D>();
            col.isTrigger = true;
            col.size = new Vector2(1.6f, 2.2f);
            col.offset = new Vector2(0f, 1.1f);

            var spriteGo = new GameObject("Sprite", typeof(SpriteRenderer));
            spriteGo.transform.SetParent(root.transform, false);
            spriteGo.transform.localScale = new Vector3(0.08f, 2.0f, 1f);
            spriteGo.transform.localPosition = new Vector3(0f, 1.0f, 0f);
            var sr = spriteGo.GetComponent<SpriteRenderer>();
            sr.sprite = sprite;
            sr.color = new Color(0.02f, 0.025f, 0.03f, 0.92f);
            sr.sortingOrder = 3;

            var door = root.GetComponent<SceneDoor>();
            door.targetScene = targetScene;
            door.targetChapter = targetChapter;
            door.prompt = prompt;

            var nameLabel = root.AddComponent<NpcNameLabel>();
            nameLabel.displayName = label;
            nameLabel.height = 2.3f;
            nameLabel.fontSize = 3f;
            nameLabel.labelScale = 0.06f;
        }

        private static void BuildNpcs(string chapterId, Dictionary<string, Sprite> s)
        {
            if (chapterId == "Chapter02_Hospital")
            {
                BuildNpc("阿七", "阿七", new Vector3(-3.8f, -1.35f, 0f));
                BuildNpc("红姐", "红姐", new Vector3(0.6f, -1.35f, 0f));
                BuildNpc("梁警官", "梁警官", new Vector3(4.8f, -1.35f, 0f));
            }
            else if (chapterId == "Chapter03_Warehouse")
            {
                BuildNpc("梁警官", "梁警官", new Vector3(-3.8f, -1.25f, 0f));
                BuildNpc("周伯", "周伯", new Vector3(3.8f, -1.25f, 0f));
            }
        }

        private static GameObject BuildNpc(string name, string character, Vector3 position)
        {
            var root = new GameObject("NPC_" + name);
            root.transform.position = position;
            // BETA 观感但可玩：只放大 Sprite，不缩放根节点/Collider。
            root.transform.localScale = Vector3.one;

            var spriteGo = new GameObject("Sprite", typeof(SpriteRenderer), typeof(Animator));
            spriteGo.transform.SetParent(root.transform, false);
            // 2 倍 BETA 观感；只放大 Sprite，2.448 是半高，脚底仍落在 NPC 根节点。
            spriteGo.transform.localScale = Vector3.one * 0.408f;
            spriteGo.transform.localPosition = new Vector3(0f, 2.448f, 0f);

            var sr = spriteGo.GetComponent<SpriteRenderer>();
            sr.sortingOrder = 4;
            var idlePath = "Assets/Game/Animation/" + character + "/待机/" + character + "_待机_01.png";
            sr.sprite = AssetDatabase.LoadAssetAtPath<Sprite>(idlePath);

            var animator = spriteGo.GetComponent<Animator>();
            var controllerPath = "Assets/Game/Animation/" + character + "/" + character + "_Idle.controller";
            animator.runtimeAnimatorController = AssetDatabase.LoadAssetAtPath<RuntimeAnimatorController>(controllerPath);
            animator.applyRootMotion = false;
            if (animator.runtimeAnimatorController == null)
                Debug.LogWarning("[Embers] NPC 缺少 Idle Controller: " + controllerPath);

            var label = root.AddComponent<NpcNameLabel>();
            label.displayName = name;
            return root;
        }

        private static void BindNpcInteractable(GameObject npc, StoryPlayer story, PlayerMotor2D player,
            string nodeId, string prompt, string requiredFlag, string requiredFlagHint = "先和鬼哥谈谈。")
        {
            if (npc == null) return;
            var col = npc.AddComponent<BoxCollider2D>();
            col.isTrigger = true;
            col.size = new Vector2(1.8f, 2.4f);
            col.offset = new Vector2(0f, 1.1f);
            var inter = npc.AddComponent<Interactable>();
            inter.startNodeId = nodeId;
            inter.prompt = prompt;
            inter.requiredFlag = requiredFlag;
            inter.requiredFlagHint = requiredFlagHint;
            inter.storyPlayer = story;
            inter.player = player;
        }

        private static void CreateGround(string name, float x, float width, Dictionary<string, Sprite> s)
        {
            var ground = new GameObject(name, typeof(SpriteRenderer), typeof(BoxCollider2D));
            ground.layer = 11;
            ground.transform.position = new Vector3(x, -3.7f, 0f);
            ground.transform.localScale = new Vector3(width / 5.12f, 1f, 1f);
            var sr = ground.GetComponent<SpriteRenderer>();
            sr.sprite = s["platform"];
            // 背景本身有停车场地面：平台只保留 Collider，不显示。
            sr.color = new Color(1f, 1f, 1f, 0f);
            sr.sortingOrder = 2;
            var col = ground.GetComponent<BoxCollider2D>();
            col.size = new Vector2(5.12f, 0.96f);
        }

        private static void CreateBoundaryWall(string name, float x, float bottom, float height)
        {
            var go = new GameObject(name, typeof(BoxCollider2D));
            go.transform.position = new Vector3(x, bottom + height * 0.5f, 0f);
            var col = go.GetComponent<BoxCollider2D>();
            col.size = new Vector2(0.4f, height);
            col.isTrigger = false;
        }

        private static void CreatePit(string name, float x, float width, Dictionary<string, Sprite> s)
        {
            var pit = new GameObject(name, typeof(SpriteRenderer));
            pit.transform.position = new Vector3(x, -5.5f, 0f);
            pit.transform.localScale = new Vector3(width / 1.28f, 4f / 1.28f, 1f);
            var sr = pit.GetComponent<SpriteRenderer>();
            sr.sprite = s["pit"];
            sr.color = new Color(0f, 0f, 0f, 0.96f);
            sr.sortingOrder = 1;
        }

        private static void CreateDeathZone(string name, float x, float y, float width, float height)
        {
            var go = new GameObject(name, typeof(BoxCollider2D), typeof(DeathZone));
            go.transform.position = new Vector3(x, y, 0f);
            var col = go.GetComponent<BoxCollider2D>();
            col.isTrigger = true;
            col.size = new Vector2(width, height);
        }

        private static void CreateNpc(string name, float x, float groundY, StoryPlayer story, PlayerMotor2D player, Dictionary<string, Sprite> s)
        {
            var root = new GameObject(name, typeof(BoxCollider2D), typeof(Interactable));
            root.transform.position = new Vector3(x, groundY, 0f);
            root.transform.localScale = Vector3.one;
            var col = root.GetComponent<BoxCollider2D>();
            col.isTrigger = true;
            col.size = new Vector2(1.8f, 2.4f);
            col.offset = new Vector2(0f, 1.1f);

            var spriteGo = new GameObject("Sprite", typeof(SpriteRenderer));
            spriteGo.transform.SetParent(root.transform, false);
            spriteGo.transform.localPosition = new Vector3(0f, 2.448f, 0f);
            spriteGo.transform.localScale = Vector3.one * 0.408f;
            var sr = spriteGo.GetComponent<SpriteRenderer>();
            sr.sprite = s["gui"];
            sr.flipX = true;
            sr.sortingOrder = 5;

            var inter = root.GetComponent<Interactable>();
            inter.prompt = "按 E 和鬼哥说话";
            inter.startNodeId = "npc_ghost";
            inter.storyPlayer = story;
            inter.player = player;

            var label = root.AddComponent<NpcNameLabel>();
            label.displayName = "鬼哥";
        }

        private static void CreateCheckpoint(string name, float x, float groundY, string id, Dictionary<string, Sprite> s)
        {
            var go = new GameObject(name, typeof(SpriteRenderer), typeof(BoxCollider2D), typeof(Checkpoint));
            go.transform.position = new Vector3(x, groundY + 0.88f, 0f);
            go.transform.localScale = Vector3.one * 0.9f;
            var sr = go.GetComponent<SpriteRenderer>();
            sr.sprite = s["checkpoint"];
            sr.sortingOrder = 3;
            var col = go.GetComponent<BoxCollider2D>();
            col.isTrigger = true;
            col.size = new Vector2(1.8f, 2.2f);

            var respawn = new GameObject("RespawnPoint");
            respawn.transform.SetParent(go.transform, false);
            respawn.transform.localPosition = new Vector3(0f, -0.88f / 0.9f, 0f);

            var cp = go.GetComponent<Checkpoint>();
            cp.id = id;
            cp.respawnPoint = respawn.transform;
            cp.lamp = sr;
        }

        private static void CreateRoomZone(string name, float x, string location, string objective)
        {
            var go = new GameObject(name, typeof(BoxCollider2D), typeof(RoomZone));
            go.transform.position = new Vector3(x, 0f, 0f);
            var col = go.GetComponent<BoxCollider2D>();
            col.isTrigger = true;
            col.size = new Vector2(2f, 10f);
            var zone = go.GetComponent<RoomZone>();
            zone.location = location;
            zone.objective = objective;
        }
        private static void ConfigureBuildSettings()
        {
            var list = new List<EditorBuildSettingsScene>
            {
                new EditorBuildSettingsScene(Scenes + "/Boot.unity", true),
                new EditorBuildSettingsScene(Scenes + "/Prologue.unity", true),
                new EditorBuildSettingsScene(Scenes + "/Chapter01_Parking.unity", true),
                new EditorBuildSettingsScene(Scenes + "/Chapter01_Casino.unity", true),
                new EditorBuildSettingsScene(Scenes + "/Chapter02_Shop.unity", true),
                new EditorBuildSettingsScene(Scenes + "/Chapter02_Storehouse.unity", true),
                new EditorBuildSettingsScene(Scenes + "/Chapter02_Hospital.unity", true),
                new EditorBuildSettingsScene(Scenes + "/Chapter02_Stronghold.unity", true),
                new EditorBuildSettingsScene(Scenes + "/Chapter03_Warehouse.unity", true),
                new EditorBuildSettingsScene(Scenes + "/Ending.unity", true),
            };
            EditorBuildSettings.scenes = list.ToArray();
        }

        private static T LoadOrCreate<T>(string path) where T : ScriptableObject
        {
            var asset = AssetDatabase.LoadAssetAtPath<T>(path);
            if (asset != null) return asset;
            var dir = Path.GetDirectoryName(path);
            if (!string.IsNullOrEmpty(dir) && !Directory.Exists(dir)) Directory.CreateDirectory(dir);
            asset = ScriptableObject.CreateInstance<T>();
            AssetDatabase.CreateAsset(asset, path);
            return asset;
        }
    }
}

















