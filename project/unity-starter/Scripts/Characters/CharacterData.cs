using UnityEngine;
using System.Collections.Generic;

[CreateAssetMenu(fileName = "NewCharacter", menuName = "Heist Protocol/Character Data")]
public class CharacterData : ScriptableObject
{
    public string characterId;
    public string displayName;
    public string codename;

    [TextArea(3, 8)]
    public string biography;

    public Sprite portrait;

    [Header("Base Stats")]
    public int baseStealth = 5;
    public int baseCombat = 5;
    public int baseTech = 5;
    public int baseSocial = 5;

    [Header("Personal Arc")]
    public string personalArcId;
}
