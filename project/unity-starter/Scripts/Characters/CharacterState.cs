using System;
using System.Collections.Generic;

[Serializable]
public class CharacterState
{
    public string characterId;

    public int trust = 50;
    public int stress = 0;
    public int fatigue = 0;

    public string bondLevel = "Colleague"; // Stranger, Colleague, Partner, Close, Family, Hostile

    public List<string> revealedTraits = new List<string>();
    public List<string> hiddenTraits = new List<string>();

    public int arcStage = 0;
    public string arcStatus = "not_started"; // not_started, in_progress, completed, failed

    public void ChangeTrust(int delta, string reason = "")
    {
        trust = UnityEngine.Mathf.Clamp(trust + delta, 0, 100);
        // Здесь позже можно добавить логирование и события
    }
}
