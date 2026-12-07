using UnityEngine;

public class SlideAttack : MonoBehaviour
{
    private PlayerMovement playerMovement;

    private void Start()
    {
        playerMovement = GetComponentInParent<PlayerMovement>();
    }

    private void OnTriggerEnter(Collider other)
    {
        // Check if the player is crouching and moving fast
        if (playerMovement != null && playerMovement.IsCrouching() && playerMovement.GetVelocity().magnitude > 5f)
        {
            // Check if we hit an enemy
            if (other.CompareTag("Enemy"))
            {
                // Instead of destroying directly, call TakeDamage()
                EnemyAiTutorial enemy = other.GetComponent<EnemyAiTutorial>();
                if (enemy != null)
                {
                    enemy.TakeDamage(1000); // Or any damage value you want
                }
                else
                {
                    // Fallback: destroy if no script found
                    Destroy(other.gameObject);
                }
            }
        }
    }
}
