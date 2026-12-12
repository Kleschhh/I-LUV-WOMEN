using UnityEngine;
namespace Puzzle1
{
    public class Puzzle1Manager : MonoBehaviour
    {
        [SerializeField] GameObject[] levels;
        [SerializeField] GameObject movesPanel, restartButton, continueButton, retryAfterLossButton;
        GameObject currLevelObj;
        public int currLevel;
        public static Puzzle1Manager @this;
        void Awake()
        {
            @this = this;
        }
        void Start()
        {
            StartLevel();
        }
        public void StartLevel()
        {
            retryAfterLossButton.SetActive(false);
            movesPanel.SetActive(true);
            continueButton.SetActive(false);
            restartButton.SetActive(true);
            if (currLevelObj) Destroy(currLevelObj);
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
            movesPanel.SetActive(false);
            retryAfterLossButton.SetActive(true);
        }
    }
}
