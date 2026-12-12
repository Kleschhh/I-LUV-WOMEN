using UnityEngine;
namespace Puzzle1
{
    public class Shell : EmptyShell
    {
        [SerializeField] int coins, moves;
        [SerializeField] private Animator animator;
        public override void Collect(TilePlayer player)
        {
            player.Coins += coins;
            player.Moves += moves;
            Destroy(gameObject);
        }
        public override void ShowShell()
        {
            animator.SetTrigger("Show");
        }
    }
}