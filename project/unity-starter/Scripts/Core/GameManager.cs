using UnityEngine;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }

    public string CurrentAct { get; private set; } = "Act1";
    public string CurrentSafehouse { get; private set; } = "Safehouse_01";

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

    public void SetAct(string actId)
    {
        CurrentAct = actId;
        Debug.Log($"[Game] Act changed to: {actId}");
    }

    public void ChangeSafehouse(string safehouseId)
    {
        CurrentSafehouse = safehouseId;
        Debug.Log($"[Game] Safehouse changed to: {safehouseId}");
    }
}
