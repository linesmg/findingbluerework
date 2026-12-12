using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[Serializable]
[RequireComponent(typeof(Rigidbody), typeof(CapsuleCollider))]
public class RigidController : MonoBehaviour
{
    // --- Публичные поля (НЕ МЕНЯТЬ ИМЕНА) ---
    public float proneSpeed;
    public float crouchSpeed;
    public float walkSpeed;
    public float runSpeed;
    public float runSkillLevel;
    public float gravitySkillLevel;
    public int fallDamageMultiplier;
    public GameObject fallAnimGO;
    public float inAirControl;
    public float gravity;
    public float maxVelocityChange;
    public bool canJump;
    public float jumpHeight;
    public AudioClip fallSound;
    public GameObject playerWeapons;
    public bool grounded;
    public float proneHeight;
    public int state;
    public float moveSpeed;
    public Vector3 targetVelocity;
    public bool onLadder;
    public float climbSpeed;
    public bool canClimb;
    public GameObject radarObject;
    public GameObject bottom;

    // EZGUI (могут быть null)
    public UIButton waterEffect;
    public UIButton highSpeed;
    public VCAnalogJoystickBase joy;
    public EZButtoncs ttp;

    // --- Приватные поля ---
    private bool sliding;
    private float airStartY;
    private float speed;
    private bool limitDiagonalSpeed;
    private float normalHeight;
    private float crouchHeight;
    private float crouchingHeight;
    private RaycastHit hit;
    private Transform myTransform;
    private float rayDistance;
    private GameObject mainCameraGO;
    private GameObject weaponCameraGO;
    private bool runMode;
    private PlayerDamageNew pDamage;
    private Animation cachedWeaponsAnim;
    private string lastPlayedClip = string.Empty;

    // Кэш компонентов (БАГ 6)
    private Rigidbody _rb;
    private CapsuleCollider _capsule;

    // Кэш джойстика
    private float _nextJoyRetryTime = 0f;

    // Флаг MaxPower (БАГ 5)
    private bool _isMaxPowerMode;

    public RigidController()
    {
        proneSpeed = 1f;
        crouchSpeed = 2f;
        walkSpeed = 8f;
        runSpeed = 20f;
        fallDamageMultiplier = 2;
        inAirControl = 0.1f;
        gravity = 20f;
        maxVelocityChange = 10f;
        canJump = true;
        jumpHeight = 2f;
        speed = 10f;
        limitDiagonalSpeed = true;
        normalHeight = 0.5f;
        crouchHeight = -0.2f;
        crouchingHeight = 0.3f;
        proneHeight = -0.7f;
        moveSpeed = 2f;
        targetVelocity = Vector3.zero;
        climbSpeed = 10f;
    }

    public virtual void Awake()
    {
        radarObject = GameObject.Find("Radar");
        bottom = GameObject.Find("limitdeadlineForPlayerAndEnemy");

        GameObject ezButtonObj = GameObject.Find("EZButtonController");
        if (ezButtonObj != null)
        {
            ttp = ezButtonObj.GetComponent("EZButtoncs") as EZButtoncs;
        }

        if (highSpeed != null)
        {
            highSpeed.transform.position += new Vector3(210f, -120f, 0f);
        }

        _rb = GetComponent<Rigidbody>();
        _capsule = GetComponent<CapsuleCollider>();
        _rb.freezeRotation = true;
        _rb.useGravity = false;

        myTransform = base.transform;

        Transform camRoot = transform.Find("MainCameraRoot");
        mainCameraGO = camRoot != null ? camRoot.gameObject : GameObject.Find("Main Camera");
        Transform weapRoot = transform.Find("WeaponCameraRoot");
        weaponCameraGO = weapRoot != null ? weapRoot.gameObject : GameObject.Find("Weapon Camera");

        rayDistance = _capsule.height * 0.5f + _capsule.radius;

        cachedWeaponsAnim = GetAnimComponent(playerWeapons);
        if (cachedWeaponsAnim != null)
        {
            cachedWeaponsAnim.wrapMode = WrapMode.Loop;
        }
    }

    public virtual void Start()
    {
        pDamage = (PlayerDamageNew)GetComponent("PlayerDamageNew");
        if (radarObject != null)
        {
            radarObject.SetActive(true);
        }
    }

    private void TryCacheJoystick()
    {
        if (joy != null) return;
        if (Time.time < _nextJoyRetryTime) return;
        _nextJoyRetryTime = Time.time + 2f;
        try
        {
            joy = VCAnalogJoystickBase.GetInstance("ezstick");
        }
        catch
        {
            joy = null;
        }
    }

    public virtual void FixedUpdate()
    {



        TryCacheJoystick();

        float num = (joy != null) ? joy.AxisX : MobileInputBridge.MoveX;
        if (Input.GetAxis("Horizontal") != 0f)
            num = Input.GetAxis("Horizontal");

        float num2 = (joy != null) ? joy.AxisY : MobileInputBridge.MoveY;
        if (Input.GetAxis("Vertical") != 0f)
            num2 = Input.GetAxis("Vertical");

        // --- БАГ 2: Правильная диагональ (не быстрее по диагонали) ---
        Vector2 input2D = new Vector2(num, num2);
        if (limitDiagonalSpeed && input2D.magnitude > 1f)
        {
            input2D = input2D.normalized;
        }
        num = input2D.x;
        num2 = input2D.y;

        if (grounded)
        {
            if (state == 0 && Physics.Raycast(myTransform.position, -Vector3.up, out hit, rayDistance))
            {
                if (!(Vector3.Angle(hit.normal, Vector3.up) <= 30f))
                {
                    sliding = true;
                    _rb.AddRelativeForce(-Vector3.up * 500f);
                }
                else
                {
                    sliding = false;
                }
            }

            targetVelocity = new Vector3(num, 0f, num2);
            targetVelocity = myTransform.TransformDirection(targetVelocity);
            targetVelocity *= speed;

            Vector3 velocity = _rb.velocity;
            Vector3 force = targetVelocity - velocity;
            force.x = Mathf.Clamp(force.x, 0f - maxVelocityChange, maxVelocityChange);
            force.z = Mathf.Clamp(force.z, 0f - maxVelocityChange, maxVelocityChange);
            force.y = 0f;
            _rb.AddForce(force, ForceMode.VelocityChange);

                    if ((canJump && ((ttp != null && ttp.btpress6) || MobileInputBridge.JumpDown || MobileInputBridge.JumpHeld)) || (canJump && Input.GetButton("Jump") && state == 0))
            {
                _rb.velocity = new Vector3(velocity.x, CalculateJumpVerticalSpeed(), velocity.z);
            }

            if (Input.GetButton("Use") && onLadder)
            {
                canClimb = true;
                _rb.velocity = new Vector3(velocity.x, CalculateJumpVerticalSpeed(), velocity.z);
            }

            // --- БАГ 1: Бег по Shift (независимо от EZGUI) ---
            if (state == 0)
            {
                bool isShiftHeld = Input.GetKey(KeyCode.LeftShift) || Input.GetKey(KeyCode.RightShift);
                bool isUiRunHeld = (ttp != null && ttp.btactiveR) || MobileInputBridge.IsRunning;

                if (grounded && (isShiftHeld || isUiRunHeld))

                {
                    speed = runSpeed + runSkillLevel;
                }
                else
                {
                    speed = walkSpeed;
                }
            }
            else if (state == 1)
            {
                speed = crouchSpeed;
            }
            else if (state == 2)
            {
                speed = proneSpeed;
            }
        }
        else if (onLadder && canClimb)
        {
            targetVelocity = new Vector3(0f, Input.GetAxis("Vertical"), 0f);
            targetVelocity *= climbSpeed;
            targetVelocity = myTransform.TransformDirection(targetVelocity);
            Vector3 force2 = targetVelocity - _rb.velocity;
            force2.x = Mathf.Clamp(force2.x, 0f - maxVelocityChange, maxVelocityChange);
            force2.y = Mathf.Clamp(force2.y, 0f - maxVelocityChange, maxVelocityChange);
            force2.z = 0f;
            _rb.AddForce(force2, ForceMode.VelocityChange);
        }
        else
        {
            targetVelocity = new Vector3(Input.GetAxis("Horizontal"), 0f, Input.GetAxis("Vertical"));
            targetVelocity = base.transform.TransformDirection(targetVelocity) * inAirControl;
            _rb.AddForce(targetVelocity, ForceMode.VelocityChange);
        }

        if (!onLadder)
        {
            canClimb = false;
        }

        if (!canClimb)
        {
            // БАГ 7: Гравитация применяется корректно
            _rb.AddForce(new Vector3(0f, (0f - gravity + gravitySkillLevel) * _rb.mass, 0f));
        }

        if (grounded)
        {
            airStartY = myTransform.position.y;
        }

        // ВАЖНО: Возвращаем оригинальную логику сброса, чтобы не сломать физику (как было в декомпиляции)
        grounded = false;
        onLadder = false;
    }

    public virtual void OnCollisionStay(Collision col)
    {
        int i = 0;
        ContactPoint[] contacts = col.contacts;
        for (int num = contacts.Length; i < num; i++)
        {
            if (!(Vector3.Angle(contacts[i].normal, Vector3.up) >= 45f))
            {
                grounded = true;
            }
        }
    }

    public virtual void OnTriggerStay(Collider other)
    {
        if (other.gameObject.tag == "Ladder")
        {
            onLadder = true;
            grounded = false;
        }
    }

    public virtual void HitJumpPad(float velocity)
    {
        float z = _rb.velocity.z + velocity;
        Vector3 velocity2 = _rb.velocity;
        velocity2.z = z;
        _rb.velocity = velocity2;
    }

    public virtual void OnCollisionEnter(Collision collision)
    {
        if (!grounded)
        {
            PlayAnimSafe(fallAnimGO, "Fall", QueueMode.PlayNow, 0.3f);

            bool isLanding = false;
            ContactPoint[] contacts = collision.contacts;
            for (int i = 0; i < contacts.Length; i++)
            {
                if (contacts[i].normal.y > 0.6f)
                {
                    isLanding = true;
                }
            }

            float fallDistance = airStartY - myTransform.position.y;
            float fallSpeed = 0f - collision.relativeVelocity.y;

            // БАГ 5: Заменили runSpeed != 50f на флаг
            if (isLanding && fallDistance > 5.5f && fallSpeed > 14f && !_isMaxPowerMode)
            {
                float dmg = (fallDistance - 4.5f) * 14f * Mathf.Max(1, fallDamageMultiplier);

                // БАГ 4: Прямой вызов с приведением к int (ошибка CS1503)
                if (pDamage != null)
                {
                    pDamage.PlayerDamage(Mathf.RoundToInt(dmg));
                }
            }

            airStartY = myTransform.position.y;
        }
    }

    public virtual float CalculateJumpVerticalSpeed()
    {
        // БАГ 7: Учет gravitySkillLevel в формуле
        float effectiveGravity = gravity - gravitySkillLevel;
        if (effectiveGravity <= 0.001f)
        {
            effectiveGravity = 0.001f;
        }
        return Mathf.Sqrt(2f * jumpHeight * effectiveGravity);
    }

    public virtual void Update()
    {
        if (bottom != null && !(myTransform.position.y >= bottom.transform.position.y))
        {
            if (waterEffect != null)
            {
                waterEffect.Hide(false);
            }
            if (pDamage != null)
            {
                // Ошибка CS1503 исправлена: 50000 -> int
                pDamage.PlayerDamage(50000);
            }
        }

        Vector3 rigidVelocity = _rb.velocity;
        float horizontalSpeed = new Vector3(rigidVelocity.x, 0f, rigidVelocity.z).magnitude;
        float inputMag = new Vector2(Input.GetAxis("Horizontal"), Input.GetAxis("Vertical")).magnitude;
        bool isReallyMoving = grounded && horizontalSpeed > 0.5f && (inputMag > 0.05f || horizontalSpeed > walkSpeed);

        if (grounded)
        {
            if (!isReallyMoving)
            {
                PlayAnimSafe(playerWeapons, "IdleAnim", QueueMode.PlayNow, 0.3f);
            }
            else if (!(horizontalSpeed >= walkSpeed + 2f) && !(horizontalSpeed <= walkSpeed - 2f) && !Input.GetButton("Fire2"))
            {
                PlayAnimSafe(playerWeapons, "Walk", QueueMode.PlayNow, 0.3f);
            }
            else if (!(horizontalSpeed <= runSpeed - 2f))
            {
                PlayAnimSafe(playerWeapons, "Run", QueueMode.PlayNow, 0.3f);
            }
            else if (!(horizontalSpeed >= crouchSpeed + 1f) && !(horizontalSpeed <= crouchSpeed - 1f) && Input.GetButton("Fire2"))
            {
                PlayAnimSafe(playerWeapons, "CrouchAim", QueueMode.PlayNow, 0.3f);
            }
            else
            {
                PlayAnimSafe(playerWeapons, "IdleAnim", QueueMode.PlayNow, 0.3f);
            }
        }
        else
        {
            // В воздухе Fall
            PlayAnimSafe(playerWeapons, "Fall", QueueMode.PlayNow, 0.3f);
        }

        // Камера
        if (mainCameraGO != null)
        {
            if (!(mainCameraGO.transform.localPosition.y <= normalHeight))
            {
                SetLocalY(mainCameraGO, normalHeight);
            }
            else if (!(mainCameraGO.transform.localPosition.y >= proneHeight))
            {
                SetLocalY(mainCameraGO, proneHeight);
            }
        }

        if (mainCameraGO != null && weaponCameraGO != null)
        {
            SetLocalY(weaponCameraGO, mainCameraGO.transform.localPosition.y);
        }

        bool crouchHeld = Input.GetKey(KeyCode.LeftControl) || Input.GetKey(KeyCode.C);
        if (crouchHeld)
        {
            if (state == 0 || state == 2)
            {
                state = 1;
            }
        }
        else
        {
            if (state == 1)
            {
                if (!Physics.Raycast(myTransform.position + Vector3.up * 0.5f, Vector3.up, 2f))
                {
                    state = 0;
                }
            }
        }

        if (state == 0)
        {
            _capsule.direction = 1;
            _capsule.height = 2f;
            _capsule.center = new Vector3(0f, 0f, 0f);
            if (mainCameraGO != null)
            {
                float y = Mathf.Min(mainCameraGO.transform.localPosition.y + Time.deltaTime * moveSpeed, normalHeight);
                SetLocalY(mainCameraGO, y);
            }
        }
        else if (state == 1)
        {
            _capsule.direction = 1;
            _capsule.height = 1.5f;
            _capsule.center = new Vector3(0f, -0.25f, 0f);
            if (mainCameraGO != null)
            {
                float y = Mathf.MoveTowards(mainCameraGO.transform.localPosition.y, crouchHeight, crouchingHeight * Time.deltaTime / 0.1f);
                SetLocalY(mainCameraGO, y);
            }
            if (Input.GetButtonDown("Jump") && !crouchHeld)
            {
                state = 0;
            }
        }
        else if (state == 2)
        {
            _capsule.direction = 2;
            _capsule.height = 0.5f;
            _capsule.center = new Vector3(0f, -0.5f, 0f);
            if (mainCameraGO != null)
            {
                float y = Mathf.MoveTowards(mainCameraGO.transform.localPosition.y, proneHeight, Mathf.Abs(proneHeight) * Time.deltaTime * (moveSpeed + _rb.velocity.magnitude));
                SetLocalY(mainCameraGO, y);
            }
            if (Input.GetButtonDown("Jump"))
            {
                state = 1;
            }
        }

        if (Input.GetButtonDown("GoProne"))
        {
            if (state == 0 || state == 1) state = 2;
            else if (state == 2) state = 0;
        }
    }

    private static void SetLocalY(GameObject go, float y)
    {
        Vector3 p = go.transform.localPosition;
        p.y = y;
        go.transform.localPosition = p;
    }

    public virtual void Accelerate(float accelerateY, float accelerateZ)
    {
        grounded = false;
        _rb.AddRelativeForce(0f, accelerateY, accelerateZ);
    }

    public virtual IEnumerator MaxPower()
    {
        _isMaxPowerMode = true;

        if (highSpeed != null) highSpeed.Hide(false);
        walkSpeed = 40f;
        runSpeed = 50f;
        jumpHeight = 15f;

        yield return new WaitForSeconds(15f);

        if (highSpeed != null) highSpeed.Hide(true);
        walkSpeed = 8f;
        runSpeed = 12f;
        jumpHeight = 1.5f;

        _isMaxPowerMode = false;
    }

    private Animation GetAnimComponent(GameObject go)
    {
        if (go == null) return null;
        Animation a = go.GetComponent<Animation>();
        return a != null ? a : go.GetComponentInChildren<Animation>();
    }

    private AnimationState FindAnimationState(Animation animComp, string clipName)
    {
        if (animComp == null || string.IsNullOrEmpty(clipName)) return null;
        AnimationState exact = animComp[clipName];
        if (exact != null) return exact;
        foreach (AnimationState s in animComp)
        {
            if (s.name.StartsWith(clipName, StringComparison.OrdinalIgnoreCase))
            {
                return s;
            }
        }
        return null;
    }

    private void PlayAnimSafe(GameObject go, string clipName, QueueMode queueMode, float fadeLength)
    {
        Animation animComp = (go == playerWeapons && cachedWeaponsAnim != null) ? cachedWeaponsAnim : GetAnimComponent(go);
        if (animComp == null) return;

        AnimationState state = FindAnimationState(animComp, clipName);
        if (state == null) return;

        if (lastPlayedClip == state.name && animComp.IsPlaying(state.name)) return;

        lastPlayedClip = state.name;
        animComp.CrossFadeQueued(state.name, fadeLength, queueMode);
    }
}