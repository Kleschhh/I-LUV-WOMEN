using TMPro;
using UnityEngine;
namespace Puzzle1
{
    public class Puzzle1Manager : MonoBehaviour
    {
        [SerializeField] GameObject[] levels;
        [SerializeField] TMP_Text coinsText, movesText;
        [SerializeField] GameObject restartButton, continueButton, retryMenu;
        TilePlayer player;
        GameObject currLevelObj;
        public int currLevel;
        public static Puzzle1Manager @this;
        void Awake()
        {
            @this = this;
        }
        void Start()
        {
            TilePlayer.coinsText = coinsText;
            TilePlayer.movesText = movesText;
            StartLevel();
        }
        void StartLevel()
        {
            if (currLevelObj) Destroy(currLevelObj);
            currLevelObj = Instantiate(levels[currLevel]);
            player = currLevelObj.GetComponent<TilePlayer>();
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