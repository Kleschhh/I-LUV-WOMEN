using UnityEngine;
namespace Puzzle1
{
    public class Berry : MonoBehaviour, ICollectable
    {
        public void Collect()
        {
            TilePlayer.Moves++;
            gameObject.SetActive(false);
        }
    }
}