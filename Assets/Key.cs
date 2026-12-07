using UnityEngine;

public class Key : MonoBehaviour
{
    [SerializeField] private GameUIManager uiManager; // Assign in Inspector

    private bool triggered = false;

    private void OnTriggerEnter(Collider other)
    {
        if (triggered) return;
        if (!other.CompareTag("Player")) return;

        triggered = true;

        if (uiManager != null)
        {
            uiManager.ShowLevelCompleteMenu();
        }
        else
        {
            Debug.LogWarning("UI Manager not assigned on Key.");
        }

        Debug.Log("Player reached the key — level complete!");
    }

    private void Update()
    {
        // Slight spin like in Karlson
        float bob = Mathf.PingPong(Time.time, 1f);
        Vector3 spinVector = new Vector3(1f, 1f, bob);
        transform.Rotate(spinVector, 0.5f);
    }
}
