using UnityEngine;

public class LevelKeyTrigger : MonoBehaviour
{
    [SerializeField] private GameUIManager uiManager; // Assign in Inspector

    private bool hasTriggered = false;

    private void OnTriggerEnter(Collider other)
    {
        if (hasTriggered) return;
        if (!other.CompareTag("Player")) return;

        hasTriggered = true;

        if (uiManager != null)
        {
            uiManager.ShowLevelCompleteMenu();
        }
        else
        {
            Debug.LogWarning("UI Manager not assigned on LevelKeyTrigger.");
        }
    }
}
