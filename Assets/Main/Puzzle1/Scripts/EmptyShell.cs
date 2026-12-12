using UnityEngine;

namespace Puzzle1
{
    public class EmptyShell : MonoBehaviour, ICollectable
    {
        public virtual void Collect(TilePlayer player) 
        { 
            Destroy(gameObject);
        }
        public virtual void ShowShell() { }
    }
}
