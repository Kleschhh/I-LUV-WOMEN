using TMPro;
using UnityEngine;
namespace Puzzle1
{
    [DefaultExecutionOrder(-100)]
    public class Puzzle1Manager : MonoBehaviour
    {
        [SerializeField] GameObject[] levels;
        [SerializeField] TMP_Text coinsText, movesText;
        [SerializeField] GameObject restartButton, continueButton, retryMenu;
        GameObject currLevelObj;
        public int currLevel;
        public static Puzzle1Manager @this;
        void Awake()
        {
            @this = this;
            // A level placed for editing has its own camera and reads the same input.
            // Only the instance created by StartLevel should run in this scene.
            foreach (var root in gameObject.scene.GetRootGameObjects())
            {
                if (root != gameObject && root.TryGetComponent<Puzzle1Builder>(out _) &&
                    root.TryGetComponent<TilePlayer>(out _))
                    root.SetActive(false);
            }
        }
        void Start()
        {
            TilePlayer.coinsText = coinsText;
            TilePlayer.movesText = movesText;
            StartLevel();
        }
        void StartLevel()
        {
            if (currLevelObj)
            {
                currLevelObj.SetActive(false);
                Destroy(currLevelObj);
            }
            currLevelObj = Instantiate(levels[currLevel]);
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
            retryMenu.SetActive(true);
        }    

    }
}