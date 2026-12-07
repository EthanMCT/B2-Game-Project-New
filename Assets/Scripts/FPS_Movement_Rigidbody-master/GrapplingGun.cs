using UnityEngine;

public class GrapplingGun : MonoBehaviour {

    private LineRenderer lr;
    private Vector3 grapplePoint;
    public LayerMask whatIsGrappleable;
    public Transform gunTip, camera, player;
    private float maxDistance = 150f;
    private SpringJoint joint;

    [Header("Audio")]
    public AudioSource audioSource;
    public AudioClip grappleShootClip;
    public AudioClip grappleReleaseClip;

    private Vector3 currentGrapplePosition;

    void Awake() {
        lr = GetComponent<LineRenderer>();
    }

    void Update() {
        if (Input.GetMouseButtonDown(0)) {
            StartGrapple();
        }
        else if (Input.GetMouseButtonUp(0)) {
            StopGrapple();
        }
    }

    void LateUpdate() {
        DrawRope();
    }

    public void StartGrapple() {
        RaycastHit hit;
        if (Physics.Raycast(camera.position, camera.forward, out hit, maxDistance, whatIsGrappleable)) {
            grapplePoint = hit.point;
            joint = player.gameObject.AddComponent<SpringJoint>();
            joint.autoConfigureConnectedAnchor = false;
            joint.connectedAnchor = grapplePoint;

            float distanceFromPoint = Vector3.Distance(player.position, grapplePoint);

            joint.maxDistance = distanceFromPoint * 0.3f;
            joint.minDistance = distanceFromPoint * 0.05f;

            joint.spring = 15;
            joint.damper = 5f;
            joint.massScale = 4f;

            lr.positionCount = 2;
            currentGrapplePosition = gunTip.position;

            // 🔊 Play grapple shoot sound
            if (audioSource != null && grappleShootClip != null)
                audioSource.PlayOneShot(grappleShootClip);
        }
    }

    public void StopGrapple() {
        lr.positionCount = 0;
        Destroy(joint);

        // 🔊 Play grapple release sound
        if (audioSource != null && grappleReleaseClip != null)
            audioSource.PlayOneShot(grappleReleaseClip);
    }

    void DrawRope() {
        if (!joint) return;

        currentGrapplePosition = Vector3.Lerp(currentGrapplePosition, grapplePoint, Time.deltaTime * 8f);
        lr.SetPosition(0, gunTip.position);
        lr.SetPosition(1, currentGrapplePosition);
    }

    public bool IsGrappling() {
        return joint != null;
    }

    public Vector3 GetGrapplePoint() {
        return grapplePoint;
    }
}
