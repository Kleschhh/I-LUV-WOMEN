using UnityEngine;
using UnityEngine.UI;

namespace Hackathon.Menu
{
    public sealed class MusicVolumeControl : MonoBehaviour
    {
        [SerializeField] Slider slider;
        [SerializeField] Button speaker;
        Material thread;

        public void Initialize()
        {
            // Keep the shared asset unchanged when previewing the menu in Play Mode.
            thread = new Material(slider.targetGraphic.material);
            slider.targetGraphic.material = speaker.targetGraphic.material = thread;
            slider.SetValueWithoutNotify(GameSettings.Music);
            thread.SetFloat("_Volume", slider.value);
            slider.onValueChanged.AddListener(ChangeVolume);
            speaker.onClick.AddListener(ToggleMute);
        }

        void ToggleMute()
        {
            float previous = GameSettings.LastMusic;
            slider.value = slider.value > 0 ? 0 : previous > 0 ? previous : .7f;
        }

        void ChangeVolume(float level)
        {
            thread.SetFloat("_Volume", level);
            GameSettings.SetMusic(level);
        }

        void OnDisable() => PlayerPrefs.Save();

        void OnDestroy()
        {
            if (thread) Destroy(thread);
        }
    }
}
