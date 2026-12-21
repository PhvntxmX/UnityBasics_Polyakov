
using UnityEngine;
using TMPro;

public class PlayerCollector : MonoBehaviour
{
    [Header("Collectibles")]
    public int starCount = 0;
    public int totalStarsCollected = 0;

    [Header("UI")]
    public TMP_Text starText;

    void Start()
    {
        SaveData data = SaveSystem.LoadGame();

        if (data != null)
        {
            starCount = Mathf.Max(0, data.starCount);
            totalStarsCollected = Mathf.Max(0, data.totalStarsCollected);
        }
        else
        {
            starCount = 0;
            totalStarsCollected = 0;
        }

        UpdateUI();
    }

    public void AddStar()
    {
        starCount++;
        totalStarsCollected++;
        UpdateUI();

        Debug.Log("Собрано звёзд: " + starCount);
    }

    public bool SpendStars(int amount)
    {
        if (amount <= 0 || starCount < amount)
            return false;

        starCount -= amount;
        UpdateUI();
        return true;
    }

    void UpdateUI()
    {
        if (starText != null)
        {
            starText.text = "Звёзды: " + starCount;
        }
    }
}
