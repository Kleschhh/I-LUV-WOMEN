using UnityEngine;

namespace Puzzle1
{
    public class EmptyShell : MonoBehaviour, ICollectable
    {
        public virtual void Collect(TilePlayer player) { }
        public virtual void ShowShell() { }
    }
}
