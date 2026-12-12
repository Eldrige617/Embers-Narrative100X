// ============================================================
// 《余烬》EMBERS · Unity 2D 叙事原型
// 文件：ArtPackImporter.cs
// 职责：把新导入的美术素材统一设为 Sprite，并生成 .meta。
// 说明：只处理新增文件；已存在的 bg_*/char_*/face_* 保留原 GUID 与导入设置。
// ============================================================
using System.IO;
using UnityEditor;
using UnityEngine;

namespace Embers.EditorTools
{
    public static class ArtPackImporter
    {
        private static readonly string[] NewSprites =
        {
            "Assets/Game/Art/Backgrounds/bg_casino.png",
            "Assets/Game/Art/Backgrounds/bg_stronghold.png",
            "Assets/Game/Art/Backgrounds/bg_hostile_warehouse.png",
            "Assets/Game/Art/Characters/char_gang.png",
            "Assets/Game/Art/Characters/char_gui_portrait.png",
            "Assets/Game/Art/Characters/char_shen_2d.png",
            "Assets/Game/Art/Characters/face_blank.png"
        };

        [MenuItem("Embers/6. Configure Art Pack Sprites", priority = 50)]
        public static void Configure()
        {
            AssetDatabase.StartAssetEditing();
            foreach (var path in NewSprites)
            {
                if (!File.Exists(path)) continue;
                var importer = AssetImporter.GetAtPath(path) as TextureImporter;
                if (importer == null) continue;
                importer.textureType = TextureImporterType.Sprite;
                importer.spriteImportMode = SpriteImportMode.Single;
                importer.spritePixelsPerUnit = 100f;
                importer.maxTextureSize = 2048;
                importer.mipmapEnabled = false;
                importer.alphaIsTransparency = true;
                importer.SaveAndReimport();
                Debug.Log("[Embers] 美术素材已设为 Sprite: " + path);
            }
            AssetDatabase.StopAssetEditing();
            AssetDatabase.Refresh();

            if (Application.isBatchMode) EditorApplication.Exit(0);
        }
    }
}
