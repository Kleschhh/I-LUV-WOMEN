using System.Collections;
using Hackathon.Menu;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Serialization;
using UnityEngine.UI;

namespace Hackathon.Intro
{
    public sealed class IntroCutscene : MonoBehaviour
    {
        [System.Serializable]
        public struct Shot
        {
            public Transform start, end;
            public float seconds;
        }

        [SerializeField] Camera lens;
        [SerializeField] Shot wide, reading, pages, closeUp;
        [SerializeField] Animator reader;
        [SerializeField] Transform head;
        [SerializeField] SkinnedMeshRenderer face;
        [SerializeField] TMP_Text caption;
        [SerializeField] CanvasGroup subtitles;
        [SerializeField] Button skip;
        [SerializeField] IrisTransition transition;
        [SerializeField] AudioSource voice, music;
        [SerializeField, InspectorName("Девушка")] AudioClip[] womanNarration = new AudioClip[5];
        [FormerlySerializedAs("narration")]
        [SerializeField, InspectorName("Гоблин (Пучков)")] AudioClip[] goblinNarration = new AudioClip[5];

        const float FinalPushSeconds = 1.38f;
        const float PauseAfterLine = .25f;
        AudioClip[] narration;

        static readonly string[] Lines =
        {
            "В старой книге говорится, что только раз в году, в Купальскую ночь, расцветает папараць-кветка...",
            "Говорят, тот, кто найдёт её, обретёт необыкновенную удачу и сможет исполнить своё самое заветное желание.",
            "Но найти цветок совсем непросто. Он скрывается глубоко в лесу, среди густых зарослей, и лишь самые смелые смогут отыскать дорогу к нему...",
            "Интересно, а правда ли он существует?",
            "Я должна попробовать его найти!"
        };
        static readonly float[] Seconds = { 7f, 7.5f, 9.5f, 3.8f, 3f };

        int line = -1;
        float elapsed, duration, shotTime, finalStart;
        float musicLevel;
        Shot shot;
        MaterialPropertyBlock expression;
        bool ready;

        IEnumerator Start()
        {
            narration = NarrationSettings.Selected == NarrationSettings.Goblin ? goblinNarration : womanNarration;
            reading.seconds = LineDuration(0) + LineDuration(1);
            pages.seconds = LineDuration(2);
            closeUp.seconds = LineDuration(3) + FinalPushSeconds;
            subtitles.alpha = 0;
            Cut(wide);
            duration = wide.seconds;
            yield return transition.RevealIntro();
            skip.onClick.AddListener(Leave);
            musicLevel = MusicVolumeControl.SavedVolume * .55f;
            music.volume = musicLevel;
            if (music.clip) music.Play();
            expression = new MaterialPropertyBlock();
            ready = true;
        }

        AudioClip ClipFor(int index)
        {
            if (index < 0 || index >= Lines.Length) return null;
            if (index < narration.Length && narration[index]) return narration[index];
            var other = narration == womanNarration ? goblinNarration : womanNarration;
            return index < other.Length ? other[index] : null;
        }

        float LineDuration(int index)
        {
            var clip = ClipFor(index);
            return clip ? Mathf.Max(Seconds[index], clip.length + PauseAfterLine) : Seconds[index];
        }

        void Cut(Shot next)
        {
            lens.nearClipPlane = next.start == pages.start ? .455f : .014f;
            shot = next;
            shotTime = 0;
            Frame();
        }

        void Frame()
        {
            float u = Mathf.SmoothStep(0, 1, shotTime / shot.seconds);
            lens.transform.SetPositionAndRotation(
                Vector3.Lerp(shot.start.position, shot.end.position, u),
                Quaternion.Slerp(shot.start.rotation, shot.end.rotation, u));
        }

        void Update()
        {
            if (!ready) return;
            var keys = Keyboard.current;
            if (keys?.escapeKey.wasPressedThisFrame == true)
            {
                Leave();
                return;
            }

            elapsed += Time.unscaledDeltaTime;
            // Keep the music low through pauses between consecutive voice clips.
            float target = ClipFor(line) ? musicLevel * .6f : musicLevel;
            music.volume = Mathf.MoveTowards(music.volume, target, Time.unscaledDeltaTime * .6f);
            if (line == Lines.Length - 1)
            {
                // A quick click on the preceding thought still leaves room for the push-in.
                shotTime = Mathf.Lerp(finalStart, shot.seconds, Mathf.Clamp01(elapsed / FinalPushSeconds));
            }
            else if (line < Lines.Length) shotTime += Time.unscaledDeltaTime;
            Frame();
            var mouse = Mouse.current;
            bool advance = keys?.spaceKey.wasPressedThisFrame == true ||
                           keys?.enterKey.wasPressedThisFrame == true ||
                           keys?.numpadEnterKey.wasPressedThisFrame == true ||
                           (mouse?.leftButton.wasPressedThisFrame == true &&
                            !RectTransformUtility.RectangleContainsScreenPoint(
                                (RectTransform)skip.transform, mouse.position.ReadValue()));

            // The final pose must settle even if the player clicks through every line.
            if (line == Lines.Length)
            {
                if (elapsed >= .95f) Leave();
                return;
            }
            if (line >= 0) subtitles.alpha = Mathf.Clamp01(elapsed * 6);
            if (elapsed >= duration || (advance && (line != Lines.Length - 1 || elapsed >= 1.4f)))
                Advance();
        }

        void LateUpdate()
        {
            if (line != Lines.Length - 1) return;
            expression.SetMatrix("_ToHead", head.worldToLocalMatrix);
            expression.SetFloat("_Resolve", Mathf.SmoothStep(0, 1, (elapsed - .65f) / .56f));
            face.SetPropertyBlock(expression);
        }

        void Advance()
        {
            voice.Stop();
            elapsed = 0;
            line++;
            if (line == Lines.Length)
            {
                subtitles.alpha = 0;
                return;
            }
            switch (line)
            {
                case 0: Cut(reading); break;
                case 2: Cut(pages); break;
                case 3: Cut(closeUp); break;
                case 4:
                    finalStart = shotTime;
                    reader.CrossFadeInFixedTime("Resolve", .18f);
                    break;
            }
            caption.text = Lines[line];
            subtitles.alpha = 0;
            duration = LineDuration(line);
            voice.clip = ClipFor(line);
            if (voice.clip) voice.Play();
        }

        void Leave()
        {
            if (!ready) return;
            ready = false;
            skip.gameObject.SetActive(false);
            voice.Stop();
            transition.Begin();
        }
    }
}
