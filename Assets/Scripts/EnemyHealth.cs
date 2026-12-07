using UnityEngine;

public class EnemyHealth : MonoBehaviour
{
    public int maxHealth = 100;
    private int currentHealth;

    public GameObject deathEffectPrefab; // Optional death VFX

    private void Start()
    {
        currentHealth = maxHealth;
    }

    public void TakeDamage(int damage)
    {
        currentHealth -= damage;

        if (currentHealth <= 0)
        {
            Die();
        }
    }

    private void Die()
    {
        Debug.Log("Enemy died. Spawning blood effect.");

        if (deathEffectPrefab != null)
        {
            GameObject fx = Instantiate(deathEffectPrefab, transform.position, Quaternion.identity);
            Debug.Log("Blood FX instantiated at: " + fx.transform.position);

            ParticleSystem ps = fx.GetComponentInChildren<ParticleSystem>();
            if (ps != null)
            {
                Debug.Log("Found ParticleSystem. Playing.");
                ps.Play();
            }
            else
            {
                Debug.LogWarning("No ParticleSystem found on blood effect prefab!");
            }
        }
        else
        {
            Debug.LogWarning("deathEffectPrefab is null!");
        }

        Destroy(gameObject);
    }

}