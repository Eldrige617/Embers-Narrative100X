// ============================================================
// 《余烬》EMBERS · Unity 2D 叙事原型
// 文件：SceneFlow.cs
// 职责：场景名映射与黑屏转场：异步加载、淡出、淡入。
// 说明：挂在 GameManager 上；所有章节/标题/结局切换都应走这里。
// ============================================================
using System.Collections;
using Embers.UI;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace Embers.Core
{
    public static class SceneNames
    {
        public const string Boot = "Boot";
        public const string Prologue = "Prologue";
        public const string Chapter01 = "Chapter01_Parking";
        public const string Chapter01Casino = "Chapter01_Casino";
        public const string Chapter02Shop = "Chapter02_Shop";
        public const string Chapter02Storehouse = "Chapter02_Storehouse";
        public const string Chapter02 = "Chapter02_Hospital";
        public const string Chapter02Stronghold = "Chapter02_Stronghold";
        public const string Chapter03 = "Chapter03_Warehouse";
        public const string Ending = "Ending";

        public static string ForChapter(string chapterId)
        {
            switch (chapterId)
            {
                case "Prologue": return Prologue;
                case "Chapter01_Parking": return Chapter01;
                case "Chapter01_Casino": return Chapter01Casino;
                case "Chapter02_Shop": return Chapter02Shop;
                case "Chapter02_Storehouse": return Chapter02Storehouse;
                case "Chapter02_Hospital": return Chapter02;
                case "Chapter02_Stronghold": return Chapter02Stronghold;
                case "Chapter03_Warehouse": return Chapter03;
                case "Ending": return Ending;
                default: return Boot;
            }
        }

        public static string NextChapter(string chapterId)
        {
            switch (chapterId)
            {
                case "Prologue": return Chapter01;
                case "Chapter01_Parking": return Chapter02Shop;
                case "Chapter02_Shop": return Chapter02Storehouse;
                case "Chapter02_Storehouse": return Chapter02;
                case "Chapter02_Hospital": return Chapter02Stronghold;
                case "Chapter02_Stronghold": return Chapter03;
                case "Chapter03_Warehouse": return Ending;
                default: return Boot;
            }
        }
    }

    public class SceneFlow : MonoBehaviour
    {
        [Header("Black Fade")]
        // 关闭后变硬切；一般保持 true。
        public bool useFade = true;
        // 淡出时长：黑屏完全盖住旧场景所需时间。
        public float fadeOutDuration = 0.35f;
        // 淡入时长：新场景从黑屏里显现所需时间。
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

        // 章节 ID → 场景名；外部一般只调这三个入口。
        public void LoadChapter(string chapterId)
        {
            Load(SceneNames.ForChapter(chapterId));
        }

        // 回标题：也会走黑屏转场，避免 Ending/暂停界面硬切。
        public void LoadTitle()
        {
            Load(SceneNames.Boot);
        }

        // 进结局场景；具体 A/B1/B2 由 EndingController 读 flag。
        public void LoadEnding()
        {
            Load(SceneNames.Ending);
        }

        // 统一入口：同场景直接刷新 UI，不同场景启动转场协程。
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

        // 转场协程：淡出 → 异步加载到 90% → 激活 → 等一帧 → 淡入。
        private IEnumerator LoadRoutine(string sceneName)
        {
            loading = true;
            IsTransitioning = true;
            Time.timeScale = 1f;

            var fader = UIRoot.Instance != null ? UIRoot.Instance.Fader : null;
            if (ShouldFade && fader != null) yield return fader.FadeOut(FadeOutTime);

            // 异步加载目标场景；创建后先关闭自动激活，避免玩家看到半成品。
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

            // 新场景里 UIRoot 还是同一份，直接用它自己的 Fader 淡入。

            var currentFader = UIRoot.Instance != null ? UIRoot.Instance.Fader : null;
            if (ShouldFade && currentFader != null) yield return currentFader.FadeIn(FadeInTime);

            loading = false;
            IsTransitioning = false;
        }
    }
}
