using System;
using System.Collections.Generic;
using UnityEngine;

public class DialogueSystem : MonoBehaviour
{
    public static DialogueSystem Instance { get; private set; }

    public event Action<DialogueNode> OnNodeStarted;
    public event Action OnDialogueEnded;

    private Dictionary<string, DialogueNode> nodes = new Dictionary<string, DialogueNode>();
    private DialogueNode currentNode;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
    }

    public void LoadDialogue(List<DialogueNode> dialogueNodes)
    {
        nodes.Clear();
        foreach (var node in dialogueNodes)
        {
            nodes[node.nodeId] = node;
        }
    }

    public void StartDialogue(string startNodeId)
    {
        if (!nodes.ContainsKey(startNodeId))
        {
            Debug.LogError($"Dialogue node not found: {startNodeId}");
            return;
        }

        currentNode = nodes[startNodeId];
        OnNodeStarted?.Invoke(currentNode);
    }

    public void SelectChoice(int choiceIndex)
    {
        if (currentNode == null || choiceIndex < 0 || choiceIndex >= currentNode.choices.Count)
            return;

        var choice = currentNode.choices[choiceIndex];

        // Применяем изменение доверия
        if (!string.IsNullOrEmpty(choice.targetCharacterId) && choice.trustDelta != 0)
        {
            if (RelationshipSystem.Instance != null)
            {
                RelationshipSystem.Instance.ModifyTrust(
                    choice.targetCharacterId,
                    choice.trustDelta,
                    $"Dialogue choice: {choice.choiceText}"
                );
            }
        }

        // Переход к следующему узлу
        if (choice.isEndNode || string.IsNullOrEmpty(choice.nextNodeId))
        {
            EndDialogue();
            return;
        }

        if (nodes.ContainsKey(choice.nextNodeId))
        {
            currentNode = nodes[choice.nextNodeId];
            OnNodeStarted?.Invoke(currentNode);
        }
        else
        {
            EndDialogue();
        }
    }

    public void EndDialogue()
    {
        currentNode = null;
        OnDialogueEnded?.Invoke();
    }
}
