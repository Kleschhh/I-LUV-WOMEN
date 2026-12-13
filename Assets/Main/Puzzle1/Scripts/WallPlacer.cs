using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;

namespace Puzzle1
{
    public class WallPlacer : MonoBehaviour
    {
        [Header("Prefabs")]
        [SerializeField] GameObject wallPrefab;
        [SerializeField] GameObject markerPrefab;

        [Header("Settings")]
        [SerializeField] Camera gameCamera;
        [SerializeField, Min(0)] int n = 3;
        [SerializeField] TMP_Text wallsLeftText;

        TileMap tileMap;
        TilePlayer player;

        GameObject marker;

        int remainingWalls;
        public int RemainingWalls
        {
            get { return remainingWalls; }
            set
            {
                remainingWalls = value;
                wallsLeftText.text = $"Стены: {remainingWalls}";
            }
        }
        int lastPlacedTurn = -1;

        Vector2Int previewPosition;
        bool previewValid;

        void Start()
        {
            tileMap = GetComponent<TileMap>();
            player = GetComponent<TilePlayer>();

            RemainingWalls = n;

            if (!gameCamera)
                gameCamera = Camera.main;

            if (markerPrefab)
            {
                marker = Instantiate(
                    markerPrefab,
                    tileMap.transform);

                marker.SetActive(false);
            }
        }

        void Update()
        {
            if (PauseMenuController.BlocksInput) return;
            UpdatePreview();

            if (!CanPlace())
                return;

            if (Mouse.current == null ||
                !Mouse.current.rightButton.wasPressedThisFrame)
                return;

            if (previewValid)
                PlaceWall(previewPosition);
        }

        bool CanPlace()
        {
            if (RemainingWalls <= 0)
                return false;

            if (TurnManager.@this == null)
                return false;

            if (!TurnManager.@this.CanPlaceWall)
                return false;

            if (lastPlacedTurn == TurnManager.@this.Turn)
                return false;

            return true;
        }

        void UpdatePreview()
        {
            previewValid = false;

            if (!marker)
                return;

            if (!CanPlace() || Mouse.current == null || !gameCamera)
            {
                marker.SetActive(false);
                return;
            }

            Ray ray = gameCamera.ScreenPointToRay(
                Mouse.current.position.ReadValue());

            if (!Physics.Raycast(ray, out RaycastHit hit))
            {
                marker.SetActive(false);
                return;
            }

            Vector3 blockPosition =
    tileMap.transform.InverseTransformPoint(
        hit.collider.transform.position);

            Vector2Int cell = new Vector2Int(
                Mathf.RoundToInt(blockPosition.x / tileMap.tileSize),
                Mathf.RoundToInt(blockPosition.z / tileMap.tileSize));

            if (!IsValidCell(cell))
            {
                marker.SetActive(false);
                return;
            }

            previewPosition = cell;
            previewValid = true;

            marker.transform.localPosition = new Vector3(
                cell.x * tileMap.tileSize,
                0.03f,
                cell.y * tileMap.tileSize);

            marker.SetActive(true);

            if (!IsValidCell(cell))
            {
                marker.SetActive(false);
                return;
            }

            previewPosition = cell;
            previewValid = true;

            marker.transform.localPosition = new Vector3(
                cell.x * tileMap.tileSize,
                0.03f,
                cell.y * tileMap.tileSize);

            marker.SetActive(true);
        }

        bool IsValidCell(Vector2Int cell)
        {
            if (!tileMap.InBounds(cell))
                return false;

            if (tileMap.map[cell.x, cell.y] != TileType.none && tileMap.map[cell.x, cell.y] != TileType.finish)
                return false;

            if (player && player.playerPos == cell)
                return false;

            // Нельзя ставить стену на метку морковки.
            if (CarrotSpawner.HasMarker &&
                CarrotSpawner.MarkerPosition == cell)
                return false;

            // Нельзя ставить стену на саму морковку.
            if (CarrotSpawner.HasCarrot &&
                CarrotSpawner.CarrotPosition == cell)
                return false;

            return true;
        }

        void PlaceWall(Vector2Int cell)
        {
            if (!IsValidCell(cell))
                return;

            GameObject wall = Instantiate(
                wallPrefab,
                tileMap.transform);

            wall.transform.localPosition = new Vector3(
                cell.x * tileMap.tileSize,
                0f,
                cell.y * tileMap.tileSize);

            tileMap.PlaceObject(
                wall,
                cell,
                TileType.wall);

            RemainingWalls--;

            lastPlacedTurn = TurnManager.@this.Turn;
        }

        void OnDestroy()
        {
            if (marker)
                Destroy(marker);
        }
    }
}