using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;
namespace Puzzle1
{
    public class TilePlayer : MonoBehaviour
    {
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
        SquirrelEncounter encounter;
        RabbitChase chase;
        BeaverReach reach;
        WolfChapter wolves;
        internal void Look(Vector2Int d) => facing = Quaternion.LookRotation(new Vector3(d.x,0,d.y));
        [HideInInspector] public Vector2Int playerPos;
        public static event System.Action<int> MovesChanged;
        public static event System.Action<int> CoinsChanged;
        static int coins;
        public static int Coins
        {
            get => coins;
            set
            {
                coins = value;
                CoinsChanged?.Invoke(coins);
            }
        }
        static int moves;
        public static int Moves
        {
            get => moves;
            set
            {
                moves = Mathf.Max(0, value);
                MovesChanged?.Invoke(moves);
            }
        }

        public static bool locked = false;
        private void Start()
        {
            tileMap = GetComponent<TileMap>();
            encounter = GetComponent<SquirrelEncounter>();
            chase = GetComponent<RabbitChase>();
            reach = GetComponent<BeaverReach>();
            wolves = GetComponent<WolfChapter>();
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
            return tileMap.InBounds(cell) && (tileMap.map[cell.x, cell.y] & TileType.wall) == 0;
        }

        public IEnumerator MovePlayer(Vector2Int direction)
        {
            if (moving || direction == Vector2Int.zero || (chase && !chase.Ready))
                yield break;

            if (wolves)
            {
                moving = true;
                yield return wolves.Move(direction, animator, speed);
                moving = false;
                yield break;
            }
            Look(direction);
            if (reach && reach.boss)
            {
                moving = true;
                yield return reach.Turn(direction, animator, speed);
                moving = false;
                yield break;
            }
            if (!CanEnter(playerPos + direction))
            {
                if (animator) animator.CrossFadeInFixedTime(Stomp, .06f, 0, .28f);
                yield break;
            }

            if (chase) chase.BeginSlide();
            else TurnManager.@this?.PlayerTurnStartedMoving();
            moving = true;
            if (animator) animator.CrossFadeInFixedTime(Run, .08f, 0, 0f);
            do
            {
                playerPos += direction;
                Vector3 target = TilePosition(playerPos);
                while (player.localPosition != target)
                {
                    player.localPosition = Vector3.MoveTowards(player.localPosition, target, speed * Time.deltaTime);
                    yield return null;
                }

                if (chase && chase.Visit(playerPos)) break;
                if (encounter && encounter.StopsAt(playerPos)) break;
                TileType tile = tileMap.map[playerPos.x, playerPos.y];
                if ((tile & TileType.collectable) != 0)
                    tileMap.CollectCoin(playerPos.x, playerPos.y);
                if ((tile & TileType.water) != 0)
                {
                    if (reach)
                    {
                        if (reach.Cross(playerPos)) continue;
                        yield return reach.Drown();
                        moving = false;
                        yield break;
                    }
                    Moves = 0;
                    break;
                }
                if ((tile & TileType.grass) != 0)
                    break;
            } while (CanEnter(playerPos + direction));

            moving = false;

            if (animator)
                animator.CrossFadeInFixedTime(Idle, .16f, 0, 0f);

            Moves--;
            if (chase)
            {
                yield return chase.EndSlide();
                yield break;
            }

            if (encounter)
            {
                encounter.EndSlide(playerPos);
                yield break;
            }

            if (Coins >= targetCoins &&
                (tileMap.map[playerPos.x, playerPos.y] & TileType.finish) != 0)
            {
                Puzzle1Manager.@this.Finish();
            }
            else if (Moves == 0)
            {
                Puzzle1Manager.@this.Retry();
            }
            else
            {
                TurnManager.@this?.PlayerTurnFinished();
            }
        }

        public Vector3 TilePosition(Vector2Int cell)
        {
            float height = floorHeight + ((tileMap.map[cell.x, cell.y] & TileType.finish) != 0 ? finishPlatformOffset : 0f);
            return new Vector3(cell.x * tileMap.tileSize, height, cell.y * tileMap.tileSize);
        }

        private void LateUpdate()
        {
            player.localRotation = Quaternion.RotateTowards(player.localRotation, facing, turnSpeed * Time.deltaTime);
        }

        private void Update()
        {
            if (PauseMenuController.BlocksInput || moving || (Moves <= 0 && !(wolves && wolves.FreeTurn)) || locked)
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
