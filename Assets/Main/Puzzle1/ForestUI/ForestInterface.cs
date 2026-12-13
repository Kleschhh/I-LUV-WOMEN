using UnityEngine;
using UnityEngine.UI;

namespace Puzzle1
{
    // Lives on the forest prefab only. The existing controls own progression and retry logic.
    public sealed class ForestInterface : MonoBehaviour
    {
        public Text moves, title, caption, actionLabel;
        public Button restart, action;
        public GameObject counter, dialog;
        GameObject original;
        Button replay, advance, retry;
        int previous = -1;
        int state = -1;

        void Start()
        {
            if (!TilePlayer.movesText || !Puzzle1Manager.@this) return;
            var canvas = TilePlayer.movesText.GetComponentInParent<Canvas>(true);
            if (!canvas) return;
            original = canvas.gameObject;
            replay = original.transform.Find("Restart")?.GetComponent<Button>();
            advance = original.transform.Find("Continue")?.GetComponent<Button>();
            retry = original.transform.Find("RetryMenu/Restart (1)")?.GetComponent<Button>();
            if (!replay || !advance || !retry)
            {
                Debug.LogWarning("Cannot bind forest controls. Keeping the original puzzle HUD.", this);
                original = null;
                gameObject.SetActive(false);
                return;
            }
            restart.onClick.AddListener(Restart);
            action.onClick.AddListener(Proceed);
            original.SetActive(false);
            GetComponent<Canvas>().enabled = true;
            LateUpdate();
        }

        void OnEnable()
        {
            if (original) original.SetActive(false);
        }

        void OnDisable()
        {
            if (original && original.scene.isLoaded) original.SetActive(true);
        }

        void Restart()
        {
            if (state == 0 && replay) replay.onClick.Invoke();
        }

        void Proceed()
        {
            if (state == 1 && advance) advance.onClick.Invoke();
            else if (state == 2 && retry) retry.onClick.Invoke();
        }

        void LateUpdate()
        {
            if (!original) return;
            if (previous != TilePlayer.Moves)
            {
                previous = TilePlayer.Moves;
                moves.text = "Ходов осталось:  " + previous;
            }
            int next = advance.gameObject.activeSelf ? 1 :
                retry.transform.parent.gameObject.activeSelf ? 2 : 0;
            if (next == state) return;
            state = next;
            counter.SetActive(state == 0);
            restart.gameObject.SetActive(state == 0);
            dialog.SetActive(state != 0);
            if (state == 0) return;
            bool won = state == 1;
            title.text = won ? "Поляна пройдена" : "Ходы закончились";
            caption.text = won ? "Все листья папоротника собраны." : "Попробуй другой путь к финишу.";
            actionLabel.text = won ? "Продолжить" : "Ещё раз";
            action.Select();
        }
    }
}
