using Hackathon.Effects;
using TMPro;
using UnityEngine;
using UnityEngine.Serialization;
namespace Puzzle1
{
    [DefaultExecutionOrder(-100)]
    public class Puzzle1Manager : MonoBehaviour
    {
        [SerializeField] GameObject[] levels;
        [SerializeField] GameObject movesPanel, restartButton, continueButton;
        [FormerlySerializedAs("retryMenu")]
        [SerializeField] GameObject retryAfterLossButton;
        // Puzzle1Test still uses text labels instead of the sprite counter.
        [SerializeField] TMP_Text coinsText, movesText;
        GameObject currLevelObj;
        ChapterAudio chapterAudio;
        public int currLevel;
        public static Puzzle1Manager @this;
        internal Canvas SceneCanvas => restartButton.GetComponentInParent<Canvas>(true);
        internal bool ShowingContinue => continueButton.activeSelf;
        internal bool ShowingRetry => retryAfterLossButton.activeSelf;

        void Awake()
        {
            @this = this;
            chapterAudio = gameObject.AddComponent<ChapterAudio>();
            // Scenes saved with the text-only HUD can lack the newer sprite HUD bindings.
            if (!movesPanel && !movesText)
                movesPanel = restartButton.transform.parent.Find("Moves")?.gameObject;
            if (!retryAfterLossButton)
                retryAfterLossButton = restartButton.transform.parent.Find("Retry after loss")?.gameObject;
            // A level placed for editing has its own camera and reads the same input.
            // Only the instance created by StartLevel should run in this scene.
            foreach (var root in gameObject.scene.GetRootGameObjects())
            {
                if (root != gameObject && root.TryGetComponent<Puzzle1Builder>(out _) &&
                    root.TryGetComponent<TilePlayer>(out _))
                    root.SetActive(false);
            }
        }
        void OnEnable()
        {
            if (coinsText) TilePlayer.CoinsChanged += ShowCoins;
            if (movesText) TilePlayer.MovesChanged += ShowMoves;
        }
        void OnDisable()
        {
            TilePlayer.CoinsChanged -= ShowCoins;
            TilePlayer.MovesChanged -= ShowMoves;
        }
        void ShowCoins(int coins) => coinsText.text = $"Монеты: {coins}";
        void ShowMoves(int moves) => movesText.text = $"Ходов осталось: {moves}";
        void Start()
        {
            Hackathon.GameSettings.ApplyAudio();
            StartLevel();
        }
        public void StartLevel()
        {
            retryAfterLossButton.SetActive(false);
            if (movesPanel) movesPanel.SetActive(true);
            continueButton.SetActive(false);
            restartButton.SetActive(true);
            if (currLevelObj)
            {
                currLevelObj.SetActive(false);
                Destroy(currLevelObj);
            }
            currLevelObj = Instantiate(levels[currLevel]);
            var soundscape = currLevelObj.GetComponentInChildren<ForestSoundscape>();
            if (soundscape) soundscape.Bind(chapterAudio);
            else chapterAudio.Enter(null);
        }
        public void DisablePlayerLocal()
        {
            DisablePlayer();
        }
        public static void DisablePlayer()
        {
            TilePlayer.locked = true;
        }
        public void EnablePlayerLocal()
        {
            EnablePlayer();
        }
        public static void EnablePlayer()
        {
            TilePlayer.locked = false;
        }
        public void Finish()
        {
            DisablePlayer();
            if (levels.Length>currLevel+1) currLevel++;
            restartButton.SetActive(false);
            continueButton.SetActive(true);
        }
        public void Retry()
        {
            DisablePlayer();
            restartButton.SetActive(false);
            if (movesPanel) movesPanel.SetActive(false);
            retryAfterLossButton.SetActive(true);
        }
    }
}
