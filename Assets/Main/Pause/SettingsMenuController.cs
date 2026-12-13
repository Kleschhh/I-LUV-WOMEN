using Hackathon;
using UnityEngine;
using UnityEngine.UI;

namespace Puzzle1
{
    public sealed class SettingsMenuController : MonoBehaviour
    {
        [SerializeField] Slider master, music, effects;
        [SerializeField] Text masterValue, musicValue, effectsValue;
        [SerializeField] Toggle fullscreen;
        [SerializeField] Image switchFace;
        [SerializeField] Sprite windowed, full;

        void Awake()
        {
            master.onValueChanged.AddListener(value => {
                GameSettings.SetMaster(value / 100f);
                masterValue.text = Percent(value);
            });
            music.onValueChanged.AddListener(value => {
                GameSettings.SetMusic(value / 100f);
                musicValue.text = Percent(value);
            });
            effects.onValueChanged.AddListener(value => {
                GameSettings.SetEffects(value / 100f);
                effectsValue.text = Percent(value);
            });
            fullscreen.onValueChanged.AddListener(GameSettings.SetFullscreen);
        }

        static string Percent(float value) => Mathf.RoundToInt(value) + "%";

        public void Focus() => master.Select();

        void OnEnable()
        {
            master.SetValueWithoutNotify(GameSettings.Master * 100f);
            music.SetValueWithoutNotify(GameSettings.Music * 100f);
            effects.SetValueWithoutNotify(GameSettings.Effects * 100f);
            masterValue.text = Percent(master.value);
            musicValue.text = Percent(music.value);
            effectsValue.text = Percent(effects.value);
            SyncDisplay();
        }

        // A mode change is deferred until the end of the frame. Also follow Alt+Enter.
        void Update() => SyncDisplay();

        void SyncDisplay()
        {
            bool actual = Screen.fullScreen;
            if (fullscreen.isOn != actual) fullscreen.SetIsOnWithoutNotify(actual);
            switchFace.sprite = actual ? full : windowed;
        }

        void OnDisable() => PlayerPrefs.Save();
    }
}
