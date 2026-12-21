using UnityEngine;

public class EnemyAI : MonoBehaviour
{
    [Header("Patrol")]
    [SerializeField] private Transform pointA;
    [SerializeField] private Transform pointB;
    [SerializeField] private float patrolSpeed = 2f;

    [Header("Detection")]
    [SerializeField] private Transform player;
    [SerializeField] private float detectionRange = 5f;
    [SerializeField] private float chaseSpeed = 3.5f;

    [Header("Attack")]
    [SerializeField] private int damage = 1;
    [SerializeField] private float attackRange = 1.2f;
    [SerializeField] private float attackCooldown = 1.5f;

    private Rigidbody rb;
    private Transform currentTarget;

    private float nextAttackTime;

    void Start()
    {
        rb = GetComponent<Rigidbody>();
        currentTarget = pointB;
    }

    void FixedUpdate()
    {
        if (pointA == null || pointB == null || player == null)
            return;

        float distance = Mathf.Abs(
            (player.position - transform.position).magnitude
        );

        if (distance <= attackRange)
        {
            StopMoving();
            AttackPlayer();
        }
        else if (distance <= detectionRange)
        {
            ChasePlayer();
        }
        else
        {
            Patrol();
        }
    }

    void Patrol()
    {
        Vector3 direction = currentTarget.position - transform.position;
        direction.y = 0f;
        direction.z = 0f;

        if (direction.magnitude < 0.2f)
        {
            currentTarget = currentTarget == pointA ? pointB : pointA;
            return;
        }

        Move(direction, patrolSpeed);
    }

    void ChasePlayer()
    {
        Vector3 direction = player.position - transform.position;
        direction.y = 0f;
        direction.z = 0f;

        Move(direction, chaseSpeed);
    }

    void Move(Vector3 direction, float speed)
    {
        Vector3 velocity = rb.linearVelocity;

        velocity.x = direction.normalized.x * speed;
        velocity.z = 0f;

        rb.linearVelocity = velocity;
    }

    void StopMoving()
    {
        Vector3 velocity = rb.linearVelocity;
        velocity.x = 0f;
        rb.linearVelocity = velocity;
    }

    void AttackPlayer()
    {
        if (Time.time < nextAttackTime)
            return;

        nextAttackTime = Time.time + attackCooldown;

        PlayerHealth health = player.GetComponent<PlayerHealth>();

        if (health != null)
        {
            health.TakeDamage(damage, transform);
        }
    }
}