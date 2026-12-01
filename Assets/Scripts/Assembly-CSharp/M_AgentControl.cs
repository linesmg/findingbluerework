using UnityEngine;

[RequireComponent(typeof(M_CharacterMotor))]
[RequireComponent(typeof(CharacterController))]
public class M_AgentControl : MonoBehaviour
{
	public enum StateOfAgent
	{
		Playable = 0,
		Disabled = 1,
		Dead = 2
	}

	public enum ControlType
	{
		Computer = 0,
		Mobile = 1
	}

	public Collider fireBtn;

	public Collider dPad;

	public Transform joystickGraphic;

	public Collider switchWeaponsBtn;

	public Collider jumpBtn;

	public Collider sprintBtn;

	public Collider crouchBtn;

	public Camera guiCam;

	public Transform camObj;

	public Transform mainObj;

	public float radiusForDPad = 100f;

	public float rotatePlayerDivider = 3f;

	public float sensitivityX = 15f;

	public float sensitivityY = 15f;

	public float minimumX = -360f;

	public float maximumX = 360f;

	public float minimumY = -60f;

	public float maximumY = 60f;

	private float rotationY;

	private int finger_dPad = 1111;

	private int finger_fireBtn = 1111;

	private int finger_rotateControls = 1111;

	private int finger_jumpBtn = 1111;

	private CharacterController contr;

	private GameObject obj;

	private Transform trans;

	private M_CharacterMotor motor;

	private M_GenericGun[] gunsList;

	private M_GenericGun currentGun;

	private int currentGunNum;

	private M_GenericCamera camComp;

	public ControlType controls;

	private Vector2 dPadDown;

	private Vector2 firePadDown;

	private bool isCrouching;

	private M_CrouchControl crouchComp;

	private void Awake()
	{
		obj = base.gameObject;
		trans = base.transform;
		contr = obj.GetComponent<CharacterController>();
		gunsList = obj.GetComponentsInChildren<M_GenericGun>();
		motor = obj.GetComponent<M_CharacterMotor>();
		camComp = obj.GetComponentInChildren<M_GenericCamera>();
		crouchComp = obj.GetComponentInChildren<M_CrouchControl>();
	}

	private void Start()
	{
		EnableFPS();
	}

	private void Update()
	{
		if (controls == ControlType.Computer)
		{
			KeyboardInput();
		}
		else
		{
			FingerInput();
		}
		ControllerVelocityUpdate();
	}

	private void KeyboardInput()
	{
		Vector3 movement = new Vector3(Input.GetAxis("Horizontal"), 0f, Input.GetAxis("Vertical"));
		MoveCharacter(movement);
		motor.inputJump = Input.GetButton("Jump");
		float mouseSens = PortSettings.MouseSensitivity;
		float xRot = Input.GetAxis("Mouse X") * sensitivityX * mouseSens;
		float yRot = Input.GetAxis("Mouse Y") * sensitivityY * mouseSens;
		CameraControls(xRot, yRot);
		if (Input.GetMouseButtonDown(0))
		{
			FireWeapon();
		}
		if (Input.GetMouseButton(0))
		{
		}
		if (Input.GetMouseButtonUp(0))
		{
		}
		if (Input.GetKeyDown(KeyCode.C))
		{
			Crouch();
		}
	}

	private void FingerInput()
	{
		Touch[] touches = Input.touches;
		for (int i = 0; i < touches.Length; i++)
		{
			Touch touch = touches[i];
			if (touch.phase == TouchPhase.Began)
			{
				RaycastHit hitInfo;
				if (Physics.Raycast(guiCam.ScreenPointToRay(new Vector3(touch.position.x, touch.position.y, 0f)), out hitInfo, guiCam.farClipPlane))
				{
					if (hitInfo.collider == fireBtn && finger_fireBtn == 1111)
					{
						finger_fireBtn = touch.fingerId;
					}
					if (hitInfo.collider == dPad && finger_dPad == 1111)
					{
						finger_dPad = touch.fingerId;
						dPadDown = touch.position;
						joystickGraphic.position = guiCam.ScreenToWorldPoint(new Vector3(touch.position.x, touch.position.y, 50f));
						joystickGraphic.gameObject.SetActive(true);
					}
					if (hitInfo.collider == jumpBtn && finger_jumpBtn == 1111)
					{
						finger_jumpBtn = touch.fingerId;
						motor.inputJump = true;
					}
					if (hitInfo.collider == crouchBtn)
					{
						Crouch();
					}
				}
				else if (finger_rotateControls == 1111)
				{
					finger_rotateControls = touch.fingerId;
				}
			}
			if (touch.phase == TouchPhase.Moved || touch.phase == TouchPhase.Stationary)
			{
				if (touch.fingerId == finger_fireBtn)
				{
					FireWeapon();
				}
				if (touch.fingerId == finger_dPad)
				{
					MoveCharacter(new Vector3(Mathf.Clamp((touch.position.x - dPadDown.x) / radiusForDPad, -1f, 1f), 0f, Mathf.Clamp((touch.position.y - dPadDown.y) / radiusForDPad, -1f, 1f)));
					joystickGraphic.position = guiCam.ScreenToWorldPoint(new Vector3(touch.position.x, touch.position.y, 50f));
				}
				if (touch.fingerId == finger_rotateControls)
				{
					CameraControls(touch.deltaPosition.x / (rotatePlayerDivider * (float)(Screen.width / 960)), touch.deltaPosition.y / (rotatePlayerDivider * (float)(Screen.height / 640)));
				}
				if (touch.fingerId == finger_jumpBtn)
				{
					motor.inputJump = true;
				}
			}
			if (touch.phase == TouchPhase.Ended || touch.phase == TouchPhase.Canceled)
			{
				if (touch.fingerId == finger_fireBtn)
				{
					finger_fireBtn = 1111;
				}
				if (touch.fingerId == finger_dPad)
				{
					finger_dPad = 1111;
					MoveCharacter(Vector3.zero);
					dPadDown = Vector3.zero;
					joystickGraphic.gameObject.GetComponent<Renderer>().enabled = false;
				}
				if (touch.fingerId == finger_rotateControls)
				{
					finger_rotateControls = 1111;
					CameraControls(0f, 0f);
				}
				if (touch.fingerId == finger_jumpBtn)
				{
					finger_jumpBtn = 1111;
					motor.inputJump = false;
				}
			}
		}
	}

	public void FireWeapon()
	{
		currentGun.FireWeapon();
		camComp.FireWeapon();
	}

	public int SwitchWeapon()
	{
		currentGunNum++;
		if (currentGunNum >= gunsList.Length)
		{
			currentGunNum = 0;
		}
		currentGun = gunsList[currentGunNum];
		currentGun.EnableWeapon();
		return currentGunNum;
	}

	public int SwitchWeapon(int weaponNum)
	{
		if (weaponNum < gunsList.Length && weaponNum >= 0)
		{
			currentGunNum = weaponNum;
		}
		currentGun = gunsList[currentGunNum];
		currentGun.EnableWeapon();
		return currentGunNum;
	}

	public void MoveCharacter(Vector3 movement)
	{
		Vector3 vector = movement;
		float num = 0f;
		if (vector != Vector3.zero)
		{
			num = vector.magnitude;
			vector /= num;
			num = Mathf.Min(1f, num);
			num *= num;
			vector *= num;
		}
		motor.inputMoveDirection = trans.rotation * vector;
		if (currentGun != null)
		{
			currentGun.InputVectorMove(vector);
			currentGun.MovementSpeed(num);
		}
		if (camComp != null)
		{
			camComp.InputVectorMove(vector);
			camComp.MovementSpeed(num);
		}
	}

	public void CameraControls(float xRot, float yRot)
	{
		trans.Rotate(0f, xRot, 0f);
		rotationY += yRot;
		rotationY = Mathf.Clamp(rotationY, minimumY, maximumY);
		Vector3 inputVector = new Vector3(yRot, xRot, 0f);
		camObj.localEulerAngles = new Vector3(0f - rotationY, 0f, 0f);
		if (currentGun != null)
		{
			currentGun.InputVectorRot(inputVector);
		}
		if (camComp != null)
		{
			camComp.InputVectorRot(inputVector);
		}
		motor.ladder.CamRot = 0f - rotationY;
	}

	public void DisableFPS()
	{
		if (currentGun != null)
		{
			currentGun.DisableWeapon();
		}
		if (camComp != null)
		{
			camComp.DisableCamera();
		}
	}

	public void EnableFPS()
	{
		SwitchWeapon(currentGunNum);
		if (currentGun != null)
		{
			currentGun.EnableWeapon();
		}
		if (camComp != null)
		{
			camComp.EnableCamera(null);
		}
		if (Application.platform == RuntimePlatform.IPhonePlayer || Application.platform == RuntimePlatform.Android)
		{
			controls = ControlType.Mobile;
		}
		if (controls == ControlType.Computer)
		{
			controls = ControlType.Computer;
			fireBtn.gameObject.SetActive(false);
			dPad.gameObject.SetActive(false);
			joystickGraphic.gameObject.SetActive(false);
			switchWeaponsBtn.gameObject.SetActive(false);
			jumpBtn.gameObject.SetActive(false);
			sprintBtn.gameObject.SetActive(false);
			crouchBtn.gameObject.SetActive(false);
		}
		else
		{
			controls = ControlType.Mobile;
			fireBtn.gameObject.SetActive(true);
			dPad.gameObject.SetActive(true);
			joystickGraphic.gameObject.GetComponent<Renderer>().enabled = false;
			switchWeaponsBtn.gameObject.SetActive(true);
			jumpBtn.gameObject.SetActive(true);
			sprintBtn.gameObject.SetActive(true);
			crouchBtn.gameObject.SetActive(true);
		}
	}

	private void OnControllerColliderHit(ControllerColliderHit hit)
	{
		if (currentGun != null)
		{
			currentGun.Impact(hit.moveDirection);
		}
		if (camComp != null)
		{
			camComp.Impact(hit.moveDirection);
		}
		if (hit.collider.name == "Ladder")
		{
			motor.ladder.GetOnLadder();
		}
		Rigidbody attachedRigidbody = hit.collider.attachedRigidbody;
		if (!(attachedRigidbody == null) && !attachedRigidbody.isKinematic && !(hit.moveDirection.y < -0.3f))
		{
			float num = 2f;
			Vector3 vector = new Vector3(hit.moveDirection.x, 0f, hit.moveDirection.z);
			attachedRigidbody.velocity = vector * num;
		}
	}

	private void ControllerVelocityUpdate()
	{
		if (currentGun != null)
		{
			currentGun.MovementVector(contr.velocity);
		}
		if (camComp != null)
		{
			camComp.MovementVector(contr.velocity);
		}
	}

	public void Interact(string interact)
	{
		if (currentGun != null)
		{
			currentGun.StringEvent(interact);
		}
		if (camComp != null)
		{
			camComp.StringEvent(interact);
		}
	}

	private void Crouch()
	{
		if (isCrouching)
		{
			if (!Physics.SphereCast(new Ray(trans.position, Vector3.up), contr.radius, contr.height))
			{
				crouchComp.ChangeVariables(0.5f, 2f);
				isCrouching = false;
			}
		}
		else
		{
			crouchComp.ChangeVariables(0f, 1f);
			isCrouching = true;
		}
	}
}
