using UnityEngine;
using TMPro;
using System.Collections;

public class ProjectileGunTutorial : MonoBehaviour
{
    //bullet 
    public GameObject bullet;

    //bullet force
    public float shootForce, upwardForce;

    //Gun stats
    public float timeBetweenShooting, spread, reloadTime, timeBetweenShots;
    public int magazineSize, bulletsPerTap;
    public bool allowButtonHold;

    int bulletsLeft, bulletsShot;

    //Recoil
    public Rigidbody playerRb;
    public float recoilForce;

    //bools
    bool shooting, readyToShoot, reloading;

    //Reference
    public Camera fpsCam;
    public Transform attackPoint;

    //Graphics
    public GameObject muzzleFlash;
    public TextMeshProUGUI ammunitionDisplay;

    [Header("Audio")]
    public AudioSource audioSource;
    public AudioClip shootClip;
    public AudioClip reloadClip;

    [Header("Visual")]
    public Transform gunModel; // Assign the mesh (child) in inspector


    //debug
    public int CurrentAmmo => bulletsLeft;
    public int MaxAmmo => magazineSize;


    public bool allowInvoke = true;

    public void Awake()
    {
        //make sure magazine size is full
        bulletsLeft = magazineSize;
        readyToShoot = true;

    }

    public void Update()
    {
        MyInput();

        //set ammo display
        if (ammunitionDisplay !=null)
            ammunitionDisplay.SetText(bulletsLeft / bulletsPerTap + " / " +  magazineSize / bulletsPerTap);
        
    }

    private void MyInput()
    {
        //check if can hold fire button
        if (allowButtonHold) shooting = Input.GetKey(KeyCode.Mouse0);
        else shooting = Input.GetKeyDown(KeyCode.Mouse0);

        //realoading
        if(Input.GetKeyDown(KeyCode.R) && bulletsLeft < magazineSize && magazineSize > 0 && !reloading) Reload();
        //reload automatically when trying to shoot without ammo
        if (readyToShoot && shooting && !reloading && bulletsLeft <= 0) Reload();

        //shooting
        if (readyToShoot && shooting && !reloading && bulletsLeft > 0)
        {
            //set bullets shot to 0
            bulletsShot = 0;
            Shoot();

        }

    }

    private void Shoot()
    {
        readyToShoot = false;

        if (shootClip != null && audioSource != null)
        {
            audioSource.PlayOneShot(shootClip);
        }

        
        //find exact hit position using a raycast
        Ray ray = fpsCam.ViewportPointToRay(new Vector3(0.5f, 0.5f, 0)); //just a ray in the middle of the screen
        RaycastHit hit;

        //check if ray hits something
        Vector3 targetPoint;
        if (Physics.Raycast(ray, out hit))
            targetPoint = hit.point;
        else
            targetPoint = ray.GetPoint(75);
        
        //calculate direction from attack poimt to target point
        Vector3 directionWithoutSpread = targetPoint - attackPoint.position;

        //calculate spread
        float x = Random.Range(-spread, spread);
        float y = Random.Range(-spread, spread);

        //calculate new direction with spread
        Vector3 directionWithSpread = directionWithoutSpread + new Vector3(x, y, 0); //just add spread to last direction????

        //instantiate bullet
        GameObject currentBullet = Instantiate(bullet, attackPoint.position, Quaternion.identity);
        //rotate bullet to shoot direction
        currentBullet.transform.forward = directionWithSpread.normalized;

        //add forces to bullet
        currentBullet.GetComponent<Rigidbody>().AddForce(directionWithSpread.normalized * shootForce, ForceMode.Impulse);
        //currentBullet.GetComponent<Rigidbody>().AddForce(fpsCam.transform.up * shootForce, ForceMode.Impulse);

        //Instantiate muzzle  flash
        if (muzzleFlash != null)
            Instantiate(muzzleFlash, attackPoint.position, Quaternion.identity);

        // Play shoot sound
        if (shootClip != null && audioSource != null)
            audioSource.PlayOneShot(shootClip);
        
        bulletsLeft--;
        bulletsShot++;

        //Invoke resetShot function (if not already)

        if (allowInvoke)
        {
            Invoke("ResetShot", timeBetweenShooting);
            allowInvoke = false;
        }

        //if more than one bulletsPerTap make sure to repeat Shoot Function
        if (bulletsShot < bulletsPerTap && bulletsLeft > 0)
            Invoke ("Shoot", timeBetweenShots);


    }

    private void ResetShot()
    {
        //Allow shooting and invoking again
        readyToShoot = true;
        allowInvoke = true;


    }

    private void Reload()
    {
        reloading = true;
        
        if (reloadClip != null && audioSource != null)
            audioSource.PlayOneShot(reloadClip);

        StartCoroutine(PlayReloadFlip());

    }

    private void ReloadFinished()
    {
        bulletsLeft = magazineSize;
        reloading = false;
    }
    private IEnumerator PlayReloadFlip()
    {
        reloading = true; // ensure the gun knows it's reloading

        float duration = reloadTime;
        float elapsed = 0f;
        float startAngle = 0f;
        float endAngle = 360f;

        Vector3 axis = Vector3.right; // X-axis flip (backward flip)

        Quaternion initialRotation = gunModel.localRotation;

        while (elapsed < duration)
        {
            float t = elapsed / duration;
            float angle = Mathf.Lerp(startAngle, endAngle, t);
            gunModel.localRotation = initialRotation * Quaternion.Euler(axis * angle);
            elapsed += Time.deltaTime;
            yield return null;
        }

        // Finalize rotation and reset
        gunModel.localRotation = initialRotation;

        // Complete reload
        ReloadFinished();
    }

}