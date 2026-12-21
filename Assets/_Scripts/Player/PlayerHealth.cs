using UnityEngine;
using TMPro;
using UnityEngine.UI;

public class PlayerHealth : MonoBehaviour
{
    [Header("Health")]
    [SerializeField] private int maxHealth = 3;
    [SerializeField] private Slider healthSlider;
    [SerializeField] private TMP_Text restoreHealthText;

    [Header("Lives")]
    [SerializeField] private int maxLives = 3;
    [SerializeField] private TMP_Text livesText;

    [Header("Damage")]
    [SerializeField] private float invulnerabilityTime = 1f;

    [Header("Knockback")]
    [SerializeField] private float knockbackForce = 6f;
    [SerializeField] private float knockbackUpForce = 3f;

    private int currentHealth;
    private int currentLives;
    private float nextDamageTime;
    private bool isDead;

    public int CurrentHealth => currentHealth;
    public int MaxHealth => maxHealth;
    public int CurrentLives => currentLives;
    public int MaxLives => maxLives;

    private void Start()
    {
        SaveData data = SaveSystem.LoadGame();

        if (data != null)
        {
            currentHealth = Mathf.Clamp(data.health, 1, maxHealth);
            currentLives = Mathf.Clamp(data.lives, 1, maxLives);
        }
        else
        {
            currentHealth = maxHealth;
            currentLives = maxLives;
        }

        UpdateLivesUI();
        UpdateHealthUI();
    }

    public void TakeDamage(int damage, Transform attacker = null)
    {
        if (damage <= 0 || currentHealth <= 0 || isDead)
            return;

        if (Time.time < nextDamageTime)
            return;

        currentHealth -= damage;
        currentHealth = Mathf.Max(currentHealth, 0);
        nextDamageTime = Time.time + invulnerabilityTime;

        UpdateHealthUI();

        Debug.Log("Получен урон! Здоровье: " + currentHealth);

        if (currentHealth > 0)
            ApplyKnockback(attacker);

        if (currentHealth <= 0)
            Die();
    }

    private void ApplyKnockback(Transform attacker)
    {
        Rigidbody rb = GetComponent<Rigidbody>();

        if (rb == null || rb.isKinematic)
            return;

        Vector3 direction;

        if (attacker != null)
        {
            direction = transform.position - attacker.position;
            direction.y = 0f;
            direction.z = 0f;
        }
        else
        {
            direction = rb.linearVelocity.x >= 0f
                ? Vector3.left
                : Vector3.right;
        }
        
        direction.Normalize();

        rb.linearVelocity = new Vector3(
            0f,
            rb.linearVelocity.y,
            0f
        );

        Vector3 force =
            direction * knockbackForce +
            Vector3.up * knockbackUpForce;

        rb.AddForce(force, ForceMode.Impulse);
    }

    private void UpdateHealthUI()
    {
        if (healthSlider != null)
        {
            healthSlider.maxValue = maxHealth;
            healthSlider.value = currentHealth;
        }

        if (restoreHealthText != null)
        {
            if (currentHealth > 0 && currentHealth != maxHealth)
                restoreHealthText.text = "H - лечение (стоимость: 3)";
            else
                restoreHealthText.text = "";
        }
    }

    private void Die()
    {
        if (isDead)
            return;

        isDead = true;
        currentLives--;

        UpdateLivesUI();

        Debug.Log("Игрок погиб! Осталось жизней: " + currentLives);

        if (currentLives > 0)
        {
            RespawnManager respawn = GetComponent<RespawnManager>();

            if (respawn != null)
                respawn.Respawn();
            else
                Debug.LogError("Player не имеет RespawnManager");
        }
        else
        {
            PlayerController controller = GetComponent<PlayerController>();

            if (controller != null)
                controller.enabled = false;

            Rigidbody rb = GetComponent<Rigidbody>();

            if (rb != null)
            {
                rb.linearVelocity = Vector3.zero;
                rb.isKinematic = true;
            }

            GameManager.Instance.GameOver();
        }
    }

    public void RestoreHealth()
    {
        currentHealth = maxHealth;
        isDead = false;
        nextDamageTime = Time.time + invulnerabilityTime;

        UpdateHealthUI();

        Debug.Log("Здоровье восстановлено: " + currentHealth);
    }

    private void UpdateLivesUI()
    {
        if (livesText != null)
            livesText.text = "Жизни: " + currentLives;
    }
}