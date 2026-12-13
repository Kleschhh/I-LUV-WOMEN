using UnityEngine;
using UnityEngine.Audio;

namespace Hackathon
{
    // Keep the main menu's existing mute / last audible level across scenes and releases.
    public static class GameSettings
    {
        const string MusicKey = "MainMenu.MusicLevel";
        const string MutedKey = "MainMenu.MusicMuted";
        const string MasterKey = "Audio.Master";
        const string EffectsKey = "Audio.SFX";
        const string DisplayKey = "Display.Fullscreen";

        static AudioMixer mixer;
        static AudioMixerGroup music, effects;

        public static float LastMusic => Mathf.Clamp01(PlayerPrefs.GetFloat(MusicKey, .7f));
        public static float Music => PlayerPrefs.GetInt(MutedKey, 0) != 0 ? 0f : LastMusic;
        public static float Master => Mathf.Clamp01(PlayerPrefs.GetFloat(MasterKey, .8f));
        public static float Effects => Mathf.Clamp01(PlayerPrefs.GetFloat(EffectsKey, .9f));

        static void LoadMixer()
        {
            if (mixer && music && effects) return;
            mixer = Resources.Load<AudioMixer>("GameAudio");
            music = mixer.FindMatchingGroups("Master/Music")[0];
            effects = mixer.FindMatchingGroups("Master/SFX")[0];
        }

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        static void RestoreDisplay()
        {
            if (PlayerPrefs.HasKey(DisplayKey))
                Screen.fullScreen = PlayerPrefs.GetInt(DisplayKey) != 0;
        }

        // Unity resets exposed mixer parameters during scene initialization. Apply in Start.
        public static void ApplyAudio()
        {
            LoadMixer();
            Apply("MasterVolume", Master);
            Apply("MusicVolume", Music);
            Apply("SFXVolume", Effects);
        }

        public static AudioSource CreateSource(GameObject owner, bool isMusic = false)
        {
            LoadMixer();
            var source = owner.AddComponent<AudioSource>();
            source.playOnAwake = false;
            source.outputAudioMixerGroup = isMusic ? music : effects;
            return source;
        }

        static void Apply(string parameter, float gain)
        {
            float db = gain > 0f ? Mathf.Max(-80f, 20f * Mathf.Log10(gain)) : -80f;
            if (!mixer.SetFloat(parameter, db))
                Debug.LogError($"Missing audio mixer parameter {parameter}", mixer);
        }

        public static void SetMaster(float value)
        {
            PlayerPrefs.SetFloat(MasterKey, Mathf.Clamp01(value));
            Apply("MasterVolume", Master);
        }

        public static void SetMusic(float value)
        {
            if (value > 0f) PlayerPrefs.SetFloat(MusicKey, Mathf.Clamp01(value));
            PlayerPrefs.SetInt(MutedKey, value > 0f ? 0 : 1);
            Apply("MusicVolume", Music);
        }

        public static void SetEffects(float value)
        {
            PlayerPrefs.SetFloat(EffectsKey, Mathf.Clamp01(value));
            Apply("SFXVolume", Effects);
        }

        public static void SetFullscreen(bool enabled)
        {
            Screen.fullScreen = enabled;
            PlayerPrefs.SetInt(DisplayKey, enabled ? 1 : 0);
        }
    }
}
