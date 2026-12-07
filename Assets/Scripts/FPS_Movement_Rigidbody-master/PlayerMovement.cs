// PlayerMovement
using System;
using UnityEngine;

public class PlayerMovement : MonoBehaviour
{   
    [Header("Assignables")]
    //Assignables
	public Transform playerCam;
	public Transform orientation;
	private Collider playerCollider;
	public Rigidbody rb;

	private PlayerCrouch playerCrouch;

    [Space(10)]

	public LayerMask whatIsGround;
	public LayerMask whatIsWallrunnable;

    [Header("MovementSettings")]
    //Movement Settings 
	public float sensitivity = 50f;
	public float moveSpeed = 4500f;
	public float walkSpeed = 20f;
	public float runSpeed = 10f;
    public float jumpForce = 1100f;
	public bool grounded;
	public bool onWall;

    //Private Floats
    private float wallRunGravity = 5f;
	private float maxSlopeAngle = 35f;
	private float wallRunRotation;
    private float slideSlowdown = 0.2f;
	private float actualWallRotation;
	private float wallRotationVel;
	private float desiredX;
	private float xRotation;
	private float sensMultiplier = 1f;
	private float jumpCooldown = 0.25f;
	private float x;
	private float y;
	private float vel;

    //Private bools
	private bool readyToJump;
	private bool jumping;
	private bool sprinting;
    private bool crouching;
	private bool wallRunning;
    private bool cancelling;
	private bool readyToWallrun = true;
    private bool airborne;
    private bool onGround;
	private bool surfing;
	private bool cancellingGrounded;
	private bool cancellingWall;
	private bool cancellingSurf;
	public bool isSliding = false;

    //Private Vector3's
	private Vector3 grapplePoint;
	private Vector3 normalVector;
	private Vector3 wallNormalVector;
	private Vector3 wallRunPos;
	private Vector3 previousLookdir;

    //Private int
	private int nw;

	private PlayerAudio audioPlayer;
    
    //Instance
	public static PlayerMovement Instance { get; private set; }

	private void Awake()
	{
		Instance = this;
		rb = GetComponent<Rigidbody>();
	}

	private void Start()
	{
		playerCollider = GetComponent<Collider>();
		Cursor.lockState = CursorLockMode.Locked;
		Cursor.visible = false;
		readyToJump = true;
		wallNormalVector = Vector3.up;
		playerCrouch = GetComponent<PlayerCrouch>();
		audioPlayer = GetComponent<PlayerAudio>();

	}

	private void LateUpdate()
	{
        //For wallrunning
	    WallRunning();
	}

	private void FixedUpdate()
	{
        //For moving
		Movement();
	}

	private void Update()
	{
        //Input
		MyInput();
        //Looking around
		Look();
	}

    //Player input
	private void MyInput()
	{
		x = Input.GetAxisRaw("Horizontal");
		y = Input.GetAxisRaw("Vertical");
		jumping = Input.GetButton("Jump");
		crouching = Input.GetKey(KeyCode.LeftShift);
		if (Input.GetKeyDown(KeyCode.LeftShift))
		{
			StartCrouch();
		}
		if (Input.GetKeyUp(KeyCode.LeftShift))
		{
			StopCrouch();
		}
	}

    //Scale player down
	private void StartCrouch()
	{
		float num = 400f;
		base.transform.localScale = new Vector3(1f, 0.5f, 1f);
		base.transform.position = new Vector3(base.transform.position.x, base.transform.position.y - 0.5f, base.transform.position.z);
		isSliding = true;
		if (rb.velocity.magnitude > 0.1f && grounded)
		{
			rb.AddForce(orientation.transform.forward * num);
		}
	}

    //Scale player to original size
	private void StopCrouch()
	{
		base.transform.localScale = new Vector3(1f, 1.5f, 1f);
		base.transform.position = new Vector3(base.transform.position.x, base.transform.position.y + 0.5f, base.transform.position.z);
		isSliding = false;
	}

    //Moving around with WASD
	private void Movement()
	{
		rb.AddForce(Vector3.down * Time.deltaTime * 10f);
		Vector2 mag = FindVelRelativeToLook();
		float num = mag.x;
		float num2 = mag.y;
		CounterMovement(x, y, mag);
		if (readyToJump && jumping)
		{
			Jump();
		}
		float num3 = walkSpeed;
		if (sprinting)
		{
			num3 = runSpeed;
		}
		if (crouching && grounded && readyToJump)
		{
			rb.AddForce(Vector3.down * Time.deltaTime * 3000f);
			return;
		}
		if (x > 0f && num > num3)
		{
			x = 0f;
		}
		if (x < 0f && num < 0f - num3)
		{
			x = 0f;
		}
		if (y > 0f && num2 > num3)
		{
			y = 0f;
		}
		if (y < 0f && num2 < 0f - num3)
		{
			y = 0f;
		}
		float num4 = 1f;
		float num5 = 1f;
		if (!grounded)
		{
			num4 = 0.5f;
			num5 = 0.5f;
		}
		if (grounded && crouching)
		{
			num5 = 0f;
		}
		if (wallRunning)
		{
			num5 = 0.3f;
			num4 = 0.3f;
		}
		if (surfing)
		{
			num4 = 0.7f;
			num5 = 0.3f;
		}
		rb.AddForce(orientation.transform.forward * y * moveSpeed * Time.deltaTime * num4 * num5);
		rb.AddForce(orientation.transform.right * x * moveSpeed * Time.deltaTime * num4);
	}

    //Ready to jump again
	private void ResetJump()
	{
		readyToJump = true;
	}

    //Player go fly
	private void Jump()
	{
        if ((grounded || wallRunning || surfing) && readyToJump)
		{
		    MonoBehaviour.print("jumping");
		    Vector3 velocity = rb.velocity;
		    readyToJump = false;
		    rb.AddForce(Vector2.up * jumpForce * 1.5f);
		    rb.AddForce(normalVector * jumpForce * 0.5f);
		    if (rb.velocity.y < 0.5f)
		    {
			    rb.velocity = new Vector3(velocity.x, 0f, velocity.z);
		    }
		    else if (rb.velocity.y > 0f)
		    {
			    rb.velocity = new Vector3(velocity.x, velocity.y / 2f, velocity.z);
		    }
		    if (wallRunning)
		    {
			    rb.AddForce(wallNormalVector * jumpForce * 3f);
		    }
		    Invoke("ResetJump", jumpCooldown);
		    if (wallRunning)
		    {
			    wallRunning = false;
		    }
			if (audioPlayer != null) audioPlayer.PlayJump();
        }
	}

    //Looking around by using your mouse
	private void Look()
	{
		float num = Input.GetAxis("Mouse X") * sensitivity * Time.fixedDeltaTime * sensMultiplier;
		float num2 = Input.GetAxis("Mouse Y") * sensitivity * Time.fixedDeltaTime * sensMultiplier;
		desiredX = playerCam.transform.localRotation.eulerAngles.y + num;
		xRotation -= num2;
		xRotation = Mathf.Clamp(xRotation, -90f, 90f);
		FindWallRunRotation();
		actualWallRotation = Mathf.SmoothDamp(actualWallRotation, wallRunRotation, ref wallRotationVel, 0.2f);
		playerCam.transform.localRotation = Quaternion.Euler(xRotation, desiredX, actualWallRotation);
		orientation.transform.localRotation = Quaternion.Euler(0f, desiredX, 0f);
	}

    //Make the player movement feel good 
	private void CounterMovement(float x, float y, Vector2 mag)
	{
		if (!grounded || jumping)
		{
			return;
		}
		float num = 0.16f;
		float num2 = 0.01f;
		if (crouching)
		{
			rb.AddForce(moveSpeed * Time.deltaTime * -rb.velocity.normalized * slideSlowdown);
			return;
		}
		if ((Math.Abs(mag.x) > num2 && Math.Abs(x) < 0.05f) || (mag.x < 0f - num2 && x > 0f) || (mag.x > num2 && x < 0f))
		{
			rb.AddForce(moveSpeed * orientation.transform.right * Time.deltaTime * (0f - mag.x) * num);
		}
		if ((Math.Abs(mag.y) > num2 && Math.Abs(y) < 0.05f) || (mag.y < 0f - num2 && y > 0f) || (mag.y > num2 && y < 0f))
		{
			rb.AddForce(moveSpeed * orientation.transform.forward * Time.deltaTime * (0f - mag.y) * num);
		}
		if (Mathf.Sqrt(Mathf.Pow(rb.velocity.x, 2f) + Mathf.Pow(rb.velocity.z, 2f)) > walkSpeed)
		{
			float num3 = rb.velocity.y;
			Vector3 vector = rb.velocity.normalized * walkSpeed;
			rb.velocity = new Vector3(vector.x, num3, vector.z);
		}
	}

	public Vector2 FindVelRelativeToLook()
	{
		float current = orientation.transform.eulerAngles.y;
		float target = Mathf.Atan2(rb.velocity.x, rb.velocity.z) * 57.29578f;
		float num = Mathf.DeltaAngle(current, target);
		float num2 = 90f - num;
		float magnitude = rb.velocity.magnitude;
		return new Vector2(y: magnitude * Mathf.Cos(num * ((float)Math.PI / 180f)), x: magnitude * Mathf.Cos(num2 * ((float)Math.PI / 180f)));
	}

	private void FindWallRunRotation()
	{
		if (!wallRunning)
		{
			wallRunRotation = 0f;
			return;
		}

		// Determine wall side
		float targetAngle = 0f;
		if (Mathf.Abs(wallNormalVector.x - 1f) < 0.1f)
			targetAngle = 90f;
		else if (Mathf.Abs(wallNormalVector.x + 1f) < 0.1f)
			targetAngle = 270f;
		else if (Mathf.Abs(wallNormalVector.z - 1f) < 0.1f)
			targetAngle = 0f;
		else if (Mathf.Abs(wallNormalVector.z + 1f) < 0.1f)
			targetAngle = 180f;

		// Use signed angle for cleaner rotation
		targetAngle = Vector3.SignedAngle(Vector3.forward, wallNormalVector, Vector3.up);
		float currentYaw = playerCam.transform.rotation.eulerAngles.y;
		float delta = Mathf.DeltaAngle(currentYaw, targetAngle);

		// Tilt camera
		wallRunRotation = (-delta / 90f) * 15f;

		// Auto-cancel based on angle and input
		if (!readyToWallrun) return;

		if ((Mathf.Abs(wallRunRotation) < 4f && y > 0f && Mathf.Abs(x) < 0.1f) ||
			(Mathf.Abs(wallRunRotation) > 22f && y < 0f && Mathf.Abs(x) < 0.1f))
		{
			if (!cancelling)
			{
				cancelling = true;
				CancelInvoke("CancelWallrun");
				Invoke("CancelWallrun", 0.2f);
			}
		}
		else
		{
			cancelling = false;
			CancelInvoke("CancelWallrun");
		}
	}


	private void CancelWallrun()
	{
		MonoBehaviour.print("cancelled");
		Invoke("GetReadyToWallrun", 0.1f);
		rb.AddForce(wallNormalVector * 600f);
		readyToWallrun = false;
	}

	private void GetReadyToWallrun()
	{
		readyToWallrun = true;
	}

	// These values are tunable
	[SerializeField] private float wallJumpUpForce = 12f;
	[SerializeField] private float wallJumpOutForce = 10f;
	[SerializeField] private float wallJumpForwardForce = 7f;

	private bool wallRunStarted = false;

	// Handles actual wall-running physics
	private void WallRunning()
	{
		if (wallRunning)
		{
			if (!wallRunStarted)
			{
				// Instead of killing vertical velocity, just add a small boost
    			Vector3 upwardBoost = Vector3.up * 4f; // Small lift (optional)
    			Vector3 forwardBoost = orientation.forward * 4f; // Helps keep speed

				if (audioPlayer != null) audioPlayer.PlayWallRun();

    			// Don't reset velocity — just add on top
    			rb.AddForce(upwardBoost * 1.25f + forwardBoost * 1.25f, ForceMode.VelocityChange);

    			wallRunStarted = true;
			}


			// Stay attached to the wall
			rb.AddForce(-wallNormalVector * Time.deltaTime * moveSpeed);

			// Light gravity compensation
			float gravityCompensation = 1.5f;
			rb.AddForce(Vector3.up * rb.mass * gravityCompensation);

			// Wall jump input
			if (Input.GetKeyDown(KeyCode.Space))
			{
				WallJump();
			}
		}
		else
		{
			wallRunStarted = false;
		}
	}

	// Wall jump logic
	private void WallJump()
	{
    	// Preserve existing horizontal velocity (ignore vertical for better control)
    	Vector3 horizontalVelocity = new Vector3(rb.velocity.x, 0, rb.velocity.z);

    	// Calculate jump impulse direction:
    	Vector3 jumpImpulse = Vector3.up * wallJumpUpForce               // vertical lift
    	                    + (-wallNormalVector) * wallJumpOutForce      // push away from the wall
    	                    + orientation.forward * wallJumpForwardForce; // forward momentum

    	// Combine your current horizontal velocity with the jump impulse
    	Vector3 finalVelocity = horizontalVelocity + jumpImpulse * 1.5f;

    	// Apply final velocity change (overrides velocity but keeps momentum feel)
    	rb.velocity = finalVelocity;

    	// Cancel wallrun state
    	wallRunning = false;
    	wallRunStarted = false;

    	// Optional cooldown for wallrun reactivation
    	CancelInvoke("CancelWallrun");
    	Invoke("GetReadyToWallrun", 0.1f);
    	readyToWallrun = false;
	}




	private bool IsFloor(Vector3 v)
	{
		return Vector3.Angle(Vector3.up, v) < maxSlopeAngle;
	}

	private bool IsSurf(Vector3 v)
	{
		float num = Vector3.Angle(Vector3.up, v);
		if (num < 89f)
		{
			return num > maxSlopeAngle;
		}
		return false;
	}

	private bool IsWall(Vector3 v)
	{
		return Math.Abs(90f - Vector3.Angle(Vector3.up, v)) < 0.1f;
	}

	private bool IsRoof(Vector3 v)
	{
		return v.y == -1f;
	}

	private void StartWallRun(Vector3 normal)
	{
		if (!grounded && readyToWallrun)
		{
			wallNormalVector = normal;
			float num = 20f;
			if (!wallRunning)
			{
				rb.velocity = new Vector3(rb.velocity.x, 0f, rb.velocity.z);
				rb.AddForce(Vector3.up * num, ForceMode.Impulse);
			}
			wallRunning = true;
		}
	}

	private void OnCollisionStay(Collision other)
	{
		int layer = other.gameObject.layer;
		if ((int)whatIsGround != ((int)whatIsGround | (1 << layer)))
		{
			return;
		}
		for (int i = 0; i < other.contactCount; i++)
		{
			Vector3 normal = other.contacts[i].normal;
			if (IsFloor(normal))
			{
				if (!grounded) // only play land if just hit ground
				{
				    if (audioPlayer != null) audioPlayer.PlayLand();
				}

				
				if (wallRunning)
				{
					wallRunning = false;
				}
				grounded = true;
				normalVector = normal;
				cancellingGrounded = false;
				CancelInvoke("StopGrounded");
			}
			if (IsWall(normal) && layer == LayerMask.NameToLayer("Ground"))
			{
				StartWallRun(normal);
				onWall = true;
				cancellingWall = false;
				CancelInvoke("StopWall");
			}
			if (IsSurf(normal))
			{
				surfing = true;
				cancellingSurf = false;
				CancelInvoke("StopSurf");
			}
			IsRoof(normal);
		}
		float num = 3f;
		if (!cancellingGrounded)
		{
			cancellingGrounded = true;
			Invoke("StopGrounded", Time.deltaTime * num);
		}
		if (!cancellingWall)
		{
			cancellingWall = true;
			Invoke("StopWall", Time.deltaTime * num);
		}
		if (!cancellingSurf)
		{
			cancellingSurf = true;
			Invoke("StopSurf", Time.deltaTime * num);
		}
	}

	private void StopGrounded()
	{
		grounded = false;
	}

	private void StopWall()
	{
		onWall = false;
		wallRunning = false;
	}

	private void StopSurf()
	{
		surfing = false;
	}

	public Vector3 GetVelocity()
	{
		return rb.velocity;
	}

	public float GetFallSpeed()
	{
		return rb.velocity.y;
	}

	public Collider GetPlayerCollider()
	{
		return playerCollider;
	}

	public Transform GetPlayerCamTransform()
	{
		return playerCam.transform;
	}

	public bool IsCrouching()
	{
		return crouching;
	}

	public Rigidbody GetRb()
	{
		return rb;
	}
}