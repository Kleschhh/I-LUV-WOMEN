using System.Collections.Generic;
using UnityEngine;

namespace Puzzle1
{
    public class CarrotSpawner : MonoBehaviour
    {
        [SerializeField] GameObject carrotPrefab;
        [SerializeField] GameObject markerPrefab;
        [SerializeField, Min(1)] int n = 3;

        public static Vector2Int CarrotPosition { get; private set; }
        public static bool HasCarrot { get; private set; }

        public static Vector2Int MarkerPosition { get; private set; }
        public static bool HasMarker { get; private set; }
        [SerializeField, Min(1)] int minRabbitDistance = 5;

        BnuyController bnuys;
        TileMap tileMap;
        TilePlayer player;

        GameObject marker;
        int moveCounter;

        void Awake()
        {
            HasCarrot = false;
            HasMarker = false;
            moveCounter = 0;
        }

        void Start()
        {
            tileMap = GetComponent<TileMap>();
            player = GetComponent<TilePlayer>();
            bnuys = GetComponent<BnuyController>();
        }
        List<Vector2Int> GetAvailableCells()
        {
            List<Vector2Int> cells = new List<Vector2Int>();

            Vector2Int playerPosition = player.playerPos;

            for (int x = 0; x < tileMap.xSize; x++)
            {
                for (int y = 0; y < tileMap.ySize; y++)
                {
                    Vector2Int cell = new Vector2Int(x, y);

                    if (cell == playerPosition)
                        continue;

                    TileType type = tileMap.map[x, y];

                    if (type == TileType.none || type == TileType.finish)
                        cells.Add(cell);
                }
            }

            return cells;
        }

        Vector2Int ChooseMarkerPosition(List<Vector2Int> cells)
        {
            if (cells.Count == 0)
                return new Vector2Int(-1, -1);

            List<Transform> rabbits = bnuys.GetAliveRabbits();

            List<Vector2Int> safeCells = new List<Vector2Int>();

            int bestDistance = -1;
            List<Vector2Int> bestCells = new List<Vector2Int>();

            foreach (Vector2Int cell in cells)
            {
                int minDistance = int.MaxValue;

                foreach (Transform rabbit in rabbits)
                {
                    if (!rabbit)
                        continue;

                    Vector3 local = tileMap.transform.InverseTransformPoint(
                        rabbit.position);

                    Vector2Int rabbitPos = new Vector2Int(
                        Mathf.RoundToInt(local.x / tileMap.tileSize),
                        Mathf.RoundToInt(local.z / tileMap.tileSize));

                    int distance = GetPathDistance(rabbitPos, cell);

                    minDistance = Mathf.Min(minDistance, distance);
                }

                if (rabbits.Count == 0)
                    minDistance = int.MaxValue;

                if (minDistance >= minRabbitDistance)
                    safeCells.Add(cell);

                if (minDistance > bestDistance)
                {
                    bestDistance = minDistance;
                    bestCells.Clear();
                    bestCells.Add(cell);
                }
                else if (minDistance == bestDistance)
                {
                    bestCells.Add(cell);
                }
            }

            // Сначала выбираем клетки на расстоянии минимум 5 ходов.
            if (safeCells.Count > 0)
                return safeCells[Random.Range(0, safeCells.Count)];

            // Если таких клеток нет — выбираем максимально удалённую.
            if (bestCells.Count > 0)
                return bestCells[Random.Range(0, bestCells.Count)];

            return new Vector2Int(-1, -1);
        }

        int GetPathDistance(Vector2Int start, Vector2Int target)
        {
            if (!tileMap.InBounds(start) || !tileMap.InBounds(target))
                return -1;

            if (start == target)
                return 0;

            int[,] distances = new int[tileMap.xSize, tileMap.ySize];

            for (int x = 0; x < tileMap.xSize; x++)
                for (int y = 0; y < tileMap.ySize; y++)
                    distances[x, y] = -1;

            Queue<Vector2Int> queue = new Queue<Vector2Int>();

            queue.Enqueue(start);
            distances[start.x, start.y] = 0;

            Vector2Int[] directions =
            {
        Vector2Int.up,
        Vector2Int.down,
        Vector2Int.left,
        Vector2Int.right
    };

            while (queue.Count > 0)
            {
                Vector2Int current = queue.Dequeue();

                foreach (Vector2Int dir in directions)
                {
                    Vector2Int next = current + dir;

                    if (!tileMap.InBounds(next))
                        continue;

                    if (distances[next.x, next.y] != -1)
                        continue;

                    if ((tileMap.map[next.x, next.y] & TileType.wall) != 0)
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

        public void OnPlayerTurnFinished()
        {
            // Если уже есть метка, создаём морковку.
            if (HasMarker)
            {
                SpawnCarrot();
                return;
            }

            // Пока морковка существует, новую метку не создаём.
            if (HasCarrot)
                return;

            moveCounter++;

            if (moveCounter >= n)
            {
                moveCounter = 0;
                CreateMarker();
            }
        }

        void CreateMarker()
        {
            List<Vector2Int> cells = GetAvailableCells();

            if (cells.Count == 0)
                return;

            MarkerPosition = ChooseMarkerPosition(cells);

            if (MarkerPosition.x < 0)
                return;

            HasMarker = true;

            if (markerPrefab)
            {
                marker = Instantiate(markerPrefab, tileMap.transform);

                marker.transform.localPosition = new Vector3(
                    MarkerPosition.x * tileMap.tileSize,
                    0.05f,
                    MarkerPosition.y * tileMap.tileSize);
            }
        }

        void SpawnCarrot()
        {
            if (marker)
                Destroy(marker);

            marker = null;

            TileType type = tileMap.map[
                MarkerPosition.x,
                MarkerPosition.y];

            bool rabbitOnCell = false;

            if (tileMap.tileObjects[MarkerPosition.x, MarkerPosition.y] != null)
            {
                rabbitOnCell =
                    tileMap.tileObjects[MarkerPosition.x, MarkerPosition.y]
                    .GetComponent<Bnuy>() != null;
            }

            if (type != TileType.none &&
                type != TileType.finish &&
                !rabbitOnCell)
            {
                HasMarker = false;
                return;
            }

            GameObject carrot = Instantiate(
                carrotPrefab,
                tileMap.transform);

            carrot.transform.localPosition = new Vector3(
                MarkerPosition.x * tileMap.tileSize,
                0f,
                MarkerPosition.y * tileMap.tileSize);

            tileMap.PlaceObject(
                carrot,
                MarkerPosition,
                TileType.collectable);

            CarrotPosition = MarkerPosition;

            HasCarrot = true;
            HasMarker = false;
        }

        public static void RemoveCarrot()
        {
            HasCarrot = false;
        }
    }
}