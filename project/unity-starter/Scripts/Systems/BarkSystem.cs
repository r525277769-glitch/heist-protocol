using UnityEngine;
using System.Collections.Generic;

[System.Serializable]
public class BarkEntry
{
    public string characterId;
    public string situation; // "injury", "stealth", "alarm", "low_supplies" и т.д.
    public List<string> lines = new List<string>();
}

public class BarkSystem : MonoBehaviour
{
    public static BarkSystem Instance { get; private set; }

    [SerializeField] private List<BarkEntry> barks = new List<BarkEntry>();

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
    }

    public string GetBark(string characterId, string situation)
    {
        foreach (var entry in barks)
        {
            if (entry.characterId == characterId && entry.situation == situation && entry.lines.Count > 0)
            {
                return entry.lines[Random.Range(0, entry.lines.Count)];
            }
        }
        return null;
    }

    public void PlayBark(string characterId, string situation)
    {
        string line = GetBark(characterId, situation);
        if (!string.IsNullOrEmpty(line))
        {
            Debug.Log($"[Bark] {characterId}: {line}");
            // Здесь позже подключить UI / аудио
        }
    }
}
