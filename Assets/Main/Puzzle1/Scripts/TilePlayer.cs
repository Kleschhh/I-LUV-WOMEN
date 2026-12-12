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
        [SerializeField, Min(.01f)] float speed;
        [SerializeField] float floorHeight = -.5f;
        [SerializeField] float finishPlatformOffset;
        [SerializeField, Min(1f)] float turnSpeed = 1800f;
        static readonly int Run = Animator.StringToHash("Base Layer.Running");
        static readonly int Idle = Animator.StringToHash("Base Layer.Idle_4");
        static readonly int Stomp = Animator.StringToHash("Base Layer.Angry_Stomp");
        Animator animator;
        Quaternion facing;
        bool moving;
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
            player.localPosition = TilePosition(startPos);
            animator = player.GetComponentInChildren<Animator>();
            facing = player.localRotation = Quaternion.Euler(0f, 180f, 0f);
        }
        // Only a blocked first step is a failed move. Reaching a wall after
        // crossing one or more cells is a normal end to the slide.
        bool CanEnter(Vector2Int cell)
        {
            return tileMap.InBounds(cell) && tileMap.map[cell.x, cell.y] != TileType.wall;
        }

        public IEnumerator MovePlayer(Vector2Int direction)
        {
            if (moving || direction == Vector2Int.zero)
                yield break;

            facing = Quaternion.LookRotation(new Vector3(direction.x, 0f, direction.y));
            if (!CanEnter(playerPos + direction))
            {
                if (animator) animator.CrossFadeInFixedTime(Stomp, .06f, 0, .28f);
                yield break;
            }

            moving = true;
            if (animator) animator.CrossFadeInFixedTime(Run, .08f, 0, 0f);
            do
            {
                playerPos += direction;
<<<<<<< HEAD
                if (!tileMap.InBounds(playerPos))
                {
                    playerPos -= direction;
                    break;
                }
                TileType tile = tileMap.map[playerPos.x, playerPos.y];
                if ((tile& TileType.wall)!=0)
                {
                    playerPos -= direction;
                    stop = true;
                }
                else if ((tile & (TileType.grass| TileType.water)) != 0)
                {
                    stop = true;
                }
                Vector3 target = XYToXZVector(playerPos);
=======
                Vector3 target = TilePosition(playerPos);
>>>>>>> 4a53924 (Обновление TilePlayer)
                while (player.localPosition != target)
                {
                    player.localPosition = Vector3.MoveTowards(player.localPosition, target, speed * Time.deltaTime);
                    yield return null;
                }
<<<<<<< HEAD
                if ((tileMap.map[playerPos.x, playerPos.y] & TileType.water)!=0)
=======

                TileType tile = tileMap.map[playerPos.x, playerPos.y];
                if (tile == TileType.collectable)
                    tileMap.CollectCoin(playerPos.x, playerPos.y);
                if (tile == TileType.water)
>>>>>>> 4a53924 (Обновление TilePlayer)
                {
                    Moves = 0;
                    break;
                }
<<<<<<< HEAD
                if ((tileMap.map[playerPos.x,playerPos.y] & TileType.collectable) != 0)
                    tileMap.CollectCoin(playerPos.x, playerPos.y);
            }
            if (playerPos != start) Moves--;
            else { }// "анимация невозмоности движения"
            if (Coins >= targetCoins && ((tileMap.map[playerPos.x, playerPos.y] & TileType.finish) != 0)) 
=======
                if (tile == TileType.grass)
                    break;
            } while (CanEnter(playerPos + direction));

            moving = false;
            if (animator) animator.CrossFadeInFixedTime(Idle, .16f, 0, 0f);
            Moves--;
            if (Coins >= targetCoins && tileMap.map[playerPos.x, playerPos.y] == TileType.finish)
>>>>>>> 4a53924 (Обновление TilePlayer)
                Puzzle1Manager.@this.Finish();
            else if (Moves == 0) Puzzle1Manager.@this.Retry();
        }

        Vector3 TilePosition(Vector2Int cell)
        {
            float height = floorHeight + (tileMap.map[cell.x, cell.y] == TileType.finish ? finishPlatformOffset : 0f);
            return new Vector3(cell.x * tileMap.tileSize, height, cell.y * tileMap.tileSize);
        }

        private void LateUpdate()
        {
            player.localRotation = Quaternion.RotateTowards(player.localRotation, facing, turnSpeed * Time.deltaTime);
        }

        private void Update()
        {
            if (moving || Moves <= 0 || locked)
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

            StartCoroutine(MovePlayer(direction));
        }
    }
}