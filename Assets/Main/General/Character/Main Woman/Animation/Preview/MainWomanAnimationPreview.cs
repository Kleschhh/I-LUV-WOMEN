using UnityEngine;

namespace Hackathon.Characters
{
    [DefaultExecutionOrder(-100)]
    public sealed class MainWomanAnimationPreview : MonoBehaviour
    {
        static readonly int Speed = Animator.StringToHash("Speed");
        static readonly int BlendSpeed = Animator.StringToHash("Blend Speed");
        static readonly int Locomotion = Animator.StringToHash("Base Layer.Locomotion");

        [SerializeField] Animator animator;
        [SerializeField] bool repeat;

        readonly struct Shot
        {
            public readonly string Clip, Trigger;
            public readonly float Duration, Speed;

            public Shot(string clip, float duration, float speed = 0f, string trigger = null)
            {
                Clip = clip;
                Duration = duration;
                Speed = speed;
                Trigger = trigger;
            }
        }

        static readonly Shot[] Shots =
        {
            new Shot("Idle_4", 14f),
            new Shot("Walking", 2.45f, .5f),
            new Shot("Running", 1.65f, 1f),
            new Shot("Run_03", 1.10f, 1f, "AlternateRun"),
            new Shot("Idle_15", 7.45f, 0f, "IdleVariant"),
            new Shot("Angry_Stomp", 8.00f, 0f, "AngryStomp"),
            new Shot("Look_Around_Dumbfounded", 6.55f, 0f, "LookAround"),
            new Shot("Wave_for_Help_1", .85f, 0f, "WaveShort"),
            new Shot("Wave_for_Help_3", 3.55f, 0f, "WaveLong")
        };

        int index;
        float elapsed;
        bool playing;

        public static int ShotCount => Shots.Length;
        public static string ClipAt(int index) => Shots[index].Clip;
        public static float DurationAt(int index) => Shots[index].Duration;
        public int CurrentShot => index;

        void Start() => Begin();

        void Update() => Advance(Time.deltaTime);

        public void Begin()
        {
            if (!animator) return;

            index = 0;
            elapsed = 0f;
            playing = true;
            animator.Rebind();
            animator.SetFloat(BlendSpeed, 0f);
            animator.Play(Locomotion, 0, 0f);
            ApplyShot();
        }

        public void Advance(float deltaTime)
        {
            if (!playing) return;

            elapsed += deltaTime;
            while (elapsed >= Shots[index].Duration)
            {
                elapsed -= Shots[index].Duration;
                if (index + 1 == Shots.Length && !repeat)
                {
                    playing = false;
                    animator.SetFloat(Speed, 0f);
                    return;
                }
                index = (index + 1) % Shots.Length;
                ApplyShot();
            }
        }

        void ApplyShot()
        {
            var shot = Shots[index];
            animator.SetFloat(Speed, shot.Speed);
            if (!string.IsNullOrEmpty(shot.Trigger))
                animator.SetTrigger(shot.Trigger);
        }
    }
}
