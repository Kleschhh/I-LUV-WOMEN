using System;
using System.Collections.Generic;
using UnityEngine;

namespace Puzzle1
{
    // One entry per accepted input. Level objects are stable identities, mutable data is copied.
    internal sealed class TurnSnapshot
    {
        readonly TileType[,] cells;
        readonly GameObject[,] objects;
        readonly List<GameObject> collectibles = new();
        readonly Motion playerMotion;
        readonly List<Motion> motions = new();
        Action restore;
        bool hasResponse;

        // The last actor to move starts returning first. Slightly overlap the two phases.
        public void BeginResponse() => hasResponse = true;

        public TurnSnapshot(TileMap map, TilePlayer player, Transform hero)
        {
            cells = (TileType[,])map.map.Clone();
            objects = (GameObject[,])map.tileObjects.Clone();
            foreach (var item in objects)
            {
                if (!item || !item.activeSelf) continue;
                collectibles.Add(item);
            }

            var position = player.playerPos;
            int moves = TilePlayer.Moves, coins = TilePlayer.Coins;
            playerMotion = new Motion(hero);
            OnRestore(() => {
                map.map = cells;
                map.tileObjects = objects;
                player.playerPos = position;
                TilePlayer.Coins = coins;
                TilePlayer.Moves = moves;
                foreach (var item in collectibles) if (item) item.SetActive(true);
            });
            // Re-arm conditional pickups only after the previous coin count is in place.
            foreach (var item in collectibles)
                if (item.TryGetComponent<TemporaryCoin>(out var coin)) coin.Capture(this);
        }

        public void OnRestore(Action apply) => restore += apply;

        public void Track(Transform target)
        {
            if (target) motions.Add(new Motion(target));
        }

        public void TrackAll(Transform[] targets)
        {
            if (targets == null) return;
            foreach (var target in targets) Track(target);
        }

        // Record corners and hops only. No frame-by-frame position sampling.
        public void Waypoint(Transform target)
        {
            if (playerMotion.target == target) { playerMotion.Waypoint(); return; }
            foreach (var motion in motions)
                if (motion.target == target) { motion.Waypoint(); return; }
        }

        public void Prepare()
        {
            playerMotion.Prepare();
            foreach (var motion in motions) motion.Prepare();
        }

        public void Scrub(float progress)
        {
            float response = hasResponse ? Mathf.Clamp01(progress / .58f) : progress;
            float slide = hasResponse ? Mathf.Clamp01((progress - .36f) / .64f) : progress;
            playerMotion.Scrub(slide);
            foreach (var motion in motions) motion.Scrub(response);
        }

        public void Restore()
        {
            playerMotion.Restore();
            foreach (var motion in motions) motion.Restore();
            restore();
        }

        sealed class Motion
        {
            public readonly Transform target;
            readonly bool active;
            readonly Vector3 position, scale;
            readonly Quaternion rotation;
            Vector3 from, fromScale;
            Quaternion fromRotation;
            List<Vector3> corners;

            public Motion(Transform target)
            {
                this.target = target;
                active = target.gameObject.activeSelf;
                position = target.localPosition;
                rotation = target.localRotation;
                scale = target.localScale;
            }

            public void Waypoint()
            {
                corners ??= new List<Vector3> { position };
                if (corners[^1] != target.localPosition) corners.Add(target.localPosition);
            }

            public void Prepare()
            {
                from = target.localPosition;
                fromScale = target.gameObject.activeSelf ? target.localScale : Vector3.zero;
                fromRotation = target.localRotation;
                if (corners != null) Waypoint();
                if (active && !target.gameObject.activeSelf)
                {
                    target.localScale = Vector3.zero;
                    target.gameObject.SetActive(true);
                }
            }

            public void Scrub(float t)
            {
                if (!target.gameObject.activeSelf) return;
                Vector3 p = Vector3.Lerp(from, position, t);
                if (corners != null && corners.Count > 1)
                {
                    float step = (1 - t) * (corners.Count - 1);
                    int i = Mathf.Min((int)step, corners.Count - 2);
                    p = Vector3.Lerp(corners[i], corners[i+1], step-i);
                }
                target.SetLocalPositionAndRotation(p, Quaternion.Slerp(fromRotation, rotation, t));
                target.localScale = Vector3.Lerp(fromScale, active ? scale : Vector3.zero, t);
            }

            public void Restore()
            {
                target.SetLocalPositionAndRotation(position, rotation);
                target.localScale = scale;
                target.gameObject.SetActive(active);
            }
        }
    }

    // Keep gameplay decisions repeatable without rewinding the global particle/audio RNG.
    internal struct PuzzleRandom
    {
        UnityEngine.Random.State state;
        bool seeded;
        public int Range(int min, int max)
        {
            if (!seeded)
            {
                state = UnityEngine.Random.state;
                seeded = true;
            }
            var ambient = UnityEngine.Random.state;
            UnityEngine.Random.state = state;
            int result = UnityEngine.Random.Range(min, max);
            state = UnityEngine.Random.state;
            UnityEngine.Random.state = ambient;
            return result;
        }
    }
}
