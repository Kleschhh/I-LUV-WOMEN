using UnityEngine;

namespace Puzzle1
{
    public class Carrot : MonoBehaviour, ICollectable
    {
        public void Collect()
        {
            BnuyController.SkipNextTurn = true;

            CarrotSpawner.RemoveCarrot();

            Destroy(gameObject);
        }
    }
}