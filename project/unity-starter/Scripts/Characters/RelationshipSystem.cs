using UnityEngine;
using System.Collections.Generic;

public class RelationshipSystem : MonoBehaviour
{
    public static RelationshipSystem Instance { get; private set; }

    private Dictionary<string, CharacterState> states = new Dictionary<string, CharacterState>();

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

    public CharacterState GetState(string characterId)
    {
        if (!states.ContainsKey(characterId))
        {
            states[characterId] = new CharacterState { characterId = characterId };
        }
        return states[characterId];
    }

    public void ModifyTrust(string characterId, int delta, string reason = "")
    {
        var state = GetState(characterId);
        state.ChangeTrust(delta, reason);

        Debug.Log($"[Relationship] {characterId} trust changed by {delta}. New value: {state.trust}. Reason: {reason}");

        // Здесь можно вызвать событие для UI и диалоговой системы
    }

    public int GetTrust(string characterId)
    {
        return GetState(characterId).trust;
    }
}
