using System;
using System.Collections.Generic;
using UnityEngine;

[Serializable]
public class DialogueChoice
{
    public string choiceText;
    public string nextNodeId;
    public int trustDelta;
    public string targetCharacterId;
    public string requiredFlag;
    public string setFlag;
}

[Serializable]
public class DialogueNode
{
    public string nodeId;
    public string speakerId;          // "sofia_doc", "player", "narrator" и т.д.
    [TextArea(2, 6)]
    public string text;
    public List<DialogueChoice> choices = new List<DialogueChoice>();
    public bool isEndNode;
}
