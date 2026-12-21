using UnityEngine;

public class TrapDamage : MonoBehaviour
{
    [SerializeField] private int damage = 1;

    private void OnTriggerStay(Collider other)
    {
        PlayerHealth health = other.GetComponent<PlayerHealth>();

        if (health != null)
        {
            health.TakeDamage(damage, transform);
        }
    }
}
