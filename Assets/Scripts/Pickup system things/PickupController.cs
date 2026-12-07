using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PickupController : MonoBehaviour
{
    public GrapplingGun grapplingGun;
    public RotateGun rotateScript;
    public ProjectileGunTutorial gunScript;
    public Rigidbody rb;
    public BoxCollider coll;
    public Transform player, gunContainer, MainCamera;

    public float pickUpRange;
    public float dropForwardForce, dropUpwardForce;

    public bool equipped;
    public static bool slotFull;

    [Header("Audio")]
    public AudioSource audioSource;
    public AudioClip pickupClip;

    private void Start()
    {
        if (!equipped)
        {
            rb.isKinematic = false;
            coll.isTrigger = false;
            slotFull = false;
        }

        if (equipped)
        {
            rb.isKinematic = true;
            coll.isTrigger = true;
            coll.enabled = true;
            slotFull = true;
        }
    }

    private void Update()
    {
        Vector3 distanceToPlayer = player.position - transform.position;

        if (!equipped && distanceToPlayer.magnitude <= pickUpRange && Input.GetKeyDown(KeyCode.E) && !slotFull)
            PickUp();

        if (equipped && Input.GetKeyDown(KeyCode.Q))
            Drop();

        if (equipped)
        {
            transform.localPosition = Vector3.zero;
            transform.localRotation = Quaternion.Euler(0f, 0f, 0f);
        }
    }

    private void PickUp()
    {
        equipped = true;
        slotFull = true;

        // Attach to player
        transform.SetParent(gunContainer);
        transform.localPosition = Vector3.zero;
        transform.localRotation = Quaternion.Euler(Vector3.zero);

        // Make non-physical
        rb.isKinematic = true;
        coll.isTrigger = true;

        // Force ItemParentChecker to refresh
        var checker = GetComponent<ItemParentChecker>();
        if (checker != null)
        {
            checker.enabled = false;
            checker.enabled = true;
        }


        // 🔊 Play pickup sound
        if (audioSource != null && pickupClip != null)
            audioSource.PlayOneShot(pickupClip);
    }

    private void Drop()
    {
        equipped = false;
        slotFull = false;

        // Detach from player
        transform.SetParent(null);

        // Enable physics
        rb.isKinematic = false;
        coll.isTrigger = false;

        // Transfer momentum
        rb.velocity = player.GetComponent<Rigidbody>().velocity;
        rb.AddForce(MainCamera.forward * dropForwardForce, ForceMode.Impulse);
        rb.AddForce(MainCamera.up * dropUpwardForce, ForceMode.Impulse);

        float random = Random.Range(-1f, 1f);
        rb.AddTorque(new Vector3(random, random, random) * 10);
    }
}
