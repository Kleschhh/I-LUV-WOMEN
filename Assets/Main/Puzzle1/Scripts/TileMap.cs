using System;
using UnityEngine;

namespace Puzzle1
{
    public class TileMap : MonoBehaviour
    {
        public enum TileType
        {
            none = 0,
            wall = 1,
            grass = 2,
            finish = 3,

            //collectables
            coin = 4,
            collectable = 4,
            berry = 5
            
        }
        [Serializable]
        public class TileRow
        {
            public TileType[] tiles;
            public TileType this[int index]
            {
                get => tiles[index];
                set => tiles[index] = value;
            }
        }
        public TileRow[] map;
        [SerializeField] Transform tileMapTransform;
        [SerializeField] GameObject[] prefabs;
        [SerializeField] Transform camera;
        [SerializeField] Transform plane;
        [SerializeField] float tileSize = 1;        
        GameObject[,] tileObjects;
        int xSize, ySize;
        void Start()
        {
            xSize = map.Length;
            ySize = map[0].tiles.Length;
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
            plane.localPosition = new Vector3(xSize - 1, -1, ySize - 1) * tileSize / 2;
            plane.localScale = new Vector3(xSize, 1, ySize) * tileSize;
            tileObjects = new GameObject[xSize,ySize];
            for (int i = 0; i < xSize; i++) 
            {
                for (int j = 0; j < ySize; j++) 
                {
                    if (map[i][j]!= TileType.none)
                    {
                        tileObjects[i,j] = Instantiate(prefabs[(int)map[i][j]-1], tileMapTransform);
                        tileObjects[i, j].transform.localPosition = new Vector3(i, 0, j) * tileSize;
                    }
                }
            }
        }
        public bool InBounds(Vector2Int v)
        {
            Vector2Int v2 = v;
            v2.Clamp(Vector2Int.zero, new Vector2Int(xSize, ySize) - Vector2Int.one);
            return v == v2;
        }
        public void CollectCoin(int n, int m, TilePlayer who)
        {
            map[n][m] = TileType.none;
            tileObjects[n, m].GetComponent<ICollectable>().Collect(who);
        }
    }
}
public interface ICollectable
{
    public void Collect(TilePlayer player);
}