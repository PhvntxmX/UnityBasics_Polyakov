using UnityEngine;

public class StarUpgrade : MonoBehaviour
{
    [Header("Settings")]
    [SerializeField] private int starCost = 3;

    private PlayerCollector collector;
    private PlayerHealth health;

    private void Start()
    {
        collector = GetComponent<PlayerCollector>();
        health = GetComponent<PlayerHealth>();
    }

    public void RestoreHealthWithStars()
    {
        if (collector == null || health == null)
            return;

        if (health.CurrentHealth >= health.MaxHealth || health.CurrentHealth <= 0)
        {
            return;
        }

        if (!collector.SpendStars(starCost))
        {
            Debug.Log("Недостаточно звезд");
            return;
        }

        health.RestoreHealth();
    }
}