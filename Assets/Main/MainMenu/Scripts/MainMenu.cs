using Hackathon.Intro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

namespace Hackathon.Menu
{
    public sealed class MainMenu : MonoBehaviour
    {
        [SerializeField] Button play, credits, quit, back;
        [SerializeField] CanvasGroup actions;
        [SerializeField] GameObject overlay, authors;
        [SerializeField] LevelSelection selection;
        [Header("Menu audio")]
        [SerializeField] MusicVolumeControl musicControl;
        [SerializeField] AudioClip theme, confirmSound, selectSound, backSound;
        [SerializeField, Range(0, 1)] float buttonVolume = .55f;

        Button opener;
        NarrationDropdown voices;
        AudioSource music, buttons;
        bool startingStory;

        void Awake()
        {
            music = GameSettings.CreateSource(gameObject, isMusic: true);
            music.clip = theme;
            music.loop = true;
            musicControl.Initialize();
            buttons = GameSettings.CreateSource(gameObject);
            buttons.volume = buttonVolume;

            Button firstLevel = selection.Initialize(StartStory);
            voices = NarrationDropdown.Create(selection.transform, firstLevel);
            voices.SetValueWithoutNotify(NarrationSettings.Selected);
            voices.onValueChanged.AddListener(index =>
            {
                NarrationSettings.Selected = index;
                Click(selectSound);
            });

            play.onClick.AddListener(() => Open(play));
            credits.onClick.AddListener(() => Open(credits));
            quit.onClick.AddListener(Quit);
            back.onClick.AddListener(Close);
        }

        void StartStory(int index)
        {
            if (startingStory || !selection.isActiveAndEnabled || !selection.TrySelect(index)) return;
            startingStory = true;
            voices.interactable = back.interactable = false;
            Click(selectSound);
            IrisTransition.CloseFromMenu(playIntro: index == 0);
        }

        void Start()
        {
            GameSettings.ApplyAudio();
            play.Select();
            if (theme) music.Play();
        }

        void Click(AudioClip clip)
        {
            if (clip) buttons.PlayOneShot(clip);
        }

        void Update()
        {
            if (overlay.activeSelf && Keyboard.current?.escapeKey.wasPressedThisFrame == true &&
                !voices.ConsumeEscape()) Close();
        }

        void Open(Button source)
        {
            Click(source == play ? confirmSound : selectSound);
            opener = source;
            actions.interactable = actions.blocksRaycasts = false;
            musicControl.gameObject.SetActive(false);
            bool showLevels = source == play;
            var window = (RectTransform)selection.transform.parent;
            window.SetSizeWithCurrentAnchors(RectTransform.Axis.Vertical, showLevels ? 1000f : 724f);
            selection.gameObject.SetActive(showLevels);
            authors.SetActive(!showLevels);
            if (showLevels) selection.Refresh();
            overlay.SetActive(true);
            back.Select();
        }

        void Close()
        {
            if (startingStory) return;
            Click(backSound);
            overlay.SetActive(false);
            actions.interactable = actions.blocksRaycasts = true;
            musicControl.gameObject.SetActive(true);
            opener.Select();
        }

        void Quit()
        {
            actions.interactable = false;
            StartCoroutine(FinishQuit());
        }

        System.Collections.IEnumerator FinishQuit()
        {
            Click(selectSound);
            // Give the wooden attack time to sound, even when the game is paused.
            if (selectSound) yield return new WaitForSecondsRealtime(.18f);
#if UNITY_EDITOR
            UnityEditor.EditorApplication.isPlaying = false;
#else
            Application.Quit();
#endif
        }
    }
}
