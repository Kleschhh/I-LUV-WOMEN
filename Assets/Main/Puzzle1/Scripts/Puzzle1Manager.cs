using Hackathon;
using Hackathon.Effects;
using Hackathon.Intro;
using TMPro;
using System.Collections;
using UnityEngine.UI;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.InputSystem;
using UnityEngine.Serialization;
namespace Puzzle1
{
    [DefaultExecutionOrder(-100)]
    public class Puzzle1Manager : MonoBehaviour
    {
        [SerializeField] LevelCatalog campaign;
        [FormerlySerializedAs("levels"), SerializeField, Tooltip("Only for standalone puzzle test scenes without a campaign.")]
        GameObject[] testLevels;
        [SerializeField] GameObject movesPanel, restartButton, continueButton;
        [FormerlySerializedAs("retryMenu")]
        [SerializeField] GameObject retryAfterLossButton;
        // Puzzle1Test still uses text labels instead of the sprite counter.
        [SerializeField] TMP_Text coinsText, movesText;
        GameObject currLevelObj;
        bool completed;
        bool usesPointer, inCutscene;

        static void SetPointer(bool show)
        {
            Cursor.lockState = show ? CursorLockMode.None : CursorLockMode.Locked;
            Cursor.visible = show;
        }

        internal void RefreshPointer()
        {
            if (!isActiveAndEnabled) return;
            SetPointer(!currLevelObj || usesPointer || inCutscene || completed ||
                       ShowingRetry || Time.timeScale == 0f);
        }

        internal void BeginCutscene()
        {
            inCutscene = true;
            RefreshPointer();
        }

        void OnApplicationFocus(bool focused)
        {
            if (focused && currLevelObj) RefreshPointer();
        }
        ChapterAudio chapterAudio;
        TilePlayer activePlayer;
        TurnPresentation presentation;
        RewindEffect effect;
        TurnButtons controls;
        bool rewinding;
        internal static bool Rewinding => @this && @this.rewinding;
        internal bool CanUndo => !rewinding && !completed && !ShowingRetry && activePlayer && activePlayer.CanUndo;

        void Update()
        {
            var keyboard = Keyboard.current;
            if (keyboard == null || PauseMenuController.BlocksInput || completed || !controls) return;
            if (keyboard.rKey.wasPressedThisFrame && (ShowingRetry || controls.isActiveAndEnabled))
                StartLevel();
            else if (keyboard.qKey.wasPressedThisFrame && controls.isActiveAndEnabled)
                Undo();
        }

        internal void Undo()
        {
            if (CanUndo) StartCoroutine(Rewind());
        }

        IEnumerator Rewind()
        {
            rewinding = true;
            var snapshot = activePlayer.Previous;
            try
            {
                controls.Refresh();
                snapshot.Prepare();
                float duration = Mathf.Clamp(presentation.duration, .15f, 1f);
                effect.Begin(activePlayer.GetComponentInChildren<Camera>(), duration);
                for (float elapsed = 0; elapsed < duration; elapsed += Time.unscaledDeltaTime)
                {
                    float t = elapsed / duration;
                    effect.Sample(t);
                    snapshot.Scrub(Mathf.SmoothStep(0, 1, t));
                    yield return null;
                }
                snapshot.Restore();
                activePlayer.CommitUndo();
            }
            finally
            {
                effect.End();
                rewinding = false;
                if (controls) controls.Refresh();
            }
        }

        void OnDestroy()
        {
            effect?.Dispose();
            if (@this == this) @this = null;
        }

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
            if (@this == this) SetPointer(true);
            TilePlayer.CoinsChanged -= ShowCoins;
            TilePlayer.MovesChanged -= ShowMoves;
        }
        void ShowCoins(int coins) => coinsText.text = $"Монеты: {coins}";
        void ShowMoves(int moves) => movesText.text = $"Ходов осталось: {moves}";
        void Start()
        {
            GameSettings.ApplyAudio();
            presentation = Resources.Load<TurnPresentation>("TurnPresentation");
            effect = new RewindEffect(gameObject, presentation);
            if (campaign) currLevel = LevelProgress.TakeSelection();
            StartLevel();
        }
        GameObject PlayablePrefab(int index)
        {
            if (campaign) return campaign.CanPlay(index) ? campaign.Prefab(index) : null;
            return testLevels != null && index >= 0 && index < testLevels.Length ? testLevels[index] : null;
        }

        public void StartLevel()
        {
            // The first level must still spawn under the intro/menu curtain.
            if (rewinding || (currLevelObj && IrisTransition.EnteringGame)) return;
            // Restart, retry and continue all use this same existing button handler.
            int index = completed ? currLevel + 1 : currLevel;
            var prefab = PlayablePrefab(index);
            if (!prefab && campaign)
            {
                // End of available content, including the final level of the campaign.
                SceneManager.LoadScene("MainMenu");
                return;
            }
            if (!prefab && completed)
            {
                // Standalone test scenes loop their last puzzle.
                index = currLevel;
                prefab = PlayablePrefab(index);
            }
            if (!prefab) return;
            if (completed && index != currLevel)
            {
                // The story belongs to the advance from the last grove, never a boss retry.
                if (currLevel == 4 && index == 5 && prefab.TryGetComponent<SquirrelEncounter>(out _))
                {
                    if (inCutscene) return;
                    var trail = Resources.Load<HazelTrail>("HazelTrail");
                    if (trail)
                    {
                        IrisTransition.ChangeLevel(() => ShowTrail(trail, index, prefab));
                        return;
                    }
                }
                IrisTransition.ChangeLevel(() => SpawnLevel(index, prefab));
                return;
            }
            SpawnLevel(index, prefab);
        }

        void ShowTrail(HazelTrail trail, int index, GameObject boss)
        {
            BeginCutscene();
            currLevelObj.SetActive(false);
            Destroy(currLevelObj);
            var gui = SceneCanvas;
            bool wasEnabled = gui.enabled;
            gui.enabled = false;
            chapterAudio.Enter(null);
            var scene = Instantiate(trail);
            currLevelObj = scene.gameObject;
            scene.Play(() =>
            {
                gui.enabled = wasEnabled;
                SpawnLevel(index, boss);
            });
        }

        void SpawnLevel(int index, GameObject prefab)
        {
            currLevel = index;
            completed = inCutscene = false;
            retryAfterLossButton.SetActive(false);
            if (movesPanel) movesPanel.SetActive(true);
            continueButton.SetActive(false);
            restartButton.SetActive(true);
            if (currLevelObj)
            {
                currLevelObj.SetActive(false);
                Destroy(currLevelObj);
            }
            currLevelObj = Instantiate(prefab);
            activePlayer = currLevelObj.GetComponent<TilePlayer>();
            var chase = currLevelObj.GetComponentInChildren<RabbitChase>();
            var walls = currLevelObj.GetComponentInChildren<WallPlacer>();
            usesPointer = (chase && chase.enabled) || (walls && walls.enabled);
            RefreshPointer();
            var forest = currLevelObj.GetComponentInChildren<ForestInterface>();
            var restart = forest ? forest.restart : restartButton.GetComponent<Button>();
            TurnButtons.Bind(restart, this, presentation);
            controls = restart.GetComponent<TurnButtons>();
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
            if (!currLevelObj || completed || ShowingRetry) return;
            DisablePlayer();
            completed = true;
            if (campaign) LevelProgress.Complete(currLevel);
            restartButton.SetActive(false);
            continueButton.SetActive(true);
            RefreshPointer();
        }
        public void Retry()
        {
            if (completed) return;
            DisablePlayer();
            restartButton.SetActive(false);
            if (movesPanel) movesPanel.SetActive(false);
            retryAfterLossButton.SetActive(true);
            RefreshPointer();
        }
    }
}
