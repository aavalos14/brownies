
using UnityEngine;

public class Thorn : MonoBehaviour
{
    private void OnTriggerEnter2D(Collider2D other)
    {
        PlayerLastPosition player =
            other.GetComponentInParent<PlayerLastPosition>();

        if (player != null)
        {
            player.ResetPosition();
        }
    }
}
