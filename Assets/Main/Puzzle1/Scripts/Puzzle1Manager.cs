using TMPro;
using UnityEngine;
namespace Puzzle1
{
    public class Puzzle1Manager : MonoBehaviour
    {
        [SerializeField] GameObject[] levels;
        [SerializeField] TMP_Text coinsText, movesText;
        [SerializeField] GameObject restartButton, continueButton;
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
        public void StartLevel(int level)
        {
            if (currLevelObj) Destroy(currLevelObj);
            currLevelObj = Instantiate(levels[level]);
            player = currLevelObj.GetComponent<TilePlayer>();
        }
        public void StartLevel()
        {
            StartLevel(currLevel);
        }
        public static  void DisablePlayer()
        {
            TilePlayer.locked = true;
        }
        public static void EnablePlayer()
        {
            TilePlayer.locked = false;
        }
        public static void TogglePlayer()
        {
            TilePlayer.locked = !TilePlayer.locked;
        }
        public void Finish()
        {
            DisablePlayer();
            if (levels.Length>currLevel+1) currLevel++;
            restartButton.SetActive(false);
            continueButton.SetActive(true);
        }

    }
}