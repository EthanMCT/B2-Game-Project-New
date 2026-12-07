using UnityEngine;

public class Bullet : MonoBehaviour
{
    public GameObject hitEffectPrefab;
    public float lifetime = 5f;
    public int damage = 25;
    public string targetTag = "Player"; // Set this to "Player" or "Enemy" in the Inspector
    public LayerMask collisionLayers; // Set in Inspector to include valid targets

    private void Start()
    {
        Destroy(gameObject, lifetime);
    }

    private void OnCollisionEnter(Collision collision)
    {
        int hitLayer = collision.gameObject.layer;

        // Ignore collisions outside the specified layers
        if ((collisionLayers.value & (1 << hitLayer)) == 0)
            return;

        // Check if we hit the intended target
        if (collision.gameObject.CompareTag(targetTag))
        {
            // Try to get a PlayerHealth component
            var playerHealth = collision.gameObject.GetComponent<PlayerHealth>();
            if (playerHealth != null)
            {
                playerHealth.TakeDamage(damage);
            }

            // Try to get an EnemyHealth component
            var enemyHealth = collision.gameObject.GetComponent<EnemyAiTutorial>();
            if (enemyHealth != null)
            {
                enemyHealth.TakeDamage((int)damage); // Assuming TakeDamage(int damage)
            }
        }

        // Spawn visual hit effect
        if (hitEffectPrefab != null)
        {
            ContactPoint contact = collision.contacts[0];
            Quaternion rot = Quaternion.LookRotation(contact.normal);
            Instantiate(hitEffectPrefab, contact.point, rot);
        }

        // Destroy the bullet
        Destroy(gameObject);
    }
}


