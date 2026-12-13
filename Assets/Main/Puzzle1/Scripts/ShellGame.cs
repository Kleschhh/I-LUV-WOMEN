using Puzzle1;
using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;

public class ShellGame : MonoBehaviour
{
    [SerializeField] GameObject emptyShell, shell, nextStageShell;
    [SerializeField] Transform[] placeHolders;
    [SerializeField] Vector2Int nextStagePlace;
    [SerializeField] GameObject infoMenu;
    [SerializeField] int gamesCount;
    [SerializeField] int[] swapCount;
    [SerializeField] float[] startDelay, swapDelay, swapSpeed;
    EmptyShell[] shells = new EmptyShell[3];
    TileMap tileMap;
    TilePlayer player;
    private void Start()
    {
        tileMap = transform.parent.GetComponent<TileMap>();
        player = transform.parent.GetComponentInChildren<TilePlayer>();
        infoMenu.SetActive(true);
        StartCoroutine(StartGame());
    }
    IEnumerator StartGame()
    {
        yield return new WaitUntil(() => !PauseMenuController.BlocksInput &&
            Keyboard.current?.anyKey.isPressed == true && !Keyboard.current.escapeKey.isPressed);
        infoMenu.SetActive(false);
        StartCoroutine(GameStage());
    }
    IEnumerator GameStage(int gamesLeft = 0)
    {
        shells[0] = Instantiate(shell, placeHolders[0].localPosition, Quaternion.identity, transform).GetComponent<Shell>();
        shells[1] = Instantiate(emptyShell, placeHolders[1].localPosition, Quaternion.identity, transform).GetComponent<EmptyShell>();
        shells[2] = Instantiate(emptyShell, placeHolders[2].localPosition, Quaternion.identity, transform).GetComponent<EmptyShell>();
        EmptyShell trueShell = shells[0];
        Puzzle1Manager.DisablePlayer();
        shells[0].ShowShell();
        shells[1].ShowShell();
        shells[2].ShowShell();
        yield return new WaitForSeconds(startDelay[gamesLeft]);
        for (int i = 0; i < swapCount[gamesLeft]; i++)
        {
            int a = Random.Range(0, 3);
            int b = Random.Range(0, 3);

            if (a == b) b = (b + 1) % 3;
            while (shells[a].transform.localPosition != placeHolders[b].localPosition || shells[b].transform.localPosition != placeHolders[a].position)
            {
                shells[a].transform.localPosition = Vector3.MoveTowards(shells[a].transform.localPosition, placeHolders[b].localPosition, swapSpeed[gamesLeft] * Time.deltaTime);
                shells[b].transform.localPosition = Vector3.MoveTowards(shells[b].transform.localPosition, placeHolders[a].localPosition, swapSpeed[gamesLeft] * Time.deltaTime);
                yield return new WaitForEndOfFrame();
            }
            EmptyShell temp = shells[a];
            shells[a]= shells[b];
            shells[b] = temp;
            yield return new WaitForSeconds(swapDelay[gamesLeft]);
        }
        Vector2Int[] poses = new Vector2Int[3];
        for (int i=0;i<3;i++)
        {
            while (
                tileMap.map[poses[i].x, poses[i].y] != TileType.none 
                || (poses[i].x <= player.startPos.x+1 && 
                poses[i].x >= player.startPos.x-1 && 
                poses[i].y <= player.startPos.y+1 && 
                poses[i].y >= player.startPos.y-1)
                ) 
                poses[i] = new Vector2Int(Random.Range(0, tileMap.xSize), Random.Range(0, tileMap.ySize));
            tileMap.PlaceObject(shells[i].gameObject, poses[i], TileType.collectable);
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
            shells[0].transform.localPosition = Vector3.MoveTowards(shells[0].transform.localPosition, v3poses[0], swapSpeed[gamesLeft] * Time.deltaTime);
            shells[1].transform.localPosition = Vector3.MoveTowards(shells[1].transform.localPosition, v3poses[1], swapSpeed[gamesLeft] * Time.deltaTime);
            shells[2].transform.localPosition = Vector3.MoveTowards(shells[2].transform.localPosition, v3poses[2], swapSpeed[gamesLeft] * Time.deltaTime);
            yield return new WaitForEndOfFrame();
        }
        Puzzle1Manager.EnablePlayer();
        yield return new WaitUntil(() => trueShell == null);
        for (int i = 0; i < 3; i++)
        {
            tileMap.ReplaceObject(poses[i], TileType.collectable);
        }
        if (gamesLeft < gamesCount - 1) 
        {
            EmptyShell nextStage = Instantiate(nextStageShell, new Vector3(nextStagePlace.x,0, nextStagePlace.y), Quaternion.identity, transform).GetComponent<EmptyShell>();
            tileMap.PlaceObject(nextStage.gameObject, nextStagePlace, TileType.collectable);
            yield return new WaitUntil(() => nextStage == null);
            Puzzle1Manager.DisablePlayer();
            StartCoroutine(GameStage(gamesLeft + 1));
        }
    }
}
