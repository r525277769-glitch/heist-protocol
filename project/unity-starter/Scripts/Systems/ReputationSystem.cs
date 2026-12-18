using UnityEngine;
using System;
using System.Collections.Generic;

public class ReputationSystem : MonoBehaviour
{
    public static ReputationSystem Instance { get; private set; }

    public event Action<string, int> OnReputationChanged;

    private Dictionary<string, int> reputations = new Dictionary<string, int>()
    {
        { "criminal_world", 0 },
        { "aether", 0 },
        { "orbis", 0 },
        { "police_heat", 0 }
    };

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

    public int GetReputation(string faction)
    {
        if (reputations.ContainsKey(faction))
            return reputations[faction];
        return 0;
    }

    public void ModifyReputation(string faction, int delta)
    {
        if (!reputations.ContainsKey(faction))
            reputations[faction] = 0;

        reputations[faction] += delta;
        OnReputationChanged?.Invoke(faction, reputations[faction]);

        Debug.Log($"[Reputation] {faction} changed by {delta}. New value: {reputations[faction]}");
    }

    public bool IsHighHeat()
    {
        return GetReputation("police_heat") >= 70;
    }

    public bool IsTrustedBy(string faction, int threshold = 40)
    {
        return GetReputation(faction) >= threshold;
    }
}
