using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Puzzle1
{
    public class TurnManager : MonoBehaviour
    {
        public static TurnManager @this;

        [Header("References")]
        [SerializeField] TilePlayer player;
        [SerializeField] CarrotSpawner carrotSpawner;
        [SerializeField] BnuyController bnuys;

        readonly List<TemporaryWall> temporaryWalls =
            new List<TemporaryWall>();

        public int Turn { get; private set; }

        public bool PlayerTurnStarted { get; private set; }
        public bool ProcessingTurn { get; private set; }

        public bool CanPlaceWall =>
            !PlayerTurnStarted &&
            !ProcessingTurn &&
            TilePlayer.Moves > 0 &&
            !TilePlayer.locked;

        void Awake()
        {
            @this = this;

            // Пока кролики не сделают первый ход,
            // игрок не может двигаться.
            TilePlayer.locked = true;
        }

        IEnumerator Start()
        {
            if (!player)
                player = GetComponent<TilePlayer>();

            if (!carrotSpawner)
                carrotSpawner = GetComponent<CarrotSpawner>();

            if (!bnuys)
                bnuys = GetComponent<BnuyController>();

            // Ждём инициализации остальных компонентов.
            yield return null;

            Puzzle1Manager.DisablePlayer();

            // Первый ход кроликов до управления игроком.
            if (bnuys)
                yield return bnuys.ProcessRabbitsTurn();

            if (bnuys && bnuys.RabbitCaughtCarrot)
                yield break;

            // Теперь игрок может начать игру.
            if (TilePlayer.Moves > 0)
                Puzzle1Manager.EnablePlayer();
        }

        public void RegisterTemporaryWall(TemporaryWall wall)
        {
            if (wall && !temporaryWalls.Contains(wall))
                temporaryWalls.Add(wall);
        }

        public void UnregisterTemporaryWall(TemporaryWall wall)
        {
            temporaryWalls.Remove(wall);
        }

        public void PlayerTurnStartedMoving()
        {
            if (ProcessingTurn)
                return;

            PlayerTurnStarted = true;
        }

        public void PlayerTurnFinished()
        {
            if (ProcessingTurn)
                return;

            StartCoroutine(ProcessTurn());
        }

        IEnumerator ProcessTurn()
        {
            ProcessingTurn = true;
            PlayerTurnStarted = false;

            Turn++;

            Puzzle1Manager.DisablePlayer();

            // Временные стены.
            for (int i = temporaryWalls.Count - 1; i >= 0; i--)
            {
                if (!temporaryWalls[i])
                {
                    temporaryWalls.RemoveAt(i);
                    continue;
                }

                temporaryWalls[i].OnPlayerTurnFinished();
            }

            if (carrotSpawner)
                carrotSpawner.OnPlayerTurnFinished();

            // Проверяем, не появилась ли морковка прямо под кроликом.
            if (bnuys && bnuys.CheckRabbitOnCarrot())
            {
                ProcessingTurn = false;
                yield break;
            }

            // Ход кроликов.
            if (bnuys)
                yield return bnuys.ProcessRabbitsTurn();

            // Кролик съел морковку.
            if (bnuys && bnuys.RabbitCaughtCarrot)
            {
                ProcessingTurn = false;
                yield break;
            }

            ProcessingTurn = false;

            if (TilePlayer.Moves > 0)
                Puzzle1Manager.EnablePlayer();
        }

        public void ResetTurns()
        {
            StopAllCoroutines();

            Turn = 0;
            PlayerTurnStarted = false;
            ProcessingTurn = false;
            temporaryWalls.RemoveAll(wall => !wall);
        }

        void OnDestroy()
        {
            if (@this == this)
                @this = null;
        }
    }
}