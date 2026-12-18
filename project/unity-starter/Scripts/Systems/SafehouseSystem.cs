using UnityEngine;
using System;
using System.Collections.Generic;

public class SafehouseSystem : MonoBehaviour
{
    public static SafehouseSystem Instance { get; private set; }

    public event Action<string> OnSafehouseChanged;
    public event Action<string> OnCharacterInteraction;

    public string CurrentSafehouseId { get; private set; } = "Safehouse_01";

    private List<string> availableCharacters = new List<string>();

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

    public void SetSafehouse(string id)
    {
        CurrentSafehouseId = id;
        OnSafehouseChanged?.Invoke(id);
        Debug.Log($"[Safehouse] Changed to: {id}");
    }

    public void SetAvailableCharacters(List<string> characterIds)
    {
        availableCharacters = new List<string>(characterIds);
    }

    public List<string> GetAvailableCharacters()
    {
        return new List<string>(availableCharacters);
    }

    public void InteractWithCharacter(string characterId)
    {
        if (!availableCharacters.Contains(characterId))
        {
            Debug.LogWarning($"[Safehouse] Character not available: {characterId}");
            return;
        }

        OnCharacterInteraction?.Invoke(characterId);
        Debug.Log($"[Safehouse] Interaction started with: {characterId}");
    }
}
