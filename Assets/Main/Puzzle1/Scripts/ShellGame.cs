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
    private void Start()
    {
        tileMap = GetComponent<TileMap>();
        Puzzle1Manager.DisablePlayer();
        shells[0] = Instantiate(shell, plaseHolders[0].position, Quaternion.identity).GetComponent<Shell>();
        shells[1] = Instantiate(emptyShell, plaseHolders[1].position, Quaternion.identity).GetComponent<EmptyShell>();
        shells[2] = Instantiate(emptyShell, plaseHolders[2].position, Quaternion.identity).GetComponent<EmptyShell>();
    }
    void ShowShells()
    {
        shells[0].ShowShell();
        shells[1].ShowShell();
        shells[2].ShowShell();
    }
    IEnumerator StartGame()
    {
        ShowShells();
        yield return new WaitForSeconds(startDelay);
        for (int i = 0; i < swapCount; i++)
        {
            int a = Random.Range(1, 4);
            int b = Random.Range(1, 4);
            if (a == b) b = (b + 1) % 3;
            while (shells[a].transform.position != plaseHolders[b].position&& shells[b].transform.position != plaseHolders[a].position)
            {
                shells[a].transform.position = Vector3.MoveTowards(shells[a].transform.position, plaseHolders[b].position, swapSpeed * Time.deltaTime);
                shells[b].transform.position = Vector3.MoveTowards(shells[b].transform.position, plaseHolders[a].position, swapSpeed * Time.deltaTime);
                yield return new WaitForEndOfFrame();
            }
            EmptyShell temp = shells[a];
            shells[a]= shells[b];
            shells[b] = temp;
            yield return new WaitForSeconds(swapDelay);
        }
        Vector2Int[] poses = new Vector2Int[3];
        for(int i=0;i<3;i++)
        {
            while (tileMap.map[poses[0].x, poses[0].y]!=TileType.none)
            {
                poses[0] = new Vector2Int(Random.Range(0, tileMap.xSize), Random.Range(0, tileMap.ySize));
            }
            tileMap.map[poses[0].x, poses[0].y] = TileType.collectable;
        }
    }
}
