using UnityEngine;

namespace Hackathon.Characters
{
    [DisallowMultipleComponent, RequireComponent(typeof(Animator))]
    public sealed class MainWomanLocomotion : MonoBehaviour
    {
        static readonly int Speed = Animator.StringToHash("Speed");
        static readonly int BlendSpeed = Animator.StringToHash("Blend Speed");

        [Tooltip("Smoothing time when the Animator's Speed parameter changes.")]
        [SerializeField, Min(0f)] float blendTime = .16f;
        Animator animator;

        void Awake() => animator = GetComponent<Animator>();
        void Update() => UpdateBlend(animator.updateMode == AnimatorUpdateMode.UnscaledTime ? Time.unscaledDeltaTime : Time.deltaTime);

        void UpdateBlend(float deltaTime)
        {
            float target = Mathf.Clamp01(animator.GetFloat(Speed));
            animator.SetFloat(BlendSpeed, target, blendTime, deltaTime);
        }
    }
}
