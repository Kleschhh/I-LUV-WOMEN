using UnityEngine;

public class Coin : MonoBehaviour, ICollectable
{
    public void Collect(TilePlayer player)
    {
        player.coins++;
        Destroy(gameObject);
    }
}
