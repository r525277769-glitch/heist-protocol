using UnityEngine;
using System;
using System.Collections.Generic;

public enum HeistApproach
{
    Stealth,
    Loud,
    Hybrid,
    Social
}

public enum HeistState
{
    Planning,
    InProgress,
    Success,
    Failed,
    Aborted
}

public class HeistManager : MonoBehaviour
{
    public static HeistManager Instance { get; private set; }

    public event Action<HeistState> OnHeistStateChanged;

    public HeistState CurrentState { get; private set; } = HeistState.Planning;
    public HeistApproach SelectedApproach { get; private set; }

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
    }

    public void StartPlanning()
    {
        SetState(HeistState.Planning);
    }

    public void SelectApproach(HeistApproach approach)
    {
        SelectedApproach = approach;
        Debug.Log($"[Heist] Approach selected: {approach}");
    }

    public void BeginHeist()
    {
        SetState(HeistState.InProgress);
        Debug.Log("[Heist] Heist started");
    }

    public void CompleteHeist(bool success)
    {
        SetState(success ? HeistState.Success : HeistState.Failed);
        Debug.Log(success ? "[Heist] Success" : "[Heist] Failed");
    }

    public void AbortHeist()
    {
        SetState(HeistState.Aborted);
        Debug.Log("[Heist] Aborted");
    }

    private void SetState(HeistState newState)
    {
        CurrentState = newState;
        OnHeistStateChanged?.Invoke(newState);
    }
}
