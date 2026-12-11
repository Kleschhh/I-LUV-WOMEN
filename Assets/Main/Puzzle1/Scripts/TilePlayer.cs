using Puzzle1;
using System.Collections;
using UnityEngine;
using static Puzzle1.TileMap;

public class TilePlayer : MonoBehaviour
{
    [SerializeField] TileMap tileMap;
    [SerializeField] int targetCoins, startMoves;
    [SerializeField] Vector2Int startPos;
    [SerializeField] Transform player;
    [SerializeField] float speed;
    Vector2Int playerPos;
    public int coins;
    public int moves;
    private void Start()
    {
        moves = startMoves;
        playerPos = startPos;
        player.localPosition = XYToXZVector(startPos);
    }
    public IEnumerator MovePlayer(Vector2Int direction)
    {
        bool stop = false;
        while (!stop)
        {
            playerPos += direction;
            if (!tileMap.InBounds(playerPos))
            {
                playerPos -= direction;
                break;
            }
            
            switch (tileMap.map[playerPos.x][playerPos.y])
            {
                case TileType.grass:
                    stop = true;
                    break;
                case TileType.wall:
                    playerPos -= direction;
                    stop = true;
                    break;
            }
            Vector3 target = XYToXZVector(playerPos);
            while (player.localPosition != target)
            {
                player.localPosition = Vector3.MoveTowards(player.localPosition, target, speed * Time.deltaTime);
                yield return new WaitForEndOfFrame();
            }
            if (tileMap.map[playerPos.x][playerPos.y] >= TileType.collectable)
                tileMap.CollectCoin(playerPos.x, playerPos.y, this);
        }
        if (coins == targetCoins && tileMap.map[playerPos.x][playerPos.y] == TileType.finish)
            Finish();
        move = null;
    }
    Vector3 XYToXZVector(Vector2 v, float y = 0)
    {
        return new Vector3(v.x, y, v.y);
    }
    void Finish()
    {
        Debug.Log("FINISHH");
        enabled = false;
    }
    Coroutine move;
    private void Update()
    {
        if (move == null && moves > 0) 
        {
            Vector2Int direction = default;
            if (Input.GetKeyDown(KeyCode.W)) direction = Vector2Int.up;
            else if (Input.GetKeyDown(KeyCode.A)) direction = Vector2Int.left;
            else if (Input.GetKeyDown(KeyCode.S)) direction = Vector2Int.down;
            else if (Input.GetKeyDown(KeyCode.D)) direction = Vector2Int.right;
            if (direction != default)
            {
                move = StartCoroutine(MovePlayer(direction));
                moves--;
            }
        }
    }
}
