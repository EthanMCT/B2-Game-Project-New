using EZCameraShake;
using System;
using UnityEngine;

public class Explosion : MonoBehaviour
{
    [Header("Explosion Settings")]
    public float explosionForce = 2000f;
    public float explosionRadius = 6f;
    public float upwardsModifier = 1f;

    [Header("Visuals")]
    public ParticleSystem explosionParticles;  // Assign in inspector

    [Header("Audio")]
    public AudioClip explosionClip;
    public float volume = 1f;

    private void Start()
    {
        // 1. Play explosion particles
        if (explosionParticles != null)
        {
            ParticleSystem particles = Instantiate(explosionParticles, transform.position, Quaternion.identity);
            particles.Play();
            Destroy(particles.gameObject, particles.main.duration + particles.main.startLifetime.constantMax);
        }

        // 2. Play explosion sound
        if (explosionClip != null)
        {
            AudioSource.PlayClipAtPoint(explosionClip, transform.position, volume);
        }

        // 3. Apply explosion force
        Collider[] colliders = Physics.OverlapSphere(transform.position, explosionRadius);
        foreach (Collider nearby in colliders)
        {
            Rigidbody rb = nearby.attachedRigidbody;
            if (rb != null)
            {
                rb.AddExplosionForce(explosionForce, transform.position, explosionRadius, upwardsModifier, ForceMode.Impulse);
            }
        }

        // 4. Shake camera based on distance
        if (PlayerMovement.Instance != null)
        {
            float distanceToPlayer = Vector3.Distance(transform.position, PlayerMovement.Instance.transform.position);
            float shakeStrength = 10f / distanceToPlayer;
            shakeStrength = Mathf.Clamp01(shakeStrength); // Normalize
            CameraShaker.Instance.ShakeOnce(20f * shakeStrength, 2f, 0.4f, 0.5f);
        }

        // 5. Cleanup
        Destroy(gameObject, 2f);
    }
}
