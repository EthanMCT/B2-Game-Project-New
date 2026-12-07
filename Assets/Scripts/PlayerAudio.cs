using UnityEngine;

[RequireComponent(typeof(AudioSource))]
public class PlayerAudio : MonoBehaviour
{
    [Header("Footsteps")]
    public AudioClip[] footstepClips;
    public float stepRate = 0.5f;
    private float nextStepTime;

    [Header("Other Sounds")]
    public AudioClip jumpClip;
    public AudioClip landClip;
    public AudioClip wallRunClip;

    private AudioSource source;
    private PlayerMovement player;

    void Start()
    {
        source = GetComponent<AudioSource>();
        player = GetComponent<PlayerMovement>();
    }

    void Update()
    {
        HandleFootsteps();
    }

    void HandleFootsteps()
    {
        if (player.grounded && player.GetVelocity().magnitude > 1f && !player.IsCrouching())
        {
            if (Time.time >= nextStepTime)
            {
                PlayFootstep();
                nextStepTime = Time.time + stepRate;
            }
        }
    }

    void PlayFootstep()
    {
        if (footstepClips.Length > 0)
        {
            source.PlayOneShot(footstepClips[Random.Range(0, footstepClips.Length)]);
        }
    }

    public void PlayJump()
    {
        source.PlayOneShot(jumpClip);
    }

    public void PlayLand()
    {
        source.PlayOneShot(landClip);
    }

    public void PlayWallRun()
    {
        source.PlayOneShot(wallRunClip);
    }
}
