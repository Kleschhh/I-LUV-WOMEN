using UnityEngine;

namespace Puzzle1
{
    public class Bnuy : MonoBehaviour, ICollectable
    {
        public void Collect()
        {
            TilePlayer.Coins++;
            BnuyController controller = GetComponentInParent<BnuyController>();

            if (controller != null)
                controller.RabbitCaughtByPlayer(transform);
            else Destroy(gameObject);
        }
    }
}
