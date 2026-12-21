using System;
using UnityEngine;

[Serializable]
public class SaveData
{
    public Vector3 checkpointPosition;

    public int health;
    public int lives;

    public int starCount;
    public int totalStarsCollected;
}

public static class SaveSystem
{
    private const string SaveKey = "PlayerSave";

    public static void SaveGame(SaveData data)
    {
        string json = JsonUtility.ToJson(data);

        PlayerPrefs.SetString(SaveKey, json);
        PlayerPrefs.Save();

        Debug.Log("Игра сохранена!");
    }

    public static SaveData LoadGame()
    {
        if (!PlayerPrefs.HasKey(SaveKey))
            return null;

        string json = PlayerPrefs.GetString(SaveKey);

        try
        {
            return JsonUtility.FromJson<SaveData>(json);
        }
        catch (Exception exception)
        {
            Debug.LogError("Ошибка загрузки сохранения: " + exception.Message);
            return null;
        }
    }

    public static bool HasSave()
    {
        return PlayerPrefs.HasKey(SaveKey);
    }

    public static void DeleteSave()
    {
        PlayerPrefs.DeleteKey(SaveKey);
        PlayerPrefs.Save();
    }
}
