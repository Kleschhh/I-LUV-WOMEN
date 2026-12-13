using UnityEngine;

namespace Puzzle1
{
    public class TemporaryWall : MonoBehaviour
    {
        [SerializeField] GameObject replacementPrefab;
        [SerializeField, Min(1)] int n = 3;

        TileMap tileMap;

        Vector2Int position;

        int moveCounter;
        bool replaced;

        void OnEnable()
        {
            if (TurnManager.@this != null)
                TurnManager.@this.RegisterTemporaryWall(this);
        }

        void Start()
        {
            tileMap = GetComponentInParent<TileMap>();

            Vector3 p = tileMap.transform.InverseTransformPoint(
                transform.position);

            position = new Vector2Int(
                Mathf.RoundToInt(p.x / tileMap.tileSize),
                Mathf.RoundToInt(p.z / tileMap.tileSize));

            if (TurnManager.@this != null)
                TurnManager.@this.RegisterTemporaryWall(this);
        }

        void OnDisable()
        {
            if (TurnManager.@this != null)
                TurnManager.@this.UnregisterTemporaryWall(this);
        }

        public void OnPlayerTurnFinished()
        {
            if (replaced)
                return;

            moveCounter++;

            if (moveCounter >= n)
                ReplaceWall();
        }

        void ReplaceWall()
        {
            replaced = true;

            TurnManager.@this?.UnregisterTemporaryWall(this);

            Vector3 localPosition = new Vector3(
                position.x * tileMap.tileSize,
                transform.localPosition.y,
                position.y * tileMap.tileSize);

            tileMap.ReplaceObject(position, TileType.wall);

            GameObject replacement = Instantiate(
                replacementPrefab,
                tileMap.transform);

            replacement.transform.localPosition = localPosition;

            tileMap.PlaceObject(
                replacement,
                position,
                TileType.grass);
        }
    }
}
