using UnityEngine;
using UnityEngine.UI;

namespace Puzzle1
{
    // The manager owns the current level and the scene controls, including retry.
    public sealed class ForestInterface : MonoBehaviour
    {
        public Text moves, title, caption, actionLabel;
        public Button restart, action;
        public GameObject counter, dialog;
        Puzzle1Manager manager;
        Canvas original;
        bool originalEnabled;
        int state = -1;

        void Start()
        {
            manager = Puzzle1Manager.@this;
            if (!manager || !manager.SceneCanvas) return;
            original = manager.SceneCanvas;
            originalEnabled = original.enabled;
            original.enabled = false;
            GetComponent<Canvas>().enabled = true;
            restart.onClick.AddListener(manager.StartLevel);
            action.onClick.AddListener(manager.StartLevel);
            LateUpdate();
        }

        void OnEnable()
        {
            TilePlayer.MovesChanged += ShowMoves;
            ShowMoves(TilePlayer.Moves);
            if (original) original.enabled = false;
        }

        void OnDisable()
        {
            TilePlayer.MovesChanged -= ShowMoves;
            if (original) original.enabled = originalEnabled;
        }

        void ShowMoves(int remaining)
        {
            moves.text = "Ходов осталось:  " + remaining;
        }

        void LateUpdate()
        {
            if (!original || !manager) return;
            int next = manager.ShowingContinue ? 1 : manager.ShowingRetry ? 2 : 0;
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
