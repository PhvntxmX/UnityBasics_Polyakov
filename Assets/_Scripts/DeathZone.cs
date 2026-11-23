using UnityEngine;

public class DeathZone : MonoBehaviour
{
    private PlayerHealth player;

    void OnTriggerEnter(Collider other)
    {
        player = other.GetComponent<PlayerHealth>();
        if (player != null)
        {
            player.TakeDamage(1000);
        }
    }
}
