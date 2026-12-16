using System.Collections;
using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
[RequireComponent(typeof(CapsuleCollider))]
public class RigidController : MonoBehaviour
{
    public float walkSpeed = 8f;
    public float runSpeed = 12f;
    public float crouchSpeed = 4f;
    public float gravity = 20f;
    public float maxVelocityChange = 10f;
    public bool canJump = true;
    public float jumpHeight = 1.5f;
    public float inAirControl = 0.35f;

    public GameObject waterEffect;
    public GameObject highSpeed;
    public GameObject fallAnimGO;
    public GameObject mainCameraGO;
    public int fallDamageMultiplier = 1;
    [HideInInspector] public EZButtoncs ttp;

    public float standingCameraY = 0.25f; // Высота камеры стоя
    public float crouchCameraY = 0f;      // Высота камеры сидя

    [Header("Footstep & Movement Audio (Optional)")]
    public AudioSource footstepAudioSource;
    public AudioClip[] footstepClips;
    public AudioClip jumpClip;
    public AudioClip landClip;
    public float walkStepInterval = 0.48f;
    public float runStepInterval = 0.32f;
    public float crouchStepInterval = 0.65f;

    private bool grounded;
    private int state; // 0 = стоит, 1 = сидит, 2 = бежит
    public bool IsCrouching => state == 1;
    public bool IsRunningState => state == 2;
    private float speed;
    private float airStartY;
    private bool wasRunningOnTakeoff;
    private Transform myTransform;
    private Rigidbody rb;
    private CapsuleCollider capsuleCollider;

    private float baseWalkSpeed;
    private float baseRunSpeed;
    private float baseJumpHeight;
    private bool isMaxPowerActive;
    private Coroutine maxPowerCoroutine;

    private SaveTool stScript;
    private float stepTimer;

    private float SoundVolume => PlayerPrefs.GetFloat("SoundVolume", 1f);
    private bool SoundOn => SoundVolume > 0.01f && (stScript == null || stScript.soundOn != 0);

    public virtual void Awake()
    {
        myTransform = transform;
        rb = GetComponent<Rigidbody>();
        capsuleCollider = GetComponent<CapsuleCollider>();

        GameObject saveObj = GameObject.Find("SaveTool");
        if (saveObj != null) stScript = saveObj.GetComponent<SaveTool>();

        if (footstepAudioSource == null)
            footstepAudioSource = GetComponent<AudioSource>();

        baseWalkSpeed = walkSpeed;
        baseRunSpeed = runSpeed;
        baseJumpHeight = jumpHeight;

        rb.freezeRotation = true;
        rb.useGravity = false;

        if (mainCameraGO == null)
        {
            Camera cam = GetComponentInChildren<Camera>();
            if (cam != null) mainCameraGO = cam.gameObject;
        }

        if (capsuleCollider != null)
        {
            PhysicMaterial zeroFriction = new PhysicMaterial("PlayerZeroFriction")
            {
                dynamicFriction = 0f,
                staticFriction = 0f,
                bounciness = 0f,
                frictionCombine = PhysicMaterialCombine.Minimum,
                bounceCombine = PhysicMaterialCombine.Minimum
            };
            capsuleCollider.material = zeroFriction;
        }

        airStartY = myTransform.position.y;
    }

    private bool editorCrouchToggle;

    public virtual void Update()
    {
        if (Time.timeScale <= 0f) return;

        if (Input.GetKeyDown(KeyCode.C))
            editorCrouchToggle = !editorCrouchToggle;

        bool crouchHeld = Input.GetKey(KeyCode.LeftControl) || editorCrouchToggle
                          || MobileInputBridge.CrouchHeld || MobileInputBridge.CrouchToggled;

        bool runHeld = Input.GetKey(KeyCode.LeftShift) || MobileInputBridge.IsRunning;

        if (state == 1 && !crouchHeld && !CanStandUp())
            crouchHeld = true;

        if (crouchHeld)
        {
            state = 1; // Присел
            speed = crouchSpeed;
            if (grounded) wasRunningOnTakeoff = false;
        }
        else if (runHeld && (grounded || wasRunningOnTakeoff))
        {
            state = 2; // Бежит (и сохраняет скорость разбега в прыжке)
            speed = runSpeed;
            if (grounded) wasRunningOnTakeoff = true;
        }
        else
        {
            state = 0; // Стоит
            speed = walkSpeed;
            if (grounded) wasRunningOnTakeoff = false;
        }

        UpdateColliderAndCamera();
        UpdateFootsteps();
    }

    private void UpdateFootsteps()
    {
        if (!grounded || footstepClips == null || footstepClips.Length == 0)
        {
            stepTimer = 0f;
            return;
        }

        float horizSpeed = new Vector3(rb.velocity.x, 0f, rb.velocity.z).magnitude;
        if (horizSpeed < 0.8f)
        {
            stepTimer = 0f;
            return;
        }

        float interval = (state == 1) ? crouchStepInterval : ((state == 2) ? runStepInterval : walkStepInterval);
        stepTimer -= Time.deltaTime;
        if (stepTimer <= 0f)
        {
            stepTimer = Mathf.Max(0.15f, interval);
            AudioClip clip = footstepClips[Random.Range(0, footstepClips.Length)];
            PlayMovementClip(clip, state == 1 ? 0.5f : 0.8f);
        }
    }

    private void PlayMovementClip(AudioClip clip, float volumeScale = 1f)
    {
        if (!SoundOn || clip == null) return;
        float vol = SoundVolume * volumeScale;
        if (footstepAudioSource != null && footstepAudioSource.enabled)
        {
            footstepAudioSource.PlayOneShot(clip, vol);
        }
        else
        {
            AudioSource.PlayClipAtPoint(clip, myTransform.position, vol);
        }
    }

    private bool CanStandUp()
    {
        if (capsuleCollider == null) return true;

        float r = Mathf.Max(0.1f, capsuleCollider.radius * 0.9f);
        Vector3 topSphereOrigin = myTransform.TransformPoint(new Vector3(0f, 0.2f - r, 0f));
        RaycastHit[] hits = Physics.SphereCastAll(topSphereOrigin, r, myTransform.up, 0.8f, ~0, QueryTriggerInteraction.Ignore);

        for (int i = 0; i < hits.Length; i++)
        {
            Collider col = hits[i].collider;
            if (col == null || col.transform.IsChildOf(myTransform.root)) continue;
            return false;
        }

        return true;
    }

    private void UpdateColliderAndCamera()
    {
        if (capsuleCollider != null)
        {
            if (state == 1)
            {
                capsuleCollider.height = 1.2f;
                capsuleCollider.center = new Vector3(0f, -0.4f, 0f);
            }
            else
            {
                capsuleCollider.height = 2.0f;
                capsuleCollider.center = Vector3.zero;
            }
        }

        if (mainCameraGO != null)
        {
            float targetY = (state == 1) ? crouchCameraY : standingCameraY;
            Vector3 camPos = mainCameraGO.transform.localPosition;
            camPos.y = Mathf.MoveTowards(camPos.y, targetY, Time.deltaTime * 8f);
            mainCameraGO.transform.localPosition = camPos;
        }
    }

    public virtual void FixedUpdate()
    {
        float inputX = Input.GetAxisRaw("Horizontal");
        float inputZ = Input.GetAxisRaw("Vertical");

        if (Mathf.Abs(MobileInputBridge.MoveX) > 0.01f) inputX = MobileInputBridge.MoveX;
        if (Mathf.Abs(MobileInputBridge.MoveY) > 0.01f) inputZ = MobileInputBridge.MoveY;

        if (GameHUDController.IsMultiplayerPaused)
        {
            inputX = 0f;
            inputZ = 0f;
        }

        Vector3 inputDir = Vector3.ClampMagnitude(new Vector3(inputX, 0f, inputZ), 1f);

        if (grounded)
        {
            Vector3 targetVelocity = myTransform.TransformDirection(inputDir) * speed;
            Vector3 velocity = rb.velocity;
            Vector3 velocityChange = targetVelocity - velocity;

            float accel = (inputDir.sqrMagnitude > 0.01f) ? maxVelocityChange : maxVelocityChange * 2.5f;
            velocityChange.x = Mathf.Clamp(velocityChange.x, -accel, accel);
            velocityChange.z = Mathf.Clamp(velocityChange.z, -accel, accel);
            velocityChange.y = 0f;

            rb.AddForce(velocityChange, ForceMode.VelocityChange);

            bool jumpPressed = !GameHUDController.IsMultiplayerPaused && (Input.GetButton("Jump") || MobileInputBridge.JumpDown || MobileInputBridge.JumpHeld);
            if (canJump && jumpPressed)
            {
                wasRunningOnTakeoff = (state == 2);
                rb.velocity = new Vector3(velocity.x, CalculateJumpVerticalSpeed(), velocity.z);
                grounded = false;
                airStartY = myTransform.position.y;
                PlayMovementClip(jumpClip, 0.9f);
            }
        }
        else
        {
            Vector3 wishDir = myTransform.TransformDirection(inputDir);
            if (wishDir.sqrMagnitude > 0.01f)
            {
                float airControl = Mathf.Max(0.25f, inAirControl);
                Vector3 targetAirVel = wishDir * speed;
                Vector3 currentHoriz = new Vector3(rb.velocity.x, 0f, rb.velocity.z);
                Vector3 airChange = (targetAirVel - currentHoriz) * airControl;
                airChange.y = 0f;
                rb.AddForce(airChange, ForceMode.VelocityChange);
            }
        }

        rb.AddForce(new Vector3(0f, -gravity * rb.mass, 0f));
        grounded = false;
    }

    public virtual void OnCollisionStay(Collision collision)
    {
        foreach (ContactPoint contact in collision.contacts)
        {
            if (contact.normal.y > 0.6f)
            {
                grounded = true;
                airStartY = myTransform.position.y;
                break;
            }
        }
    }

    public virtual void OnCollisionEnter(Collision collision)
    {
        if (grounded) return;

        bool isLanding = false;
        foreach (ContactPoint contact in collision.contacts)
        {
            if (contact.normal.y > 0.6f)
            {
                isLanding = true;
                break;
            }
        }

        if (!isLanding) return;

        PlayAnimSafe(fallAnimGO, "Fall", QueueMode.PlayNow, 0.3f);

        float fallDistance = airStartY - myTransform.position.y;
        float fallSpeed = Mathf.Abs(collision.relativeVelocity.y);
        if (fallSpeed > 3f)
            PlayMovementClip(landClip, 0.85f);

        if (fallDistance > 5.5f && fallSpeed > 14f && !isMaxPowerActive && runSpeed != 50f)
        {
            float dmg = (fallDistance - 4.5f) * 14f * Mathf.Max(1, fallDamageMultiplier);
            SendMessage("PlayerDamage", Mathf.RoundToInt(dmg), SendMessageOptions.DontRequireReceiver);
        }

        airStartY = myTransform.position.y;
    }

    public virtual IEnumerator MaxPower()
    {
        if (maxPowerCoroutine != null)
            StopCoroutine(maxPowerCoroutine);

        maxPowerCoroutine = StartCoroutine(MaxPowerRoutine());
        yield return maxPowerCoroutine;
    }

    private IEnumerator MaxPowerRoutine()
    {
        isMaxPowerActive = true;
        if (highSpeed != null) highSpeed.SetActive(true);
        walkSpeed = 40f;
        runSpeed = 50f;
        jumpHeight = 15f;

        yield return new WaitForSeconds(15f);

        if (highSpeed != null) highSpeed.SetActive(false);
        walkSpeed = baseWalkSpeed;
        runSpeed = baseRunSpeed;
        jumpHeight = baseJumpHeight;
        isMaxPowerActive = false;
        maxPowerCoroutine = null;
    }

    private float CalculateJumpVerticalSpeed()
    {
        return Mathf.Sqrt(2f * jumpHeight * gravity);
    }

    private void PlayAnimSafe(GameObject target, string clipName, QueueMode mode, float fadeLength)
    {
        if (target == null || string.IsNullOrEmpty(clipName)) return;
        Animation anim = target.GetComponent<Animation>();
        if (anim != null && anim[clipName] != null)
        {
            anim.CrossFadeQueued(clipName, fadeLength, mode);
        }
    }

    public virtual void Main() { }
}