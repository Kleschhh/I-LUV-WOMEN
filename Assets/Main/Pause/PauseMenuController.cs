using Hackathon.Intro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace Puzzle1
{
    // Handle Escape before gameplay polls WASD or the mouse.
    [DefaultExecutionOrder(-200)]
    public sealed class PauseMenuController : MonoBehaviour
    {
        [SerializeField] GameObject overlay, pausePanel;
        [SerializeField] SettingsMenuController settings;
        [SerializeField] Button resume, options, exit, back;

        GameObject previousSelection;
        bool leaving;
        static int resumeFrame = -1;

        // A click that closes the overlay must not also plant a carrot on the board.
        static bool Busy => Puzzle1Manager.Rewinding || IrisTransition.EnteringGame;
        public static bool BlocksInput => Busy || Time.timeScale == 0f || Time.frameCount == resumeFrame;

        void Awake()
        {
            resumeFrame = -1;
            resume.onClick.AddListener(Resume);
            options.onClick.AddListener(OpenSettings);
            back.onClick.AddListener(ShowPause);
            exit.onClick.AddListener(ReturnToMenu);
        }

        void Update()
        {
            if (leaving || Busy || Keyboard.current?.escapeKey.wasPressedThisFrame != true) return;
            if (!overlay.activeSelf)
            {
                previousSelection = EventSystem.current.currentSelectedGameObject;
                Time.timeScale = 0f;
                Puzzle1Manager.@this?.RefreshPointer();
                overlay.SetActive(true);
                ShowPause();
            }
            else if (settings.gameObject.activeSelf) ShowPause();
            else Resume();
        }

        void ShowPause()
        {
            settings.gameObject.SetActive(false);
            pausePanel.SetActive(true);
            EventSystem.current.SetSelectedGameObject(null);
        }

        void OpenSettings()
        {
            pausePanel.SetActive(false);
            settings.gameObject.SetActive(true);
            settings.Focus();
        }

        void Resume()
        {
            overlay.SetActive(false);
            Time.timeScale = 1f;
            resumeFrame = Time.frameCount;
            Puzzle1Manager.@this?.RefreshPointer();
            EventSystem.current.SetSelectedGameObject(
                previousSelection && previousSelection.activeInHierarchy ? previousSelection : null);
        }

        void ReturnToMenu()
        {
            if (leaving) return;
            leaving = true;
            Time.timeScale = 1f;
            resumeFrame = Time.frameCount;
            PlayerPrefs.Save();
            SceneManager.LoadScene("MainMenu");
        }

        void OnDisable()
        {
            if (!overlay || !overlay.activeSelf) return;
            Time.timeScale = 1f;
            overlay.SetActive(false);
        }
    }
}
