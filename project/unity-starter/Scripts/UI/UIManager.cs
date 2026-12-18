using UnityEngine;

public class UIManager : MonoBehaviour
{
    public static UIManager Instance { get; private set; }

    [Header("Panels")]
    public GameObject dialoguePanel;
    public GameObject planningPanel;
    public GameObject inventoryPanel;
    public GameObject pausePanel;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
    }

    public void ShowDialogue(bool show)
    {
        if (dialoguePanel != null)
            dialoguePanel.SetActive(show);
    }

    public void ShowPlanning(bool show)
    {
        if (planningPanel != null)
            planningPanel.SetActive(show);
    }

    public void ShowInventory(bool show)
    {
        if (inventoryPanel != null)
            inventoryPanel.SetActive(show);
    }

    public void ShowPause(bool show)
    {
        if (pausePanel != null)
            pausePanel.SetActive(show);

        Time.timeScale = show ? 0f : 1f;
    }

    public void HideAll()
    {
        ShowDialogue(false);
        ShowPlanning(false);
        ShowInventory(false);
        ShowPause(false);
    }
}
