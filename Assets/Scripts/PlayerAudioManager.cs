using UnityEngine;

public class PlayerAudioManager : MonoBehaviour
{
    [Header("Footstep Settings")]
    public AudioClip[] footstepClips;
    public float stepInterval = 0.5f; // Time between steps
    public float minVelocity = 0.1f; // How fast the player must be to trigger footsteps

    private Rigidbody rb;
    private AudioSource audioSource;
    private float stepTimer = 0f;

    [Header("Other Sounds")]
    public AudioClip jumpClip;
    public AudioClip landClip;
    public AudioClip wallrunClip;
    // Add more as needed

    private bool wasGrounded = false;
    public LayerMask groundLayer;
    public Transform groundCheck;
    public float groundDistance = 0.2f;

    void Start()
    {
        rb = GetComponent<Rigidbody>();
        audioSource = GetComponentInChildren<AudioSource>(); // Gets the SoundPoint source
    }

    void Update()
    {
        bool isGrounded = Physics.CheckSphere(groundCheck.position, groundDistance, groundLayer);

        if (isGrounded && rb.velocity.magnitude > minVelocity)
        {
            stepTimer += Time.deltaTime;
            if (stepTimer >= stepInterval)
            {
                PlayFootstep();
                stepTimer = 0f;
            }
        }
        else
        {
            stepTimer = 0f; // Reset when not grounded or not moving
        }

        // Landing detection
        if (!wasGrounded && isGrounded)
        {
            PlaySound(landClip);
        }

        wasGrounded = isGrounded;
    }

    void PlayFootstep()
    {
        if (footstepClips.Length > 0)
        {
            AudioClip clip = footstepClips[Random.Range(0, footstepClips.Length)];
            audioSource.PlayOneShot(clip);
        }
    }

    public void PlayJump()
    {
        PlaySound(jumpClip);
    }

    public void PlayWallrun()
    {
        PlaySound(wallrunClip);
    }

    public void PlaySound(AudioClip clip)
    {
        if (clip != null)
        {
            audioSource.PlayOneShot(clip);
        }
    }
}
