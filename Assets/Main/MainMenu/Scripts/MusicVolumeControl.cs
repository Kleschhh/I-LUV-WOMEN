using UnityEngine;
using UnityEngine.UI;

namespace Hackathon.Menu
{
    public sealed class MusicVolumeControl : MonoBehaviour
    {
        const string LevelKey = "MainMenu.MusicLevel";
        const string MutedKey = "MainMenu.MusicMuted";

        public static float SavedVolume => PlayerPrefs.GetInt(MutedKey, 0) != 0
            ? 0f : Mathf.Clamp01(PlayerPrefs.GetFloat(LevelKey, .52f));

        [SerializeField] Slider slider;
        [SerializeField] Button speaker;

        AudioSource music;
        Material thread;
        float lastAudible;

        public void Initialize(AudioSource source, float initialVolume)
        {
            music = source;
            // Keep the shared asset unchanged when previewing the menu in Play Mode.
            thread = new Material(slider.targetGraphic.material);
            slider.targetGraphic.material = speaker.targetGraphic.material = thread;

            lastAudible = Mathf.Clamp01(PlayerPrefs.GetFloat(LevelKey, initialVolume));
            bool muted = PlayerPrefs.GetInt(MutedKey, 0) != 0 || lastAudible == 0;
            if (lastAudible == 0) lastAudible = .52f;

            slider.SetValueWithoutNotify(muted ? 0 : lastAudible);
            Apply(slider.value);
            slider.onValueChanged.AddListener(ChangeVolume);
            speaker.onClick.AddListener(ToggleMute);
        }

        void ToggleMute()
        {
            slider.value = slider.value > 0 ? 0 : lastAudible;
        }

        void ChangeVolume(float level)
        {
            Apply(level);
            if (level > 0)
            {
                lastAudible = level;
                PlayerPrefs.SetFloat(LevelKey, level);
            }
            PlayerPrefs.SetInt(MutedKey, level == 0 ? 1 : 0);
        }

        void Apply(float level)
        {
            music.volume = level;
            thread.SetFloat("_Volume", level);
        }

        void OnDestroy()
        {
            if (thread) Destroy(thread);
        }
    }
}
