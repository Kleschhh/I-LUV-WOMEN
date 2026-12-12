using Puzzle1;
using System.Collections;
using UnityEngine;

namespace Puzzle1
{
    public class TemporaryCoin : MonoBehaviour, ICollectable
    {
        bool ready = false;
        [SerializeField] int coinsCount;
        void Start()
        {
            transform.GetChild(0).gameObject.SetActive(false);
            StartCoroutine(WaitToAppear());
        }
        public void Collect()
        {
            if (ready) TilePlayer.Coins++;
            Destroy(gameObject);
        }
        IEnumerator WaitToAppear()
        {
            yield return new WaitUntil(() => TilePlayer.Coins >= coinsCount);
            ready = true;
            transform.GetChild(0).gameObject.SetActive(true);
        }

    }
}
