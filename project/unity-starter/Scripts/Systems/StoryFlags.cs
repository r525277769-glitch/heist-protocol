using UnityEngine;
using System.Collections.Generic;

public class StoryFlags : MonoBehaviour
{
    public static StoryFlags Instance { get; private set; }

    private HashSet<string> flags = new HashSet<string>();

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

    public void SetFlag(string flag)
    {
        if (flags.Add(flag))
        {
            Debug.Log($"[StoryFlags] Set: {flag}");
        }
    }

    public bool HasFlag(string flag)
    {
        return flags.Contains(flag);
    }

    public void RemoveFlag(string flag)
    {
        if (flags.Remove(flag))
        {
            Debug.Log($"[StoryFlags] Removed: {flag}");
        }
    }

    public List<string> GetAllFlags()
    {
        return new List<string>(flags);
    }

    public void LoadFlags(IEnumerable<string> savedFlags)
    {
        flags.Clear();
        foreach (var f in savedFlags)
            flags.Add(f);
    }
}
