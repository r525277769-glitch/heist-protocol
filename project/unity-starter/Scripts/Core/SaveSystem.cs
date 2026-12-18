using UnityEngine;
using System.IO;
using System;

[Serializable]
public class SaveData
{
    public string currentAct;
    public string currentSafehouse;
    public string protagonistId;
    public CharacterState[] characterStates;
    public string[] storyFlags;
    public int money;
    public float playTime;
}

public class SaveSystem : MonoBehaviour
{
    public static SaveSystem Instance { get; private set; }

    private string SavePath => Path.Combine(Application.persistentDataPath, "heist_protocol_save.json");

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
        DontDestroyOnLoad(gameObject);
    }

    public void SaveGame(SaveData data)
    {
        try
        {
            string json = JsonUtility.ToJson(data, true);
            File.WriteAllText(SavePath, json);
            Debug.Log("[SaveSystem] Game saved");
        }
        catch (Exception e)
        {
            Debug.LogError("[SaveSystem] Save failed: " + e.Message);
        }
    }

    public SaveData LoadGame()
    {
        if (!File.Exists(SavePath))
        {
            Debug.Log("[SaveSystem] No save file found");
            return null;
        }

        try
        {
            string json = File.ReadAllText(SavePath);
            SaveData data = JsonUtility.FromJson<SaveData>(json);
            Debug.Log("[SaveSystem] Game loaded");
            return data;
        }
        catch (Exception e)
        {
            Debug.LogError("[SaveSystem] Load failed: " + e.Message);
            return null;
        }
    }

    public bool HasSave()
    {
        return File.Exists(SavePath);
    }

    public void DeleteSave()
    {
        if (File.Exists(SavePath))
        {
            File.Delete(SavePath);
            Debug.Log("[SaveSystem] Save deleted");
        }
    }
}
