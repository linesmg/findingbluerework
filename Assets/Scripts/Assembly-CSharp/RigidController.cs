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

    private bool grounded;
    private int state; // 0 = стоит, 1 = сидит, 2 = бежит
    private float speed;
    private float airStartY;
    private Transform myTransform;
    private Rigidbody rb;
    private CapsuleCollider capsuleCollider;
    public float standingCameraY = 0.25f; // Высота камеры стоя
    public float crouchCameraY = 0f;      // Высота камеры сидя

    public virtual void Awake()
    {
        myTransform = transform;
        rb = GetComponent<Rigidbody>();
        capsuleCollider = GetComponent<CapsuleCollider>();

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

    public virtual void Update()
    {
        if (Time.timeScale <= 0f) return;

        // Проверка на Ctrl, C и мобильную кнопку CROUCH
        bool crouchHeld = Input.GetKey(KeyCode.LeftControl) || Input.GetKey(KeyCode.C)
                          || MobileInputBridge.CrouchHeld || MobileInputBridge.CrouchToggled;

        // Проверка на бег (Shift или мобильный джойстик)
        bool runHeld = Input.GetKey(KeyCode.LeftShift) || MobileInputBridge.IsRunning;

        if (crouchHeld)
        {
            state = 1; // Присел
            speed = crouchSpeed;
        }
        else if (runHeld && grounded)
        {
            state = 2; // Бежит
            speed = runSpeed;
        }
        else
        {
            state = 0; // Стоит
            speed = walkSpeed;
        }

        UpdateColliderAndCamera();
    }

    private void UpdateColliderAndCamera()
    {
        if (capsuleCollider != null)
        {
            if (state == 1) // Присел
            {
                capsuleCollider.height = 1.2f;
                capsuleCollider.center = new Vector3(0f, -0.4f, 0f);
            }
            else // Стоит
            {
                capsuleCollider.height = 2.0f;
                capsuleCollider.center = Vector3.zero;
            }
        }

        if (mainCameraGO != null)
        {
            // Камера едет к значению crouchCameraY (0) или standingCameraY (0.25)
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

            bool jumpPressed = Input.GetButton("Jump") || MobileInputBridge.JumpDown || MobileInputBridge.JumpHeld;
            if (canJump && jumpPressed)
            {
                rb.velocity = new Vector3(velocity.x, CalculateJumpVerticalSpeed(), velocity.z);
                grounded = false;
                airStartY = myTransform.position.y;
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
        if (!grounded)
        {
            PlayAnimSafe(fallAnimGO, "Fall", QueueMode.PlayNow, 0.3f);
            bool isLanding = false;
            foreach (ContactPoint contact in collision.contacts)
            {
                if (contact.normal.y > 0.6f)
                {
                    isLanding = true;
                    break;
                }
            }

            float fallDistance = airStartY - myTransform.position.y;
            float fallSpeed = -collision.relativeVelocity.y;
            if (isLanding && fallDistance > 5.5f && fallSpeed > 14f && runSpeed != 50f)
            {
                float dmg = (fallDistance - 4.5f) * 14f * Mathf.Max(1, fallDamageMultiplier);
                SendMessage("PlayerDamage", Mathf.RoundToInt(dmg), SendMessageOptions.DontRequireReceiver);
            }
            airStartY = myTransform.position.y;
        }
    }

    public virtual IEnumerator MaxPower()
    {
        if (highSpeed != null) highSpeed.SetActive(true);
        walkSpeed = 40f;
        runSpeed = 50f;
        jumpHeight = 15f;

        yield return new WaitForSeconds(15f);

        if (highSpeed != null) highSpeed.SetActive(false);
        walkSpeed = 8f;
        runSpeed = 12f;
        jumpHeight = 1.5f;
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
