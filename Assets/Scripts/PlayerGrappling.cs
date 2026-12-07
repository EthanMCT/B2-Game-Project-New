using UnityEngine;

public class PlayerGrappling : MonoBehaviour
{
    public GameObject equippedGrappleGun;  // Reference to the currently equipped grapple gun

    // Called when the player picks up the grapple gun
    public void EquipGrappleGun(GameObject grappleGun)
    {
        equippedGrappleGun = grappleGun;

        // Enable grapple functionality, disable when unequipped
        equippedGrappleGun.SetActive(true);  // Make the grapple gun visible and functional
    }

    // Called to unequip the grapple gun
    public void UnequipGrappleGun()
    {
        if (equippedGrappleGun != null)
        {
            equippedGrappleGun.SetActive(false);  // Disable the grapple gun
            equippedGrappleGun = null;
        }
    }

    void Update()
    {
        if (equippedGrappleGun != null)
        {
            // Check for grapple input to use the grapple gun
            if (Input.GetMouseButtonDown(0))
            {
                // Call the StartGrapple method from the grapple gun script
                equippedGrappleGun.GetComponent<GrapplingGun>().StartGrapple();
            }
            else if (Input.GetMouseButtonUp(0))
            {
                // Stop the grapple
                equippedGrappleGun.GetComponent<GrapplingGun>().StopGrapple();
            }
        }
    }
}
