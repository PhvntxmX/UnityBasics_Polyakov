using UnityEngine;
using TMPro;
using UnityEngine.UI;

public class PlayerHealth : MonoBehaviour
{
    [Header("Health")]
    [SerializeField] private int maxHealth = 3;
    [SerializeField] private Slider healthSlider;

    [Header("Lives")]
    [SerializeField] private int maxLives = 3;
    [SerializeField] private TMP_Text livesText;

    [Header("Damage")]
    [SerializeField] private float invulnerabilityTime = 1f;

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
        currentHealth = maxHealth;
        currentLives = maxLives;
        UpdateHealthUI();
        UpdateLivesUI();
    }

    public void TakeDamage(int damage)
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

        if (currentHealth <= 0)
            Die();
       
    }

    private void UpdateHealthUI()
    {
        if (healthSlider != null)
        {
            healthSlider.maxValue = maxHealth;
            healthSlider.value = currentHealth;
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
                Debug.LogError("На Player отсутствует RespawnManager!");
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