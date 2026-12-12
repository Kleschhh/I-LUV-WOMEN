using Puzzle1;
using System.Collections;
using UnityEngine;

public class ShellGame : MonoBehaviour
{
    [SerializeField] GameObject emptyShell, shell;
    [SerializeField] Transform[] plaseHolders;
    [SerializeField] int coins, moves, swapCount;
    [SerializeField] float startDelay, swapDelay, swapSpeed;
    EmptyShell[] shells = new EmptyShell[3];
    TileMap tileMap;
    TilePlayer player;
    private void Start()
    {
        tileMap = transform.parent.GetComponent<TileMap>();
        player = transform.parent.GetComponentInChildren<TilePlayer>();
        shells[0] = Instantiate(shell, plaseHolders[0].localPosition, Quaternion.identity, transform).GetComponent<Shell>();
        shells[1] = Instantiate(emptyShell, plaseHolders[1].localPosition, Quaternion.identity, transform).GetComponent<EmptyShell>();
        shells[2] = Instantiate(emptyShell, plaseHolders[2].localPosition, Quaternion.identity, transform).GetComponent<EmptyShell>();
        StartCoroutine(StartGame());
    }
    IEnumerator StartGame()
    {
        Puzzle1Manager.DisablePlayer();
        shells[0].ShowShell();
        shells[1].ShowShell();
        shells[2].ShowShell();
        yield return new WaitForSeconds(startDelay);
        for (int i = 0; i < swapCount; i++)
        {
            int a = Random.Range(0, 3);
            int b = Random.Range(0, 3);

            if (a == b) b = (b + 1) % 3;
            while (shells[a].transform.localPosition != plaseHolders[b].localPosition || shells[b].transform.localPosition != plaseHolders[a].position)
            {
                shells[a].transform.localPosition = Vector3.MoveTowards(shells[a].transform.localPosition, plaseHolders[b].localPosition, swapSpeed * Time.deltaTime);
                shells[b].transform.localPosition = Vector3.MoveTowards(shells[b].transform.localPosition, plaseHolders[a].localPosition, swapSpeed * Time.deltaTime);
                yield return new WaitForEndOfFrame();
            }
            EmptyShell temp = shells[a];
            shells[a]= shells[b];
            shells[b] = temp;
            yield return new WaitForSeconds(swapDelay);
        }
        Vector2Int[] poses = new Vector2Int[3];
        for (int i=0;i<3;i++)
        {
            while (tileMap.map[poses[i].x, poses[i].y] != TileType.none || poses[i] == player.startPos) 
                poses[i] = new Vector2Int(Random.Range(0, tileMap.xSize), Random.Range(0, tileMap.ySize));
            tileMap.map[poses[i].x, poses[i].y] = TileType.collectable;
            tileMap.tileObjects[poses[i].x, poses[i].y] = shells[i].gameObject;
        }
        Vector3[] v3poses =
        {
            new Vector3(poses[0].x, 0, poses[0].y) * tileMap.tileSize,
            new Vector3(poses[1].x, 0, poses[1].y) * tileMap.tileSize,
            new Vector3(poses[2].x, 0, poses[2].y) * tileMap.tileSize
        };

        while (
                shells[0].transform.localPosition != v3poses[0] ||
                shells[1].transform.localPosition != v3poses[1] ||
                shells[2].transform.localPosition != v3poses[2])
        {
            shells[0].transform.localPosition = Vector3.MoveTowards(shells[0].transform.localPosition, v3poses[0], swapSpeed * Time.deltaTime);
            shells[1].transform.localPosition = Vector3.MoveTowards(shells[1].transform.localPosition, v3poses[1], swapSpeed * Time.deltaTime);
            shells[2].transform.localPosition = Vector3.MoveTowards(shells[2].transform.localPosition, v3poses[2], swapSpeed * Time.deltaTime);
            yield return new WaitForEndOfFrame();
        }
        Puzzle1Manager.EnablePlayer();
    }
}
