using UnityEngine;
using System;

public class HeatSystem : MonoBehaviour
{
    public static HeatSystem Instance { get; private set; }

    public event Action<int> OnHeatChanged;

    [Range(0, 100)]
    public int currentHeat = 0;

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

    public void AddHeat(int amount)
    {
        currentHeat = Mathf.Clamp(currentHeat + amount, 0, 100);
        OnHeatChanged?.Invoke(currentHeat);
        Debug.Log($"[Heat] +{amount} -> {currentHeat}");
    }

    public void ReduceHeat(int amount)
    {
        currentHeat = Mathf.Clamp(currentHeat - amount, 0, 100);
        OnHeatChanged?.Invoke(currentHeat);
    }

    public bool IsHighHeat() => currentHeat >= 70;
    public bool IsCriticalHeat() => currentHeat >= 90;
}
