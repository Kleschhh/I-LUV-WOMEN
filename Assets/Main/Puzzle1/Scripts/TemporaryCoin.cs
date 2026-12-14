using Puzzle1;
using System.Collections;
using UnityEngine;

namespace Puzzle1
{
    public class TemporaryCoin : MonoBehaviour, ICollectable
    {
        bool ready = false;
        [SerializeField] int coinsCount;
        internal void Capture(TurnSnapshot snapshot)
        {
            bool visible = ready;
            snapshot.OnRestore(() => {
                StopAllCoroutines();
                ready = visible;
                transform.GetChild(0).gameObject.SetActive(ready);
                if (isActiveAndEnabled && !ready) StartCoroutine(WaitToAppear());
            });
        }
        void OnEnable()
        {
            transform.GetChild(0).gameObject.SetActive(ready);
            if (!ready) StartCoroutine(WaitToAppear());
        }
        public void Collect()
        {
            if (ready) TilePlayer.Coins++;
            gameObject.SetActive(false);
        }
        IEnumerator WaitToAppear()
        {
            yield return new WaitUntil(() => TilePlayer.Coins >= coinsCount);
            ready = true;
            transform.GetChild(0).gameObject.SetActive(true);
        }

    }
}
