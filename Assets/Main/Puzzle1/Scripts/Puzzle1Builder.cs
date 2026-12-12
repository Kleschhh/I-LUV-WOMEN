using UnityEngine;
using System.Linq;
using System.Collections.Generic;
using System;
namespace Puzzle1
{
    public class Puzzle1Builder : MonoBehaviour
    {
        TileMap tileMap;
        TilePlayer player;
        [SerializeField] int startMoves, targetCoins;
        [SerializeField] int xSize, ySize;
        [SerializeField] Transform tileMapTransform;
        [SerializeField] float tileSize;
        [SerializeField] Vector2Int startPos;
        [SerializeField] bool startDisabled;
        private void Awake()
        {
            tileMap = GetComponent<TileMap>();
            player = GetComponent<TilePlayer>();
            tileMap.xSize = xSize;
            tileMap.ySize = ySize;
            tileMap.tileSize = tileSize;
            tileMap.map = new TileType[xSize, ySize];
            tileMap.tileObjects = new GameObject[xSize, ySize];
            player.startMoves = startMoves;
            player.targetCoins = targetCoins;
            player.startPos = startPos;
            TilePlayer.locked = startDisabled;
            for (int i = 0; i < tileMapTransform.childCount; i++) 
            {
                Transform child = tileMapTransform.GetChild(i);
                if (child.tag=="Untagged") continue;
                Vector3 pos = child.transform.localPosition / tileSize;
                Vector2Int posInt = new Vector2Int(Mathf.RoundToInt(pos.x), Mathf.RoundToInt(pos.z));
                switch (child.tag)
                {
                    case "Puzzle1Wall":
                        tileMap.map[posInt.x, posInt.y] |= TileType.wall;
                        break;
                    case "Puzzle1Collectable":
                        tileMap.map[posInt.x, posInt.y] |= TileType.collectable;
                        tileMap.tileObjects[posInt.x, posInt.y] = child.gameObject;
                        break;
                    case "Puzzle1Finish":
                        tileMap.map[posInt.x, posInt.y] |= TileType.finish;
                        break;
                    case "Puzzle1Grass":
                        tileMap.map[posInt.x, posInt.y] |= TileType.grass;
                        break;
                    case "Puzzle1Water":
                        tileMap.map[posInt.x, posInt.y] |= TileType.water;
                        break;
                }
            }
            Destroy(this);
        }
    }
}