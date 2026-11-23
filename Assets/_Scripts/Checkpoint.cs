using UnityEngine;

public class Checkpoint : MonoBehaviour
{
    [Header("Checkpoint")]
    [SerializeField] private Vector3 spawnOffset = new Vector3(0f, 1f, 0f);

    private void OnTriggerEnter(Collider other)
    {
        RespawnManager respawn = other.GetComponent<RespawnManager>();

        if (respawn != null)
        {
            Vector3 spawnPosition = transform.position + spawnOffset;

            respawn.SetCheckpoint(spawnPosition);
        }
    }
}
