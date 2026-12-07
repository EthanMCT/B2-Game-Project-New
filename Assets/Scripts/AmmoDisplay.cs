using UnityEngine;
using TMPro;

public class AmmoDisplay : MonoBehaviour
{
    public TextMeshProUGUI ammoText;

    private ProjectileGunTutorial currentGun;

    void Update()
    {
        if (ammoText == null) return;

        int status = GlobalVariables.itemStatus;

        if (status == 0)
        {
            // No gun equipped
            ammoText.SetText("");
        }
        else if (status == 1)
        {
            // Gun with infinite ammo
            ammoText.SetText("∞");
        }
        else
        {
            // Look for the active gun
            ProjectileGunTutorial[] allGuns = FindObjectsOfType<ProjectileGunTutorial>(true);
            currentGun = null;
            foreach (var gun in allGuns)
            {
                if (gun.enabled)
                {
                    currentGun = gun;
                    break;
                }
            }

            if (currentGun != null)
            {
                ammoText.SetText($"{currentGun.CurrentAmmo} / {currentGun.MaxAmmo}");
            }
            else
            {
                ammoText.SetText("");
            }
        }
    }
}
