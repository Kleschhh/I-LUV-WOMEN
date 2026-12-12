using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
namespace Puzzle1
{
    public class TilePlayer : MonoBehaviour
    {
        public static TMP_Text coinsText, movesText;
        [HideInInspector] public int targetCoins, startMoves;
        [HideInInspector] public Vector2Int startPos;
        [SerializeField] Transform player;
        [SerializeField] float speed;
        TileMap tileMap;
        Vector2Int playerPos;
        static int coins;
        public static int Coins
        {
            get => coins;
            set
            {
                coins = value;
                coinsText.text = $"Монеты: {coins}";
            }
        }
        static int moves;
        public static int Moves
        {
            get => moves;
            set
            {
                moves = value > 0 ? value : 0;
                movesText.text = $"Ходов осталось: {moves}";
            }
        }

        public static bool locked = false;
        private void Start()
        {
            tileMap = GetComponent<TileMap>();
            Coins = 0;
            Moves = startMoves;
            playerPos = startPos;
            player.localPosition = XYToXZVector(startPos);
        }
        public IEnumerator MovePlayer(Vector2Int direction)
        {
            bool stop = false;
            Vector2Int start = playerPos;
            while (!stop)
            {
                playerPos += direction;
                if (!tileMap.InBounds(playerPos))
                {
                    playerPos -= direction;
                    break;
                }

                switch (tileMap.map[playerPos.x,playerPos.y])
                {
                    case TileType.wall:
                        playerPos -= direction;
                        stop = true;
                        break;
                    case TileType.grass:
                        stop = true;
                        break;
                    case TileType.water:
                        stop = true;
                        break;
                }
                Vector3 target = XYToXZVector(playerPos);
                while (player.localPosition != target)
                {
                    player.localPosition = Vector3.MoveTowards(player.localPosition, target, speed * Time.deltaTime);
                    yield return new WaitForEndOfFrame();
                }
                if (tileMap.map[playerPos.x, playerPos.y] == TileType.water)
                {
                    Moves = 0;
                    // "анимация тонуния"
                }
                if (tileMap.map[playerPos.x,playerPos.y] == TileType.collectable)
                    tileMap.CollectCoin(playerPos.x, playerPos.y);
            }
            if (playerPos != start) Moves--;
            else { }// "анимация невозмоности движения"
            if (Coins >= targetCoins && tileMap.map[playerPos.x,playerPos.y] == TileType.finish)
                Puzzle1Manager.@this.Finish();
            else if (Moves == 0) Puzzle1Manager.@this.Retry();
            move = null;
        }
        Vector3 XYToXZVector(Vector2 v, float y = 0)
        {
            return new Vector3(v.x, y, v.y);
        }
        Coroutine move;
        private void Update()
        {
            if (move != null || Moves <= 0 || locked)
                return;

            var keyboard = Keyboard.current;
            if (keyboard == null)
                return;

            Vector2Int direction;
            if (keyboard.wKey.wasPressedThisFrame) direction = Vector2Int.up;
            else if (keyboard.aKey.wasPressedThisFrame) direction = Vector2Int.left;
            else if (keyboard.sKey.wasPressedThisFrame) direction = Vector2Int.down;
            else if (keyboard.dKey.wasPressedThisFrame) direction = Vector2Int.right;
            else return;

            move = StartCoroutine(MovePlayer(direction));
        }
    }
}