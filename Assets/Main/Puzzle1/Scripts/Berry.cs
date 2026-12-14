using UnityEngine;
namespace Puzzle1
{
    public class Berry : MonoBehaviour, ICollectable
    {
        public void Collect()
        {
            TilePlayer.Moves++;
            var level = GetComponentInParent<TilePlayer>();
            if (level) BerryFeedback.Show(level);
            gameObject.SetActive(false);
        }
    }
}