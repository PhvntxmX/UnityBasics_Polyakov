
using UnityEngine;
using TMPro;

public class PlayerCollector : MonoBehaviour
{
    [Header("Collectibles")]
    public int starCount = 0;

    [Header("UI")]
    public TMP_Text starText;

    void Start()
    {
        UpdateUI();
    }

    public void AddStar()
    {
        starCount++;
        UpdateUI();

        Debug.Log("Собрано звёзд: " + starCount);
    }

    void UpdateUI()
    {
        if (starText != null)
        {
            starText.text = "Звёзды: " + starCount;
        }
    }
}
