using UnityEngine;

public class Berry : MonoBehaviour, ICollectable
{
    public void Collect(TilePlayer player)
    {
        player.moves++;
        Destroy(gameObject);
    }
}
