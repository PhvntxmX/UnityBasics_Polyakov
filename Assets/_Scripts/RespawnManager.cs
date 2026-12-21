using System.Collections;
using UnityEngine;

public class RespawnManager : MonoBehaviour
{
    [Header("Respawn")]
    [SerializeField] private float respawnDelay = 1.5f;

    private Rigidbody rb;
    private PlayerController playerController;
    private PlayerHealth playerHealth;
    private PlayerCollector playerCollector;

    private Vector3 initialPosition;
    private Vector3 checkpointPosition;
    private bool isRespawning;

    private void Start()
    {
        rb = GetComponent<Rigidbody>();
        playerController = GetComponent<PlayerController>();
        playerHealth = GetComponent<PlayerHealth>();
        playerCollector = GetComponent<PlayerCollector>();

        initialPosition = transform.position;
        checkpointPosition = initialPosition;

        // Загружаем сохранённую контрольную точку
        SaveData data = SaveSystem.LoadGame();

        if (data != null)
        {
            checkpointPosition = data.checkpointPosition;

            rb.position = checkpointPosition;
            transform.position = checkpointPosition;

            Physics.SyncTransforms();

            Debug.Log("Загружена контрольная точка: " + checkpointPosition);
        }
    }

    public void SetCheckpoint(Vector3 newPosition)
    {
        checkpointPosition = newPosition;

        SaveData data = new SaveData
        {
            checkpointPosition = checkpointPosition,
            health = playerHealth.CurrentHealth,
            lives = playerHealth.CurrentLives,
            starCount = playerCollector.starCount,
            totalStarsCollected = playerCollector.totalStarsCollected
        };

        SaveSystem.SaveGame(data);

        Debug.Log("Контрольная точка активирована и сохранена!");
    }

    public void Respawn()
    {
        if (isRespawning) return;

        StartCoroutine(RespawnRoutine());
    }

    private IEnumerator RespawnRoutine()
    {
        isRespawning = true;
        playerController.enabled = false;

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
        playerController.enabled = true;
        isRespawning = false;

        Debug.Log("Игрок возродился!");
    }
}