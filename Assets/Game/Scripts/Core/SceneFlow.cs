using Embers.UI;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace Embers.Core
{
    public static class SceneNames
    {
        public const string Boot = "Boot";
        public const string Chapter01 = "Chapter01_Parking";
        public const string Chapter02 = "Chapter02_Hospital";
        public const string Chapter03 = "Chapter03_Warehouse";
        public const string Ending = "Ending";

        public static string ForChapter(string chapterId)
        {
            switch (chapterId)
            {
                case "Chapter01_Parking": return Chapter01;
                case "Chapter02_Hospital": return Chapter02;
                case "Chapter03_Warehouse": return Chapter03;
                case "Ending": return Ending;
                default: return Boot;
            }
        }

        public static string NextChapter(string chapterId)
        {
            switch (chapterId)
            {
                case "Chapter01_Parking": return Chapter02;
                case "Chapter02_Hospital": return Chapter03;
                case "Chapter03_Warehouse": return Ending;
                default: return Boot;
            }
        }
    }

    public class SceneFlow : MonoBehaviour
    {
        /// <summary>
        /// 始终从持久化的 GameManager 上取，避免重复场景实例在 Awake 顺序不确定时抢占单例。
        /// </summary>
        public static SceneFlow Instance
        {
            get
            {
                if (GameManager.Instance == null) return null;
                return GameManager.Instance.GetComponent<SceneFlow>();
            }
        }

        public void LoadChapter(string chapterId)
        {
            var scene = SceneNames.ForChapter(chapterId);
            Load(scene);
        }

        public void LoadTitle()
        {
            Load(SceneNames.Boot);
        }

        public void LoadEnding()
        {
            Load(SceneNames.Ending);
        }

        public void Load(string sceneName)
        {
            if (string.IsNullOrEmpty(sceneName)) return;
            if (SceneManager.GetActiveScene().name == sceneName)
            {
                if (UIRoot.Instance != null) UIRoot.Instance.ShowGame();
                return;
            }
            Time.timeScale = 1f;
            SceneManager.LoadScene(sceneName);
        }
    }
}
