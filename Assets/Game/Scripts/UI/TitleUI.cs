// ============================================================
// 《余烬》EMBERS · Unity 2D 叙事原型
// 文件：TitleUI.cs
// 职责：标题菜单：开始新游戏、继续、退出。
// 说明：按钮只负责改状态/发起转场，实际场景加载由 SceneFlow 处理。
// ============================================================
using Embers.Core;
using UnityEngine;
using UnityEngine.UI;

namespace Embers.UI
{
    public class TitleUI : MonoBehaviour
    {
        // 标题菜单三个按钮。
        private Button newGameButton;
        private Button continueButton;
        private Button quitButton;

        // Awake：绑定按钮点击事件。
        private void Awake()
        {
            newGameButton = FindButton("NewGameButton");
            continueButton = FindButton("ContinueButton");
            quitButton = FindButton("QuitButton");

            if (newGameButton != null) newGameButton.onClick.AddListener(NewGame);
            if (continueButton != null) continueButton.onClick.AddListener(ContinueGame);
            if (quitButton != null) quitButton.onClick.AddListener(Quit);
        }

        // 每次显示标题时刷新“继续”是否可点。
        private void OnEnable()
        {
            Refresh();
        }

        private Button FindButton(string name)
        {
            var t = transform.Find(name);
            return t != null ? t.GetComponent<Button>() : null;
        }

        // 有存档才允许继续。
        public void Refresh()
        {
            if (continueButton != null) continueButton.interactable = SaveSystem.HasSave;
        }

        // 新游戏：重置状态，交给 SceneFlow 转场到第一章。
        public void NewGame()
        {
            if (UIRoot.Instance != null) UIRoot.Instance.PlayClick();
            if (GameManager.Instance == null) return;
            GameManager.Instance.NewGame();
            if (SceneFlow.Instance != null) SceneFlow.Instance.LoadChapter(SceneNames.Chapter01);
        }

        // 继续：恢复存档，按 currentChapter 转场。
        public void ContinueGame()
        {
            if (UIRoot.Instance != null) UIRoot.Instance.PlayClick();
            if (GameManager.Instance == null) return;
            GameManager.Instance.ContinueGame();
            if (SceneFlow.Instance != null) SceneFlow.Instance.LoadChapter(GameManager.Instance.State.currentChapter);
        }

        // 退出：编辑器停止 Play，打包后退应用。
        public void Quit()
        {
            if (UIRoot.Instance != null) UIRoot.Instance.PlayClick();
#if UNITY_EDITOR
            UnityEditor.EditorApplication.isPlaying = false;
#else
            Application.Quit();
#endif
        }
    }
}
