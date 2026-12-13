using System.Collections.Generic;
using UnityEngine;

namespace Hackathon.Effects
{
    // One instance per puzzle manager. Only the clip identity defines a music change.
    [DisallowMultipleComponent]
    public sealed class ChapterAudio : MonoBehaviour
    {
        const float Crossfade = 2.4f, Duck = .46f, Return = 1.15f;
        readonly List<AudioSource> themes = new List<AudioSource>();
        AudioSource breeze, birds;
        AudioClip nextWind;
        float startWind, targetWind, startBirds, elapsed;
        bool switching;

        AudioSource Voice(bool loop, bool isMusic = false)
        {
            var a = GameSettings.CreateSource(gameObject, isMusic);
            a.loop = loop;
            a.volume = 0;
            a.spatialBlend = 0;
            a.dopplerLevel = 0;
            return a;
        }

        void Awake()
        {
            breeze = Voice(true);
            birds = Voice(false);
        }

        public void Enter(ForestSoundscape level)
        {
            SetMusic(level ? level.music : null, level ? level.musicVolume : 0);
            startWind = breeze.volume;
            targetWind = level ? level.windVolume : 0;
            nextWind = level ? level.wind : null;
            startBirds = birds.volume;
            elapsed = breeze.clip || startBirds > 0 ? 0 : Duck;
            switching = true;
        }

        void SetMusic(AudioClip clip, float volume)
        {
            AudioSource keep = null;
            foreach (var a in themes)
                if (a.clip == clip) keep = a;

            if (clip && !keep)
            {
                keep = Voice(true, isMusic: true);
                keep.clip = clip;
                themes.Add(keep);
                keep.Play();
            }
            StopAllCoroutines();
            foreach (var a in themes)
                if (a != keep || !Mathf.Approximately(a.volume, volume))
                    StartCoroutine(Fade(a, a == keep ? volume : 0, a != keep));
        }

        System.Collections.IEnumerator Fade(AudioSource a, float target, bool retire)
        {
            float from = a.volume;
            for (float t = 0; t < Crossfade; t += Mathf.Min(.06f, Time.unscaledDeltaTime))
            {
                float phase = t / Crossfade * Mathf.PI * .5f;
                float gain = target > from ? Mathf.Sin(phase) : 1 - Mathf.Cos(phase);
                a.volume = Mathf.Lerp(from, target, gain);
                yield return null;
            }
            a.volume = target;
            if (!retire) yield break;
            themes.Remove(a);
            a.Stop();
            Destroy(a);
        }

        void Update()
        {
            if (!switching) return;
            elapsed += Mathf.Min(.06f, Time.unscaledDeltaTime);
            if (elapsed < Duck)
            {
                float gain = Mathf.SmoothStep(1, 0, elapsed / Duck);
                breeze.volume = startWind * gain;
                birds.volume = startBirds * gain;
                return;
            }

            if (breeze.clip != nextWind)
            {
                breeze.volume = 0;
                breeze.Stop();
                breeze.clip = nextWind;
                if (nextWind) breeze.Play();
            }
            float up = Mathf.SmoothStep(0, 1, (elapsed - Duck) / Return);
            breeze.volume = targetWind * up;
            birds.volume = up;
            switching = elapsed < Duck + Return;
        }

        public AudioSource Birds => birds;
    }
}

