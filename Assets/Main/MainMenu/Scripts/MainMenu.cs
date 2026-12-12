using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace Hackathon.Menu
{
    public sealed class MainMenu : MonoBehaviour
    {
        [SerializeField] Button play, credits, quit, back, firstLevel;
        [SerializeField] CanvasGroup actions;
        [SerializeField] GameObject overlay, levels, authors;
        [Header("Menu audio")]
        [SerializeField] MusicVolumeControl musicControl;
        [SerializeField] AudioClip theme, confirmSound, selectSound, backSound;
        [SerializeField, Range(0, 1)] float musicVolume = .52f;
        [SerializeField, Range(0, 1)] float buttonVolume = .55f;

        Button opener;
        AudioSource music, buttons;

        void Awake()
        {
            foreach (var preview in levels.GetComponentsInChildren<RawImage>(true))
                preview.enabled = preview.texture != null;

            music = gameObject.AddComponent<AudioSource>();
            music.clip = theme;
            music.loop = true;
            musicControl.Initialize(music, musicVolume);
            buttons = gameObject.AddComponent<AudioSource>();
            buttons.volume = buttonVolume;

            play.onClick.AddListener(() => Open(levels, play));
            credits.onClick.AddListener(() => Open(authors, credits));
            quit.onClick.AddListener(Quit);
            back.onClick.AddListener(Close);
            firstLevel.onClick.AddListener(StartStory);
        }

        void StartStory()
        {
            if (SceneManager.LoadSceneAsync("IntroCutscene") != null)
            {
                firstLevel.interactable = false;
                Click(selectSound);
            }
        }

        void Start()
        {
            play.Select();
            if (theme) music.Play();
        }

        void Click(AudioClip clip)
        {
            if (clip) buttons.PlayOneShot(clip);
        }

        void Update()
        {
            if (overlay.activeSelf && Keyboard.current?.escapeKey.wasPressedThisFrame == true) Close();
        }

        void Open(GameObject panel, Button source)
        {
            Click(source == play ? confirmSound : selectSound);
            opener = source;
            actions.interactable = actions.blocksRaycasts = false;
            musicControl.gameObject.SetActive(false);
            levels.SetActive(panel == levels);
            authors.SetActive(panel == authors);
            overlay.SetActive(true);
            back.Select();
        }

        void Close()
        {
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
