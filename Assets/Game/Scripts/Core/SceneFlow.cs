using System.Collections;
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
        [Header("Black Fade")]
        public bool useFade = true;
        public float fadeOutDuration = 0.35f;
        public float fadeInDuration = 0.5f;

        // 兼容旧 Prefab：字段是后来加的，旧序列化数据里可能全是 0。
        private bool ShouldFade
        {
            get { return useFade || (fadeOutDuration <= 0f && fadeInDuration <= 0f); }
        }

        private float FadeOutTime { get { return fadeOutDuration > 0f ? fadeOutDuration : 0.35f; } }
        private float FadeInTime { get { return fadeInDuration > 0f ? fadeInDuration : 0.5f; } }

        /// <summary>转场期间 UIRoot 不要提前清掉黑屏，否则会闪一下新场景。</summary>
        public static bool IsTransitioning { get; private set; }

        private bool loading;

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
            Load(SceneNames.ForChapter(chapterId));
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
            if (string.IsNullOrEmpty(sceneName) || loading) return;

            if (SceneManager.GetActiveScene().name == sceneName)
            {
                if (UIRoot.Instance != null) UIRoot.Instance.ShowGame();
                return;
            }

            StartCoroutine(LoadRoutine(sceneName));
        }

        private IEnumerator LoadRoutine(string sceneName)
        {
            loading = true;
            IsTransitioning = true;
            Time.timeScale = 1f;

            var fader = UIRoot.Instance != null ? UIRoot.Instance.Fader : null;
            if (ShouldFade && fader != null) yield return fader.FadeOut(FadeOutTime);

            var async = SceneManager.LoadSceneAsync(sceneName);
            if (async == null)
            {
                Debug.LogError("[Embers] 场景加载失败: " + sceneName);
                if (ShouldFade && fader != null) yield return fader.FadeIn(FadeInTime);
                loading = false;
                IsTransitioning = false;
                yield break;
            }

            // 黑屏期间先把场景加载到 90%，再允许激活，避免看到半成品场景。
            async.allowSceneActivation = false;
            while (async.progress < 0.9f) yield return null;
            async.allowSceneActivation = true;
            while (!async.isDone) yield return null;

            // 等新场景的 Awake/Start 跑完、HUD 绑定完成，再淡入。
            yield return null;

            var currentFader = UIRoot.Instance != null ? UIRoot.Instance.Fader : null;
            if (ShouldFade && currentFader != null) yield return currentFader.FadeIn(FadeInTime);

            loading = false;
            IsTransitioning = false;
        }
    }
}
