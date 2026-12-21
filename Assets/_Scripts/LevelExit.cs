using UnityEngine;
using TMPro;

public class LevelExit : MonoBehaviour
{
    [Header("Requirements")]
    [SerializeField] private int requiredStars = 5;

    [Header("UI")]
    [SerializeField] private TMP_Text messageText;

    private void Start()
    {
        if (messageText != null)
            messageText.gameObject.SetActive(false);
    }

    private void OnTriggerEnter(Collider other)
    {
        PlayerCollector collector = other.GetComponent<PlayerCollector>();

        if (collector == null)
            return;

        if (collector.starCount < requiredStars)
        {
            int missingStars = requiredStars - collector.starCount;

            if (messageText != null)
                messageText.text = "Нужно собрать ещё звёзд: " + missingStars;
                messageText.gameObject.SetActive(true);

            Debug.Log("Недостаточно звёзд! Осталось собрать: " + missingStars);
            return;
        }

        if (messageText != null)
            messageText.gameObject.SetActive(false);

        GameManager.Instance.LevelComplete();
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.GetComponent<PlayerCollector>() != null)
        {
            if (messageText != null)
                messageText.gameObject.SetActive(false);
        }
    }
}
