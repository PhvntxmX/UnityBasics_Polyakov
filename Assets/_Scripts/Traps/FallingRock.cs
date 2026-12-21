using UnityEngine;

public class FallingRock : MonoBehaviour
{
    [Header("Settings")]
    [SerializeField] private float fallDelay = 0.5f;
    [SerializeField] private float resetDelay = 3f;
    [SerializeField] private int damage = 1;

    private Rigidbody rb;
    private Vector3 startPosition;
    private Quaternion startRotation;

    private bool activated;
    private bool hasLanded;

    void Start()
    {
        rb = GetComponent<Rigidbody>();
        startPosition = transform.position;
        startRotation = transform.rotation;
    }

    public void Activate()
    {
        if (activated)
            return;

        activated = true;
        Invoke(nameof(Drop), fallDelay);
    }

    void Drop()
    {
        rb.useGravity = true;
    }

    void OnCollisionEnter(Collision collision)
    {
        if (!activated)
            return;

        PlayerHealth health =
            collision.collider.GetComponent<PlayerHealth>();

        if (health != null)
        {
            health.TakeDamage(damage, transform);
        }

        hasLanded = true;
        Invoke(nameof(ResetRock), resetDelay);
    }

    void ResetRock()
    {
        rb.useGravity = false;
        rb.linearVelocity = Vector3.zero;
        rb.angularVelocity = Vector3.zero;

        rb.position = startPosition;
        rb.rotation = startRotation;

        activated = false;
        hasLanded = false;
    }
}
