using UnityEngine;

namespace Hackathon.Menu
{
    [RequireComponent(typeof(Animator))]
    public sealed class MenuIdle : MonoBehaviour
    {
        [SerializeField] string[] states = { "Idle_4", "Idle_15" };
        [SerializeField, Min(.05f)] float blendSeconds = .65f;

        Animator animator;
        int current;
        int repeats;

        void Start()
        {
            animator = GetComponent<Animator>();
            animator.updateMode = AnimatorUpdateMode.UnscaledTime;
            current = Random.Range(0, states.Length);
            animator.Play(states[current], 0, 0f);
        }

        void Update()
        {
            if (animator.IsInTransition(0) || states.Length < 2) return;

            var state = animator.GetCurrentAnimatorStateInfo(0);
            float blend = Mathf.Min(blendSeconds, state.length * .25f);
            if ((repeats + 1 - state.normalizedTime) * state.length > blend) return;

            // Both clips loop. Allow a second cycle without restarting the pose.
            int next = Random.Range(0, states.Length);
            if (next == current && repeats == 0)
            {
                repeats++;
                return;
            }

            if (next == current) next = (current + 1) % states.Length;
            animator.CrossFadeInFixedTime(states[next], blend, 0, 0f);
            current = next;
            repeats = 0;
        }
    }
}
