using UnityEngine;
namespace Puzzle1
{
    public class Coin : MonoBehaviour, ICollectable
    {
        public void Collect()
        {
            TilePlayer.Coins++;
            gameObject.SetActive(false);
        }
    }
}
