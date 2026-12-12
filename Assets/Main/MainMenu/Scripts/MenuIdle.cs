using UnityEngine;

namespace Hackathon.Menu
{
    [RequireComponent(typeof(Animator))]
    public sealed class MenuIdle : MonoBehaviour
    {
        [SerializeField] private string[] states = { "Idle_4", "Idle_15" };
        [SerializeField, Min(0.05f)] private float blendSeconds = 0.65f;

        private Animator animator;
        private int idleLayer;
        private int current;
        private int repeats;

        private void Awake()
        {
            animator = GetComponent<Animator>();

            // Слой Stance удерживает таз и ноги в одной позе при смене клипов.
            idleLayer = animator.GetLayerIndex("Upper Body");
            if (idleLayer < 0)
            {
                Debug.LogError("MenuIdle: в контроллере отсутствует слой Upper Body.", this);
                enabled = false;
                return;
            }

            // Отключаем перемещение объекта посредством анимаций.
            animator.applyRootMotion = false;

            // Анимации продолжают работать даже при Time.timeScale = 0.
            animator.updateMode = AnimatorUpdateMode.UnscaledTime;
        }

        private void Start()
        {
            if (states == null || states.Length == 0)
            {
                Debug.LogError("MenuIdle: список анимаций пуст!", this);
                enabled = false;
                return;
            }

            // Выбираем случайную начальную анимацию.
            current = Random.Range(0, states.Length);

            animator.Play(states[current], idleLayer, 0f);
        }

        private void Update()
        {
            // Не переключаем анимации во время перехода.
            if (animator.IsInTransition(idleLayer) || states.Length < 2)
                return;

            AnimatorStateInfo state = animator.GetCurrentAnimatorStateInfo(idleLayer);

            // Рассчитываем продолжительность перехода.
            float blend = Mathf.Min(blendSeconds, state.length * 0.25f);

            // Проверяем, сколько времени осталось до конца цикла.
            float timeUntilSwitch =
                (repeats + 1f - state.normalizedTime) * state.length;

            if (timeUntilSwitch > blend)
                return;

            // Выбираем следующую случайную анимацию.
            int next = Random.Range(0, states.Length);

            // Разрешаем текущей анимации повториться один раз.
            if (next == current && repeats == 0)
            {
                repeats = 1;
                return;
            }

            // Если анимация повторилась дважды, принудительно
            // выбираем другую.
            if (next == current)
                next = (current + 1) % states.Length;

            // Плавно переключаемся на следующую анимацию.
            animator.CrossFadeInFixedTime(states[next], blend, idleLayer, 0f);

            current = next;
            repeats = 0;
        }
    }
}
