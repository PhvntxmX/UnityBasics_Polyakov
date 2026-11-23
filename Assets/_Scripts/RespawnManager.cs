using System.Collections;
using UnityEngine;

public class RespawnManager : MonoBehaviour
{
    [Header("Respawn")]
    [SerializeField] private float respawnDelay = 1.5f;

    private Rigidbody rb;
    private PlayerController playerMovement;
    private PlayerHealth playerHealth;

    private Vector3 initialPosition;
    private Vector3 checkpointPosition;

    private bool isRespawning;

    void Start()
    {
        rb = GetComponent<Rigidbody>();
        playerMovement = GetComponent<PlayerController>();
        playerHealth = GetComponent<PlayerHealth>();

        initialPosition = transform.position;
        checkpointPosition = initialPosition;
    }

    public void SetCheckpoint(Vector3 newPosition)
    {
        checkpointPosition = newPosition;

        Debug.Log("Контрольная точка активирована!");
    }

    public void Respawn()
    {
        if (isRespawning)
            return;

        StartCoroutine(RespawnRoutine());
    }

    private IEnumerator RespawnRoutine()
    {
        isRespawning = true;

        playerMovement.enabled = false;

        rb.linearVelocity = Vector3.zero;
        rb.angularVelocity = Vector3.zero;
        rb.isKinematic = true;

        Debug.Log("Возрождение через " + respawnDelay + " сек.");

        yield return new WaitForSeconds(respawnDelay);

        rb.position = checkpointPosition;
        transform.position = checkpointPosition;

        rb.isKinematic = false;
        rb.linearVelocity = Vector3.zero;
        rb.angularVelocity = Vector3.zero;

        Physics.SyncTransforms();

        playerHealth.RestoreHealth();

        playerMovement.enabled = true;

        isRespawning = false;

        Debug.Log("Игрок возродился!");
    }
}
