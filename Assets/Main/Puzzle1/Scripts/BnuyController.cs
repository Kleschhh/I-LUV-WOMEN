using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Puzzle1
{
    public class BnuyController : MonoBehaviour
    {
        [SerializeField] Transform[] rabbits;
        [SerializeField, Min(.01f)] float speed = 3f;

        public static bool SkipNextTurn;

        public bool RabbitCaughtCarrot { get; private set; }

        TileMap tileMap;
        TilePlayer player;

        static readonly Vector2Int[] Directions =
        {
            Vector2Int.up,
            Vector2Int.down,
            Vector2Int.left,
            Vector2Int.right
        };
        public List<Transform> GetAliveRabbits()
        {
            List<Transform> alive = new List<Transform>();

            foreach (Transform rabbit in rabbits)
            {
                if (rabbit)
                    alive.Add(rabbit);
            }

            return alive;
        }
        void Start()
        {
            tileMap = GetComponent<TileMap>();
            player = GetComponent<TilePlayer>();

            SkipNextTurn = false;

            foreach (Transform rabbit in rabbits)
            {
                if (rabbit)
                    RegisterRabbitOnMap(rabbit);
            }
        }
        public IEnumerator ProcessRabbitsTurn()
        {
            RabbitCaughtCarrot = false;

            if (SkipNextTurn)
            {
                SkipNextTurn = false;
                yield break;
            }

            foreach (Transform rabbit in rabbits)
            {
                if (!TryGetRabbitPosition(rabbit, out _))
                    continue;

                for (int i = 0; i < 2; i++)
                {
                    if (!TryGetRabbitPosition(rabbit, out Vector2Int current))
                        break;

                    if (TryCatchCarrot(current))
                        yield break;

                    if (!TryGetRabbitPosition(rabbit, out current))
                        break;

                    Vector2Int next = ChooseNextCell(
                        current,
                        player.playerPos,
                        rabbit);

                    if (next == current)
                        break;

                    yield return MoveRabbit(rabbit, next);

                    // Кролика могли уничтожить во время движения.
                    if (!TryGetRabbitPosition(rabbit, out _))
                        break;

                    if (RabbitCaughtCarrot)
                        yield break;
                }
            }
        }
        bool TryCatchCarrot(Vector2Int position)
        {
            if (!CarrotSpawner.HasCarrot ||
                position != CarrotSpawner.CarrotPosition)
                return false;

            CatchCarrot();
            return true;
        }
        Vector2Int GetPosition(Transform rabbit)
        {
            if (!rabbit)
                return new Vector2Int(-1, -1);

            try
            {
                Vector3 p = tileMap.transform.InverseTransformPoint(rabbit.position);

                return new Vector2Int(
                    Mathf.RoundToInt(p.x / tileMap.tileSize),
                    Mathf.RoundToInt(p.z / tileMap.tileSize));
            }
            catch (MissingReferenceException)
            {
                return new Vector2Int(-1, -1);
            }
        }
        bool IsRabbitAt(Vector2Int position, Transform except)
        {
            foreach (Transform rabbit in rabbits)
            {
                if (!TryGetRabbitPosition(rabbit, out Vector2Int rabbitPos))
                    continue;

                if (rabbit == except)
                    continue;

                if (rabbitPos == position)
                    return true;
            }

            return false;
        }
        bool TryGetRabbitPosition(Transform rabbit, out Vector2Int position)
        {
            position = new Vector2Int(-1, -1);

            if (!rabbit)
                return false;

            try
            {
                position = GetPosition(rabbit);

                return tileMap.InBounds(position);
            }
            catch (MissingReferenceException)
            {
                return false;
            }
        }
        Vector2Int ChooseNextCell(Vector2Int current, Vector2Int playerPos, Transform rabbit)
        {
            bool chasingCarrot =
                CarrotSpawner.HasCarrot ||
                CarrotSpawner.HasMarker;

            List<Vector2Int> available = new List<Vector2Int>();

            int oldDistance =
                Mathf.Abs(current.x - playerPos.x) +
                Mathf.Abs(current.y - playerPos.y);

            foreach (Vector2Int dir in Directions)
            {
                Vector2Int next = current + dir;

                if (!tileMap.InBounds(next))
                    continue;

                // Не заходим на стены.
                if ((tileMap.map[next.x, next.y] & TileType.wall) != 0)
                    continue;

                // Не заходим на игрока.
                if (next == playerPos)
                    continue;

                // Не заходим на другого кролика.
                if (IsRabbitAt(next, rabbit))
                    continue;

                int newDistance =
                    Mathf.Abs(next.x - playerPos.x) +
                    Mathf.Abs(next.y - playerPos.y);

                // Без морковки нельзя приближаться к игроку.
                // При преследовании морковки это ограничение снимается.
                if (!chasingCarrot && newDistance < oldDistance)
                    continue;

                available.Add(next);
            }

            // Если все соседние клетки заняты или заблокированы,
            // кролик физически не может двигаться.
            if (available.Count == 0)
                return current;

            // Преследование морковки.
            if (chasingCarrot)
            {
                Vector2Int target = CarrotSpawner.HasCarrot
                    ? CarrotSpawner.CarrotPosition
                    : CarrotSpawner.MarkerPosition;

                int bestDistance = int.MaxValue;
                List<Vector2Int> bestCells = new List<Vector2Int>();

                foreach (Vector2Int cell in available)
                {
                    int distance = GetPathDistance(
                        cell,
                        target,
                        playerPos,
                        rabbit);

                    if (distance < bestDistance)
                    {
                        bestDistance = distance;
                        bestCells.Clear();
                        bestCells.Add(cell);
                    }
                    else if (distance == bestDistance)
                    {
                        bestCells.Add(cell);
                    }
                }

                // Если путь существует, выбираем лучший шаг.
                if (bestCells.Count > 0 && bestDistance != int.MaxValue)
                {
                    return bestCells[Random.Range(0, bestCells.Count)];
                }

                // Если путь к морковке недоступен,
                // всё равно делаем шаг.
                return available[Random.Range(0, available.Count)];
            }

            // Если морковки нет, стараемся уйти с линии игрока.
            bool sameX = current.x == playerPos.x;
            bool sameY = current.y == playerPos.y;

            List<Vector2Int> preferredCells = new List<Vector2Int>();

            foreach (Vector2Int cell in available)
            {
                bool breaksLine = true;

                if (sameX && cell.x == playerPos.x)
                    breaksLine = false;

                if (sameY && cell.y == playerPos.y)
                    breaksLine = false;

                if (breaksLine)
                    preferredCells.Add(cell);
            }

            if (preferredCells.Count > 0)
                available = preferredCells;

            // Обязательно выбираем клетку, если есть возможность.
            return available[Random.Range(0, available.Count)];
        }
        int GetPathDistance(Vector2Int start, Vector2Int target, Vector2Int playerPos, Transform rabbit)
        {
            if (start == target)
                return 0;

            int[,] distances = new int[tileMap.xSize, tileMap.ySize];

            for (int x = 0; x < tileMap.xSize; x++)
                for (int y = 0; y < tileMap.ySize; y++)
                    distances[x, y] = -1;

            Queue<Vector2Int> queue = new Queue<Vector2Int>();

            queue.Enqueue(start);
            distances[start.x, start.y] = 0;

            while (queue.Count > 0)
            {
                Vector2Int current = queue.Dequeue();

                foreach (Vector2Int dir in Directions)
                {
                    Vector2Int next = current + dir;

                    if (!tileMap.InBounds(next))
                        continue;

                    if (distances[next.x, next.y] != -1)
                        continue;

                    if (next == playerPos)
                        continue;

                    if ((tileMap.map[next.x, next.y] & TileType.wall) != 0)
                        continue;

                    if (IsRabbitAt(next, rabbit))
                        continue;

                    distances[next.x, next.y] =
                        distances[current.x, current.y] + 1;

                    if (next == target)
                        return distances[next.x, next.y];

                    queue.Enqueue(next);
                }
            }

            return int.MaxValue;
        }
        IEnumerator MoveRabbit(Transform rabbit, Vector2Int next)
        {
            if (!TryGetRabbitPosition(rabbit, out Vector2Int oldPosition))
                yield break;

            Vector3 target;

            try
            {
                target = tileMap.transform.TransformPoint(
                    new Vector3(
                        next.x * tileMap.tileSize,
                        rabbit.localPosition.y,
                        next.y * tileMap.tileSize));
            }
            catch (MissingReferenceException)
            {
                yield break;
            }

            RemoveRabbitFromMap(rabbit, oldPosition);

            while (rabbit)
            {
                try
                {
                    if (Vector3.Distance(rabbit.position, target) <= 0.01f)
                        break;

                    rabbit.position = Vector3.MoveTowards(
                        rabbit.position,
                        target,
                        speed * Time.deltaTime);
                }
                catch (MissingReferenceException)
                {
                    yield break;
                }

                yield return null;
            }

            if (!rabbit)
                yield break;

            rabbit.position = target;

            TryCatchCarrot(next);

            if (!rabbit)
                yield break;

            PutRabbitOnMap(rabbit, next);
        }
        public void RabbitCaughtByPlayer(Transform rabbit)
        {
            if (!rabbit)
                return;

            GameObject rabbitObject = rabbit.gameObject;
            Vector2Int pos = GetPosition(rabbit);

            // Удаляем кролика из массива.
            for (int i = 0; i < rabbits.Length; i++)
            {
                if (rabbits[i] == rabbit)
                    rabbits[i] = null;
            }

            // Очищаем клетку, только если в ней всё ещё этот кролик.
            if (tileMap.InBounds(pos) &&
                tileMap.tileObjects[pos.x, pos.y] == rabbitObject)
            {
                tileMap.map[pos.x, pos.y] &= ~TileType.collectable;
                tileMap.tileObjects[pos.x, pos.y] = null;
            }

            Destroy(rabbitObject);
        }
        void RegisterRabbitOnMap(Transform rabbit)
        {
            if (!rabbit)
                return;

            Vector2Int pos = GetPosition(rabbit);

            if (!tileMap.InBounds(pos))
                return;

            tileMap.map[pos.x, pos.y] |= TileType.collectable;
            tileMap.tileObjects[pos.x, pos.y] = rabbit.gameObject;
        }
        void RemoveRabbitFromMap(Transform rabbit, Vector2Int pos)
        {
            if (!rabbit)
                return;

            if (!tileMap.InBounds(pos))
                return;

            tileMap.map[pos.x, pos.y] &= ~TileType.collectable;

            if (tileMap.tileObjects[pos.x, pos.y] == rabbit.gameObject)
                tileMap.tileObjects[pos.x, pos.y] = null;
        }
        void PutRabbitOnMap(Transform rabbit, Vector2Int pos)
        {
            if (!rabbit)
                return;

            if (!tileMap.InBounds(pos))
                return;

            tileMap.map[pos.x, pos.y] |= TileType.collectable;
            tileMap.tileObjects[pos.x, pos.y] = rabbit.gameObject;
        }
        public bool CheckRabbitOnCarrot()
        {
            if (!CarrotSpawner.HasCarrot)
                return false;

            foreach (Transform rabbit in rabbits)
            {
                if (!TryGetRabbitPosition(rabbit, out Vector2Int pos))
                    continue;

                if (pos == CarrotSpawner.CarrotPosition)
                {
                    CatchCarrot();
                    return true;
                }
            }

            return false;
        }
        void CatchCarrot()
        {
            if (!CarrotSpawner.HasCarrot || RabbitCaughtCarrot)
                return;

            Vector2Int pos = CarrotSpawner.CarrotPosition;

            RabbitCaughtCarrot = true;

            if (tileMap.InBounds(pos))
            {
                GameObject obj = tileMap.tileObjects[pos.x, pos.y];

                if (obj && obj.GetComponent<Carrot>())
                {
                    Destroy(obj);
                }

                tileMap.map[pos.x, pos.y] &= ~TileType.collectable;
                tileMap.tileObjects[pos.x, pos.y] = null;
            }

            CarrotSpawner.RemoveCarrot();

            if (Puzzle1Manager.@this != null)
                Puzzle1Manager.@this.Retry();
        }
    }
}