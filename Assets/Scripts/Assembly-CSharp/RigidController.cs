using System;
using System.Collections;
using System.Collections.Generic;
using Boo.Lang;
using UnityEngine;
[Serializable]
[RequireComponent(typeof(Rigidbody), typeof(CapsuleCollider))]
public class RigidController : MonoBehaviour
{
[Serializable]
internal sealed class _0024MaxPower_0024438 : GenericGenerator<WaitForSeconds>
{
[Serializable]
internal sealed class _0024 : GenericGeneratorEnumerator<WaitForSeconds>, IEnumerator, IEnumerable<WaitForSeconds>
{
    internal RigidController _0024self__0024439;

    public _0024(RigidController self_)
    {
        _0024self__0024439 = self_;
    }

    public new IEnumerator<WaitForSeconds> GetEnumerator()
    {
        return this;
    }

    IEnumerator IEnumerable.GetEnumerator()
    {
        return this;
    }

    public override bool MoveNext()
    {
        int state = _state;
        int num;
        if (state != 2)
        {
            if (state != 1)
            {
                if (_0024self__0024439.highSpeed != null)
                {
                    _0024self__0024439.highSpeed.Hide(false);
                }
                _0024self__0024439.walkSpeed = 40f;
                _0024self__0024439.runSpeed = 50f;
                _0024self__0024439.jumpHeight = 15f;
                num = (Yield(2, new WaitForSeconds(15f)) ? 1 : 0);
                goto IL_00d3;
            }
        }
        else
        {
            if (_0024self__0024439.highSpeed != null)
            {
                _0024self__0024439.highSpeed.Hide(true);
            }
            _0024self__0024439.walkSpeed = 8f;
            _0024self__0024439.runSpeed = 12f;
            _0024self__0024439.jumpHeight = 1.5f;
            YieldDefault(1);
        }
        num = 0;
        goto IL_00d3;
        IL_00d3:
        return (byte)num != 0;
    }
}
 	internal RigidController _0024self__0024440;
 	public _0024MaxPower_0024438(RigidController self_)
 	{
 		_0024self__0024440 = self_;
 	}
 	public override IEnumerator<WaitForSeconds> GetEnumerator()
 	{
 		return new _0024(_0024self__0024440).GetEnumerator();
 	}
 }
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
 private bool sliding;
 private float airStartY;
 private float speed;
 private bool limitDiagonalSpeed;
 private bool crouching;
 private float normalHeight;
 private float crouchHeight;
 private float crouchingHeight;
 public float proneHeight;
 private RaycastHit hit;
 private Transform myTransform;
 private float rayDistance;
 private GameObject mainCameraGO;
 private GameObject weaponCameraGO;
 private bool runMode;
 public int state;
 public float moveSpeed;
 public Vector3 targetVelocity;
 public bool onLadder;
 public float climbSpeed;
 public bool canClimb;
 public GameObject radarObject;
 public GameObject bottom;
 private PlayerDamageNew pDamage;
 // EZGUI-поля. Могут быть null (в ремастере старый 03EZ GUI выключен).
 public UIButton waterEffect;
 public UIButton highSpeed;
 public VCAnalogJoystickBase joy;
 public EZButtoncs ttp;
 // Кеш анимации, чтобы не дёргать GetComponent каждый кадр.
 private Animation cachedWeaponsAnim;
 private string lastPlayedClip = string.Empty;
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
 	// EZGUI-объекты могут отсутствовать в ремастере — не падаем.
 	GameObject ezButtonObj = GameObject.Find("EZButtonController");
 	if (ezButtonObj != null)
 	{
 		ttp = ezButtonObj.GetComponent("EZButtoncs") as EZButtoncs;
 	}
 	if (highSpeed != null)
 	{
 		highSpeed.transform.position = highSpeed.transform.position + new Vector3(210f, -120f, 0f);
 	}
 	Rigidbody rb = GetComponent<Rigidbody>();
 	rb.freezeRotation = true;
 	rb.useGravity = false;
 	myTransform = base.transform;
 		Transform camRoot = transform.Find("MainCameraRoot");
	mainCameraGO = camRoot != null ? camRoot.gameObject : GameObject.Find("Main Camera");
	Transform weapRoot = transform.Find("WeaponCameraRoot");
	weaponCameraGO = weapRoot != null ? weapRoot.gameObject : GameObject.Find("Weapon Camera");
 	CapsuleCollider capsuleCollider = (CapsuleCollider)base.gameObject.GetComponent(typeof(CapsuleCollider));
 	rayDistance = capsuleCollider.height * 0.5f + capsuleCollider.radius;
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
 		radarObject.SetActiveRecursively(true);
 	}
 }
 public virtual void FixedUpdate()
 {
 	// EZGUI-джойстик может отсутствовать — просто не используем его.
 	joy = null;
 	try
 	{
 		joy = VCAnalogJoystickBase.GetInstance("ezstick");
 	}
 	catch
 	{
 		joy = null;
 	}
 	float num = (joy != null) ? joy.AxisX : 0f;
 	if (Input.GetAxis("Horizontal") != 0f)
 	{
 		num = Input.GetAxis("Horizontal");
 	}
 	float num2 = (joy != null) ? joy.AxisY : 0f;
 	if (Input.GetAxis("Vertical") != 0f)
 	{
 		num2 = Input.GetAxis("Vertical");
 	}
 	float num3 = ((num != 0f && num2 != 0f && limitDiagonalSpeed) ? 1.5f : 1f);
 	if (grounded)
 	{
 		if (state == 0 && Physics.Raycast(myTransform.position, -Vector3.up, out hit, rayDistance))
 		{
 			if (!(Vector3.Angle(hit.normal, Vector3.up) <= 30f))
 			{
 				sliding = true;
 				GetComponent<Rigidbody>().AddRelativeForce(-Vector3.up * 500f);
 			}
 			else
 			{
 				sliding = false;
 			}
 		}
 		targetVelocity = new Vector3(num * num3, 0f, num2 * num3);
 		targetVelocity = myTransform.TransformDirection(targetVelocity);
 		targetVelocity *= speed;
 		Vector3 velocity = GetComponent<Rigidbody>().velocity;
 		Vector3 force = targetVelocity - velocity;
 		force.x = Mathf.Clamp(force.x, 0f - maxVelocityChange, maxVelocityChange);
 		force.z = Mathf.Clamp(force.z, 0f - maxVelocityChange, maxVelocityChange);
 		force.y = 0f;
 		GetComponent<Rigidbody>().AddForce(force, ForceMode.VelocityChange);
 		if ((canJump && ttp != null && ttp.btpress6) || (canJump && Input.GetButton("Jump") && state == 0))
 		{
 			GetComponent<Rigidbody>().velocity = new Vector3(velocity.x, CalculateJumpVerticalSpeed(), velocity.z);
 		}
 		if (Input.GetButton("Use") && onLadder)
 		{
 			canClimb = true;
 			GetComponent<Rigidbody>().velocity = new Vector3(velocity.x, CalculateJumpVerticalSpeed(), velocity.z);
 		}
 		if (state == 0)
 		{
 			if (grounded && ttp != null && ttp.btactiveR)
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
 		targetVelocity = new Vector3(0f, Input.GetAxis("Vertical") * num3, 0f);
 		targetVelocity *= climbSpeed;
 		targetVelocity = myTransform.TransformDirection(targetVelocity);
 		Vector3 force2 = targetVelocity - GetComponent<Rigidbody>().velocity;
 		force2.x = Mathf.Clamp(force2.x, 0f - maxVelocityChange, maxVelocityChange);
 		force2.y = Mathf.Clamp(force2.y, 0f - maxVelocityChange, maxVelocityChange);
 		force2.z = 0f;
 		GetComponent<Rigidbody>().AddForce(force2, ForceMode.VelocityChange);
 	}
 	else
 	{
 		targetVelocity = new Vector3(Input.GetAxis("Horizontal"), 0f, Input.GetAxis("Vertical"));
 		targetVelocity = base.transform.TransformDirection(targetVelocity) * inAirControl;
 		GetComponent<Rigidbody>().AddForce(targetVelocity, ForceMode.VelocityChange);
 	}
 	if (!onLadder)
 	{
 		canClimb = false;
 	}
 	if (!canClimb)
 	{
 		GetComponent<Rigidbody>().AddForce(new Vector3(0f, (0f - gravity + gravitySkillLevel) * GetComponent<Rigidbody>().mass, 0f));
 	}

	if (grounded)
	{
		airStartY = myTransform.position.y;
	}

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
 	float z = GetComponent<Rigidbody>().velocity.z + velocity;
 	Vector3 velocity2 = GetComponent<Rigidbody>().velocity;
 	float num = (velocity2.z = z);
 	Vector3 vector = velocity2;
 	GetComponent<Rigidbody>().velocity = vector;
 	Vector3 vector2 = vector;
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
 		if (isLanding && fallDistance > 5.5f && fallSpeed > 14f && runSpeed != 50f)
 		{
 			float dmg = (fallDistance - 4.5f) * 14f * Mathf.Max(1, fallDamageMultiplier);
 			SendMessage("PlayerDamage", dmg, SendMessageOptions.DontRequireReceiver);
 		}
 		airStartY = myTransform.position.y;
 	}
 }

 public virtual float CalculateJumpVerticalSpeed()
 {
 	return Mathf.Sqrt(2f * jumpHeight * gravity);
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
 			pDamage.PlayerDamage(50000);
 		}
 	}
 	CapsuleCollider capsuleCollider = (CapsuleCollider)base.gameObject.GetComponent(typeof(CapsuleCollider));
 	// Реальная горизонтальная скорость (без вертикали). Используется для выбора анимации и звуков шагов.
 	Vector3 rigidVelocity = GetComponent<Rigidbody>().velocity;
 	float horizontalSpeed = new Vector3(rigidVelocity.x, 0f, rigidVelocity.z).magnitude;
 	// Учитываем ввод, чтобы не залипала анимация шагов при скольжении/нулевом вводе.
 	float inputMag = new Vector2(Input.GetAxis("Horizontal"), Input.GetAxis("Vertical")).magnitude;
 	bool isReallyMoving = grounded && horizontalSpeed > 0.5f && (inputMag > 0.05f || horizontalSpeed > walkSpeed);
 	if (grounded)
 	{
 		if (!isReallyMoving)
 		{
 			// Игрок стоит — IdleAnim, независимо от того, что было в velocity.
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
 		PlayAnimSafe(playerWeapons, "IdleAnim", QueueMode.PlayNow, 0.3f);
 	}
 	if (mainCameraGO != null)
 	{
 		if (!(mainCameraGO.transform.localPosition.y <= normalHeight))
 		{
 			float y = normalHeight;
 			Vector3 localPosition = mainCameraGO.transform.localPosition;
 			float num = (localPosition.y = y);
 			Vector3 vector = localPosition;
 			mainCameraGO.transform.localPosition = vector;
 			Vector3 vector2 = vector;
 		}
 		else if (!(mainCameraGO.transform.localPosition.y >= proneHeight))
 		{
 			float y2 = proneHeight;
 			Vector3 localPosition2 = mainCameraGO.transform.localPosition;
 			float num2 = (localPosition2.y = y2);
 			Vector3 vector3 = localPosition2;
 			mainCameraGO.transform.localPosition = vector3;
 			Vector3 vector4 = vector3;
 		}
 	}
 	if (mainCameraGO != null && weaponCameraGO != null)
 	{
 		float y3 = mainCameraGO.transform.localPosition.y;
 		Vector3 localPosition3 = weaponCameraGO.transform.localPosition;
 		float num3 = (localPosition3.y = y3);
 		Vector3 vector5 = localPosition3;
 		weaponCameraGO.transform.localPosition = vector5;
 		Vector3 vector6 = vector5;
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
 		capsuleCollider.direction = 1;
 		capsuleCollider.height = 2f;
 		capsuleCollider.center = new Vector3(0f, 0f, 0f);
 		if (mainCameraGO != null && !(mainCameraGO.transform.localPosition.y >= normalHeight))
 		{
 			float y4 = mainCameraGO.transform.localPosition.y + Time.deltaTime * moveSpeed;
 			Vector3 localPosition4 = mainCameraGO.transform.localPosition;
 			float num4 = (localPosition4.y = y4);
 			Vector3 vector7 = localPosition4;
 			mainCameraGO.transform.localPosition = vector7;
 			Vector3 vector8 = vector7;
 		}
 	}
 	else if (state == 1)
 	{
 		capsuleCollider.direction = 1;
 		capsuleCollider.height = 1.5f;
 		capsuleCollider.center = new Vector3(0f, -0.25f, 0f);
 		if (mainCameraGO != null && !(mainCameraGO.transform.localPosition.y <= crouchHeight))
 		{
 			if (!(mainCameraGO.transform.localPosition.y - crouchingHeight * Time.deltaTime / 0.1f >= crouchHeight))
 			{
 				float y5 = crouchHeight;
 				Vector3 localPosition5 = mainCameraGO.transform.localPosition;
 				float num5 = (localPosition5.y = y5);
 				Vector3 vector9 = localPosition5;
 				mainCameraGO.transform.localPosition = vector9;
 				Vector3 vector10 = vector9;
 			}
 			else
 			{
 				float y6 = mainCameraGO.transform.localPosition.y - crouchingHeight * Time.deltaTime / 0.1f;
 				Vector3 localPosition6 = mainCameraGO.transform.localPosition;
 				float num6 = (localPosition6.y = y6);
 				Vector3 vector11 = localPosition6;
 				mainCameraGO.transform.localPosition = vector11;
 				Vector3 vector12 = vector11;
 			}
 		}
 		if (mainCameraGO != null && !(mainCameraGO.transform.localPosition.y >= crouchHeight))
 		{
 			if (!(mainCameraGO.transform.localPosition.y - crouchingHeight * Time.deltaTime / 0.1f <= crouchHeight))
 			{
 				float y7 = crouchHeight;
 				Vector3 localPosition7 = mainCameraGO.transform.localPosition;
 				float num7 = (localPosition7.y = y7);
 				Vector3 vector13 = localPosition7;
 				mainCameraGO.transform.localPosition = vector13;
 				Vector3 vector14 = vector13;
 			}
 			else
 			{
 				float y8 = mainCameraGO.transform.localPosition.y + crouchingHeight * Time.deltaTime / 0.1f;
 				Vector3 localPosition8 = mainCameraGO.transform.localPosition;
 				float num8 = (localPosition8.y = y8);
 				Vector3 vector15 = localPosition8;
 				mainCameraGO.transform.localPosition = vector15;
 				Vector3 vector16 = vector15;
 			}
 		}
 		if (Input.GetButtonDown("Jump") && !crouchHeld)
 		{
 			state = 0;
 		}
 	}
 	else if (state == 2)
 	{
 		capsuleCollider.direction = 2;
 		capsuleCollider.height = 0.5f;
 		capsuleCollider.center = new Vector3(0f, -0.5f, 0f);
 		if (mainCameraGO != null && !(mainCameraGO.transform.localPosition.y <= proneHeight))
 		{
 			float y9 = mainCameraGO.transform.localPosition.y + proneHeight * Time.deltaTime * (moveSpeed + GetComponent<Rigidbody>().velocity.magnitude);
 			Vector3 localPosition9 = mainCameraGO.transform.localPosition;
 			float num9 = (localPosition9.y = y9);
 			Vector3 vector17 = localPosition9;
 			mainCameraGO.transform.localPosition = vector17;
 			Vector3 vector18 = vector17;
 		}
 		if (Input.GetButtonDown("Jump"))
 		{
 			state = 1;
 		}
 	}
 	if (Input.GetButtonDown("GoProne"))
 	{
 		if (state == 0 || state == 1)
 		{
 			state = 2;
 		}
 		else if (state == 2)
 		{
 			state = 0;
 		}
 	}
 }
 public virtual void Accelerate(float accelerateY, float accelerateZ)
 {
 	grounded = false;
 	GetComponent<Rigidbody>().AddRelativeForce(0f, accelerateY, accelerateZ);
 }
 public virtual IEnumerator MaxPower()
 {
 	return new _0024MaxPower_0024438(this).GetEnumerator();
 }
 public virtual void Main()
 {
 }
 private Animation GetAnimComponent(GameObject go)
 {
 	if (go == null)
 	{
 		return null;
 	}
 	Animation a = go.GetComponent<Animation>();
 	if (a != null)
 	{
 		return a;
 	}
 	return go.GetComponentInChildren<Animation>();
 }
 private AnimationState FindAnimationState(Animation animComp, string clipName)
 {
 	if (animComp == null || string.IsNullOrEmpty(clipName))
 	{
 		return null;
 	}
 	AnimationState exact = animComp[clipName];
 	if (exact != null)
 	{
 		return exact;
 	}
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
 	if (animComp == null)
 	{
 		return;
 	}
 	AnimationState state = FindAnimationState(animComp, clipName);
 	if (state == null)
 	{
 		return;
 	}
 	// Не перезапускаем ту же анимацию каждый кадр — это и есть причина "залипания" шагов.
 	if (lastPlayedClip == state.name && animComp.IsPlaying(state.name))
 	{
 		return;
 	}
 	lastPlayedClip = state.name;
 	animComp.CrossFadeQueued(state.name, fadeLength, queueMode);
 }
}