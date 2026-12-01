using Embers.Core;
using UnityEngine;
using UnityEngine.UI;

namespace Embers.UI
{
    public class TitleUI : MonoBehaviour
    {
        private Button newGameButton;
        private Button continueButton;
        private Button quitButton;

        private void Awake()
        {
            newGameButton = FindButton("NewGameButton");
            continueButton = FindButton("ContinueButton");
            quitButton = FindButton("QuitButton");

            if (newGameButton != null) newGameButton.onClick.AddListener(NewGame);
            if (continueButton != null) continueButton.onClick.AddListener(ContinueGame);
            if (quitButton != null) quitButton.onClick.AddListener(Quit);
        }

        private void OnEnable()
        {
            Refresh();
        }

        private Button FindButton(string name)
        {
            var t = transform.Find(name);
            return t != null ? t.GetComponent<Button>() : null;
        }

        public void Refresh()
        {
            if (continueButton != null) continueButton.interactable = SaveSystem.HasSave;
        }

        public void NewGame()
        {
            if (UIRoot.Instance != null) UIRoot.Instance.PlayClick();
            if (GameManager.Instance == null) return;
            GameManager.Instance.NewGame();
            if (UIRoot.Instance != null) UIRoot.Instance.ShowGame();
            if (SceneFlow.Instance != null) SceneFlow.Instance.LoadChapter(SceneNames.Chapter01);
        }

        public void ContinueGame()
        {
            if (UIRoot.Instance != null) UIRoot.Instance.PlayClick();
            if (GameManager.Instance == null) return;
            GameManager.Instance.ContinueGame();
            if (UIRoot.Instance != null) UIRoot.Instance.ShowGame();
            if (SceneFlow.Instance != null) SceneFlow.Instance.LoadChapter(GameManager.Instance.State.currentChapter);
        }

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
