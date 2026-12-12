using System;
using UnityEngine;
namespace Puzzle1
{
    [Flags]
public enum TileType
{
    none = 0,
    wall = 1,
    grass = 2,
    water = 4,
    finish = 8,
    collectable = 16
}
    public class TileMap : MonoBehaviour
    {
        [NonSerialized] [HideInInspector] public GameObject[,] tileObjects;
        [NonSerialized] public TileType[,] map;
        [HideInInspector] public int xSize, ySize;
        [HideInInspector] public float tileSize;
        [SerializeField] Transform camera;
        void Start()
        {
            float alpha = camera.GetComponent<Camera>().fieldOfView;
            float beta = camera.rotation.eulerAngles.x;
            float angle1 = 90 + alpha / 2 - beta;
            float angle2 = -90 + beta + alpha / 2;
            float h = 1 / (Mathf.Tan(Mathf.Deg2Rad * angle1) + Mathf.Tan(Mathf.Deg2Rad * angle2));
            float b = h * Mathf.Tan(Mathf.Deg2Rad * angle2);
            camera.localPosition = new Vector3(
                (xSize - 1) * tileSize / 2,
                1 + (ySize + 1) * tileSize * h,
                (ySize + 1) * tileSize * b - 1
                );
        }
        public bool InBounds(Vector2Int v)
        {
            Vector2Int v2 = v;
            v2.Clamp(Vector2Int.zero, new Vector2Int(xSize, ySize) - Vector2Int.one);
            return v == v2;
        }
        public void CollectCoin(int n, int m)
        {
            map[n, m] -= map[n, m] & TileType.collectable;
            tileObjects[n, m].GetComponent<ICollectable>().Collect();
        }
    }
    public interface ICollectable
    {
        public abstract void Collect();
    }
}
