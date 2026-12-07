using UnityEngine;

public class PlayerDeathOnCollision : MonoBehaviour
{
    public PlayerHealth playerHealth;

    void Start()
    {
        if (playerHealth == null)
        {
            playerHealth = GetComponent<PlayerHealth>();
        }

        if (playerHealth == null)
        {
            Debug.LogError("❌ No PlayerHealth component found on the player.");
        }
    }

    void OnTriggerEnter(Collider other)
    {
        Debug.Log($"[Water Check] Triggered with: {other.gameObject.name}");

        if (other.gameObject.name.ToLower().Contains("water"))
        {
            Debug.Log(" Player touched water — killing player.");
            playerHealth.TakeDamage(9999);
        }
    }
}
