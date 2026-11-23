using UnityEngine;

public class StarCollectible : MonoBehaviour
{
    void OnTriggerEnter(Collider other)
    {
        PlayerCollector collector = other.GetComponent<PlayerCollector>();

        if (collector != null)
        {
            collector.AddStar();
            Destroy(gameObject);
        }
    }
}
