using UnityEngine;

public class PlayerCrouch : MonoBehaviour
{
    [Header("Crouch Settings")]
    public float crouchHeight = 0.5f;
    public float normalHeight = 1.5f;
    public float crouchMoveMultiplier = 0.3f;

    [HideInInspector]
    public bool isCrouching;

    private bool wasCrouching; // New: tracks previous frame's crouch state
    private Transform playerTransform;

    private void Start()
    {
        playerTransform = transform;
        wasCrouching = false;
    }

    private void Update()
    {
        HandleCrouchInput();

        // Only update scale when the crouch state changes
        if (isCrouching != wasCrouching)
        {
            ApplyCrouchScale();
            wasCrouching = isCrouching;
        }
    }

    private void HandleCrouchInput()
    {
        isCrouching = Input.GetKey(KeyCode.C);
    }

    private void ApplyCrouchScale()
    {
        float newHeight = isCrouching ? crouchHeight : normalHeight;
        playerTransform.localScale = new Vector3(1f, newHeight, 1f);
    }

    public float GetCrouchMovementMultiplier()
    {
        return isCrouching ? crouchMoveMultiplier : 1f;
    }
}
