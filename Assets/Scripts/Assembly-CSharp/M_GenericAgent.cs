using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Threading;
using UnityEngine;

public class M_GenericAgent : MonoBehaviour
{
	[Serializable]
	public class SetupInfo
	{
		public List<M_GenericButton> btnList = new List<M_GenericButton>();

		public Camera guiCam;
	}

	public SetupInfo btnSetup = new SetupInfo();

	public O_CharacterMotor agentMovement = new O_CharacterMotor();

	[HideInInspector]
	public O_GeneralInfo info;

	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	private Action OnAgentUpdate__BackingField;

	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	private Action OnAgentFixedUpdate__BackingField;

	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	private Action<Vector3> OnInputMovementVector__BackingField;

	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	private Action<Vector3> OnInputRotationVector__BackingField;

	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	private Action<bool> OnInputJump__BackingField;

	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	private Action<bool> OnInputCrouch__BackingField;

	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	private Action OnInputFire__BackingField;

	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	private Action<string> OnInputString__BackingField;

	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	private Action<int> OnSwitchWeapon__BackingField;

	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	private Action OnEventDeath__BackingField;

	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	private Action OnEnableAgent__BackingField;

	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	private Action OnDisableAgent__BackingField;

	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	private Action<Touch, RaycastHit> OnTouchDown__BackingField;

	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	private Action<Touch, RaycastHit> OnTouchHold__BackingField;

	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	private Action<Touch, RaycastHit> OnTouchUp__BackingField;

	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	private Action<int> OnTakeDamage__BackingField;

	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	private Action<O_DamageObj> OnTakeDamageObj__BackingField;

	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	private Action<O_Modifier> OnModify__BackingField;

	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	private Action<ControllerColliderHit> OnEventControllerColliderHit__BackingField;

	public event Action OnAgentUpdate
	{
		add
		{
			Action action = OnAgentUpdate__BackingField;
			Action action2;
			do
			{
				action2 = action;
				action = Interlocked.CompareExchange(ref OnAgentUpdate__BackingField, (Action)Delegate.Combine(action2, value), action);
			}
			while ((object)action != action2);
		}
		remove
		{
			Action action = OnAgentUpdate__BackingField;
			Action action2;
			do
			{
				action2 = action;
				action = Interlocked.CompareExchange(ref OnAgentUpdate__BackingField, (Action)Delegate.Remove(action2, value), action);
			}
			while ((object)action != action2);
		}
	}

	public event Action OnAgentFixedUpdate
	{
		add
		{
			Action action = OnAgentFixedUpdate__BackingField;
			Action action2;
			do
			{
				action2 = action;
				action = Interlocked.CompareExchange(ref OnAgentFixedUpdate__BackingField, (Action)Delegate.Combine(action2, value), action);
			}
			while ((object)action != action2);
		}
		remove
		{
			Action action = OnAgentFixedUpdate__BackingField;
			Action action2;
			do
			{
				action2 = action;
				action = Interlocked.CompareExchange(ref OnAgentFixedUpdate__BackingField, (Action)Delegate.Remove(action2, value), action);
			}
			while ((object)action != action2);
		}
	}

	public event Action<Vector3> OnInputMovementVector
	{
		add
		{
			Action<Vector3> action = OnInputMovementVector__BackingField;
			Action<Vector3> action2;
			do
			{
				action2 = action;
				action = Interlocked.CompareExchange(ref OnInputMovementVector__BackingField, (Action<Vector3>)Delegate.Combine(action2, value), action);
			}
			while ((object)action != action2);
		}
		remove
		{
			Action<Vector3> action = OnInputMovementVector__BackingField;
			Action<Vector3> action2;
			do
			{
				action2 = action;
				action = Interlocked.CompareExchange(ref OnInputMovementVector__BackingField, (Action<Vector3>)Delegate.Remove(action2, value), action);
			}
			while ((object)action != action2);
		}
	}

	public event Action<Vector3> OnInputRotationVector
	{
		add
		{
			Action<Vector3> action = OnInputRotationVector__BackingField;
			Action<Vector3> action2;
			do
			{
				action2 = action;
				action = Interlocked.CompareExchange(ref OnInputRotationVector__BackingField, (Action<Vector3>)Delegate.Combine(action2, value), action);
			}
			while ((object)action != action2);
		}
		remove
		{
			Action<Vector3> action = OnInputRotationVector__BackingField;
			Action<Vector3> action2;
			do
			{
				action2 = action;
				action = Interlocked.CompareExchange(ref OnInputRotationVector__BackingField, (Action<Vector3>)Delegate.Remove(action2, value), action);
			}
			while ((object)action != action2);
		}
	}

	public event Action<bool> OnInputJump
	{
		add
		{
			Action<bool> action = OnInputJump__BackingField;
			Action<bool> action2;
			do
			{
				action2 = action;
				action = Interlocked.CompareExchange(ref OnInputJump__BackingField, (Action<bool>)Delegate.Combine(action2, value), action);
			}
			while ((object)action != action2);
		}
		remove
		{
			Action<bool> action = OnInputJump__BackingField;
			Action<bool> action2;
			do
			{
				action2 = action;
				action = Interlocked.CompareExchange(ref OnInputJump__BackingField, (Action<bool>)Delegate.Remove(action2, value), action);
			}
			while ((object)action != action2);
		}
	}

	public event Action<bool> OnInputCrouch
	{
		add
		{
			Action<bool> action = OnInputCrouch__BackingField;
			Action<bool> action2;
			do
			{
				action2 = action;
				action = Interlocked.CompareExchange(ref OnInputCrouch__BackingField, (Action<bool>)Delegate.Combine(action2, value), action);
			}
			while ((object)action != action2);
		}
		remove
		{
			Action<bool> action = OnInputCrouch__BackingField;
			Action<bool> action2;
			do
			{
				action2 = action;
				action = Interlocked.CompareExchange(ref OnInputCrouch__BackingField, (Action<bool>)Delegate.Remove(action2, value), action);
			}
			while ((object)action != action2);
		}
	}

	public event Action OnInputFire
	{
		add
		{
			Action action = OnInputFire__BackingField;
			Action action2;
			do
			{
				action2 = action;
				action = Interlocked.CompareExchange(ref OnInputFire__BackingField, (Action)Delegate.Combine(action2, value), action);
			}
			while ((object)action != action2);
		}
		remove
		{
			Action action = OnInputFire__BackingField;
			Action action2;
			do
			{
				action2 = action;
				action = Interlocked.CompareExchange(ref OnInputFire__BackingField, (Action)Delegate.Remove(action2, value), action);
			}
			while ((object)action != action2);
		}
	}

	public event Action<string> OnInputString
	{
		add
		{
			Action<string> action = OnInputString__BackingField;
			Action<string> action2;
			do
			{
				action2 = action;
				action = Interlocked.CompareExchange(ref OnInputString__BackingField, (Action<string>)Delegate.Combine(action2, value), action);
			}
			while ((object)action != action2);
		}
		remove
		{
			Action<string> action = OnInputString__BackingField;
			Action<string> action2;
			do
			{
				action2 = action;
				action = Interlocked.CompareExchange(ref OnInputString__BackingField, (Action<string>)Delegate.Remove(action2, value), action);
			}
			while ((object)action != action2);
		}
	}

	public event Action<int> OnSwitchWeapon
	{
		add
		{
			Action<int> action = OnSwitchWeapon__BackingField;
			Action<int> action2;
			do
			{
				action2 = action;
				action = Interlocked.CompareExchange(ref OnSwitchWeapon__BackingField, (Action<int>)Delegate.Combine(action2, value), action);
			}
			while ((object)action != action2);
		}
		remove
		{
			Action<int> action = OnSwitchWeapon__BackingField;
			Action<int> action2;
			do
			{
				action2 = action;
				action = Interlocked.CompareExchange(ref OnSwitchWeapon__BackingField, (Action<int>)Delegate.Remove(action2, value), action);
			}
			while ((object)action != action2);
		}
	}

	public event Action OnEventDeath
	{
		add
		{
			Action action = OnEventDeath__BackingField;
			Action action2;
			do
			{
				action2 = action;
				action = Interlocked.CompareExchange(ref OnEventDeath__BackingField, (Action)Delegate.Combine(action2, value), action);
			}
			while ((object)action != action2);
		}
		remove
		{
			Action action = OnEventDeath__BackingField;
			Action action2;
			do
			{
				action2 = action;
				action = Interlocked.CompareExchange(ref OnEventDeath__BackingField, (Action)Delegate.Remove(action2, value), action);
			}
			while ((object)action != action2);
		}
	}

	public event Action OnEnableAgent
	{
		add
		{
			Action action = OnEnableAgent__BackingField;
			Action action2;
			do
			{
				action2 = action;
				action = Interlocked.CompareExchange(ref OnEnableAgent__BackingField, (Action)Delegate.Combine(action2, value), action);
			}
			while ((object)action != action2);
		}
		remove
		{
			Action action = OnEnableAgent__BackingField;
			Action action2;
			do
			{
				action2 = action;
				action = Interlocked.CompareExchange(ref OnEnableAgent__BackingField, (Action)Delegate.Remove(action2, value), action);
			}
			while ((object)action != action2);
		}
	}

	public event Action OnDisableAgent
	{
		add
		{
			Action action = OnDisableAgent__BackingField;
			Action action2;
			do
			{
				action2 = action;
				action = Interlocked.CompareExchange(ref OnDisableAgent__BackingField, (Action)Delegate.Combine(action2, value), action);
			}
			while ((object)action != action2);
		}
		remove
		{
			Action action = OnDisableAgent__BackingField;
			Action action2;
			do
			{
				action2 = action;
				action = Interlocked.CompareExchange(ref OnDisableAgent__BackingField, (Action)Delegate.Remove(action2, value), action);
			}
			while ((object)action != action2);
		}
	}

	public event Action<Touch, RaycastHit> OnTouchDown
	{
		add
		{
			Action<Touch, RaycastHit> action = OnTouchDown__BackingField;
			Action<Touch, RaycastHit> action2;
			do
			{
				action2 = action;
				action = Interlocked.CompareExchange(ref OnTouchDown__BackingField, (Action<Touch, RaycastHit>)Delegate.Combine(action2, value), action);
			}
			while ((object)action != action2);
		}
		remove
		{
			Action<Touch, RaycastHit> action = OnTouchDown__BackingField;
			Action<Touch, RaycastHit> action2;
			do
			{
				action2 = action;
				action = Interlocked.CompareExchange(ref OnTouchDown__BackingField, (Action<Touch, RaycastHit>)Delegate.Remove(action2, value), action);
			}
			while ((object)action != action2);
		}
	}

	public event Action<Touch, RaycastHit> OnTouchHold
	{
		add
		{
			Action<Touch, RaycastHit> action = OnTouchHold__BackingField;
			Action<Touch, RaycastHit> action2;
			do
			{
				action2 = action;
				action = Interlocked.CompareExchange(ref OnTouchHold__BackingField, (Action<Touch, RaycastHit>)Delegate.Combine(action2, value), action);
			}
			while ((object)action != action2);
		}
		remove
		{
			Action<Touch, RaycastHit> action = OnTouchHold__BackingField;
			Action<Touch, RaycastHit> action2;
			do
			{
				action2 = action;
				action = Interlocked.CompareExchange(ref OnTouchHold__BackingField, (Action<Touch, RaycastHit>)Delegate.Remove(action2, value), action);
			}
			while ((object)action != action2);
		}
	}

	public event Action<Touch, RaycastHit> OnTouchUp
	{
		add
		{
			Action<Touch, RaycastHit> action = OnTouchUp__BackingField;
			Action<Touch, RaycastHit> action2;
			do
			{
				action2 = action;
				action = Interlocked.CompareExchange(ref OnTouchUp__BackingField, (Action<Touch, RaycastHit>)Delegate.Combine(action2, value), action);
			}
			while ((object)action != action2);
		}
		remove
		{
			Action<Touch, RaycastHit> action = OnTouchUp__BackingField;
			Action<Touch, RaycastHit> action2;
			do
			{
				action2 = action;
				action = Interlocked.CompareExchange(ref OnTouchUp__BackingField, (Action<Touch, RaycastHit>)Delegate.Remove(action2, value), action);
			}
			while ((object)action != action2);
		}
	}

	public event Action<int> OnTakeDamage
	{
		add
		{
			Action<int> action = OnTakeDamage__BackingField;
			Action<int> action2;
			do
			{
				action2 = action;
				action = Interlocked.CompareExchange(ref OnTakeDamage__BackingField, (Action<int>)Delegate.Combine(action2, value), action);
			}
			while ((object)action != action2);
		}
		remove
		{
			Action<int> action = OnTakeDamage__BackingField;
			Action<int> action2;
			do
			{
				action2 = action;
				action = Interlocked.CompareExchange(ref OnTakeDamage__BackingField, (Action<int>)Delegate.Remove(action2, value), action);
			}
			while ((object)action != action2);
		}
	}

	public event Action<O_DamageObj> OnTakeDamageObj
	{
		add
		{
			Action<O_DamageObj> action = OnTakeDamageObj__BackingField;
			Action<O_DamageObj> action2;
			do
			{
				action2 = action;
				action = Interlocked.CompareExchange(ref OnTakeDamageObj__BackingField, (Action<O_DamageObj>)Delegate.Combine(action2, value), action);
			}
			while ((object)action != action2);
		}
		remove
		{
			Action<O_DamageObj> action = OnTakeDamageObj__BackingField;
			Action<O_DamageObj> action2;
			do
			{
				action2 = action;
				action = Interlocked.CompareExchange(ref OnTakeDamageObj__BackingField, (Action<O_DamageObj>)Delegate.Remove(action2, value), action);
			}
			while ((object)action != action2);
		}
	}

	public event Action<O_Modifier> OnModify
	{
		add
		{
			Action<O_Modifier> action = OnModify__BackingField;
			Action<O_Modifier> action2;
			do
			{
				action2 = action;
				action = Interlocked.CompareExchange(ref OnModify__BackingField, (Action<O_Modifier>)Delegate.Combine(action2, value), action);
			}
			while ((object)action != action2);
		}
		remove
		{
			Action<O_Modifier> action = OnModify__BackingField;
			Action<O_Modifier> action2;
			do
			{
				action2 = action;
				action = Interlocked.CompareExchange(ref OnModify__BackingField, (Action<O_Modifier>)Delegate.Remove(action2, value), action);
			}
			while ((object)action != action2);
		}
	}

	public event Action<ControllerColliderHit> OnEventControllerColliderHit
	{
		add
		{
			Action<ControllerColliderHit> action = OnEventControllerColliderHit__BackingField;
			Action<ControllerColliderHit> action2;
			do
			{
				action2 = action;
				action = Interlocked.CompareExchange(ref OnEventControllerColliderHit__BackingField, (Action<ControllerColliderHit>)Delegate.Combine(action2, value), action);
			}
			while ((object)action != action2);
		}
		remove
		{
			Action<ControllerColliderHit> action = OnEventControllerColliderHit__BackingField;
			Action<ControllerColliderHit> action2;
			do
			{
				action2 = action;
				action = Interlocked.CompareExchange(ref OnEventControllerColliderHit__BackingField, (Action<ControllerColliderHit>)Delegate.Remove(action2, value), action);
			}
			while ((object)action != action2);
		}
	}

	public virtual void Reset()
	{
		SetButtonSetupVariables();
	}

	public virtual void Awake()
	{
		info = new O_GeneralInfo(this);
	}

	public virtual void Start()
	{
	}

	public virtual void Update()
	{
		if (OnAgentUpdate__BackingField != null)
		{
			OnAgentUpdate__BackingField();
		}
	}

	public virtual void FixedUpdate()
	{
		if (OnAgentFixedUpdate__BackingField != null)
		{
			OnAgentFixedUpdate__BackingField();
		}
	}

	public virtual void KeyboardInput()
	{
		for (int i = 0; i < btnSetup.btnList.Count; i++)
		{
			if (btnSetup.btnList[i].btnInfo.buttonName != string.Empty)
			{
				try
				{
					if (Input.GetButtonDown(btnSetup.btnList[i].btnInfo.buttonName))
					{
						btnSetup.btnList[i].OnKeyboardDown();
						for (int j = 0; j < btnSetup.btnList.Count; j++)
						{
							btnSetup.btnList[j].KeyboardDownInfo(btnSetup.btnList[i].btnInfo.buttonName);
						}
					}
					if (Input.GetButton(btnSetup.btnList[i].btnInfo.buttonName))
					{
						btnSetup.btnList[i].OnKeyboardHold();
						for (int k = 0; k < btnSetup.btnList.Count; k++)
						{
							btnSetup.btnList[k].KeyboardHoldInfo(btnSetup.btnList[i].btnInfo.buttonName);
						}
					}
					if (Input.GetButtonUp(btnSetup.btnList[i].btnInfo.buttonName))
					{
						btnSetup.btnList[i].OnKeyboardUp();
						for (int l = 0; l < btnSetup.btnList.Count; l++)
						{
							btnSetup.btnList[l].KeyboardUpInfo(btnSetup.btnList[i].btnInfo.buttonName);
						}
					}
				}
				catch
				{
				}
			}
			for (int m = 0; m < 3; m++)
			{
				if (Input.GetMouseButtonDown(m))
				{
					btnSetup.btnList[i].MouseClickDown(m);
				}
				if (Input.GetMouseButton(m))
				{
					btnSetup.btnList[i].MouseClickHold(m);
				}
				if (Input.GetMouseButtonUp(m))
				{
					btnSetup.btnList[i].MouseClickUp(m);
				}
			}
			btnSetup.btnList[i].MouseMoveInfo(new Vector3(Input.GetAxis("Mouse X"), Input.GetAxis("Mouse Y"), 0f));
		}
	}

	public virtual void FingerInputEvents()
	{
		if (Input.touches.Length <= 0)
		{
			return;
		}
		for (int i = 0; i <= Input.touches.Length; i++)
		{
			if (Input.touches[i].phase == TouchPhase.Began)
			{
			}
		}
	}

	public virtual void FingerInput()
	{
		Touch[] touches = Input.touches;
		for (int i = 0; i < touches.Length; i++)
		{
			Touch touch = touches[i];
			if (touch.phase == TouchPhase.Began)
			{
				RaycastHit hitInfo;
				Physics.Raycast(btnSetup.guiCam.ScreenPointToRay(new Vector3(touch.position.x, touch.position.y, 0f)), out hitInfo, btnSetup.guiCam.farClipPlane);
				for (int j = 0; j < btnSetup.btnList.Count; j++)
				{
					if (btnSetup.btnList[j].btnInfo.colBtn == hitInfo.collider)
					{
						btnSetup.btnList[j].OnTouchDown(touch);
						btnSetup.btnList[j].btnInfo.fingerId = touch.fingerId;
					}
					btnSetup.btnList[j].DownInformation(touch);
				}
			}
			if (touch.phase == TouchPhase.Moved || touch.phase == TouchPhase.Stationary)
			{
				for (int k = 0; k < btnSetup.btnList.Count; k++)
				{
					if (touch.fingerId == btnSetup.btnList[k].btnInfo.fingerId)
					{
						btnSetup.btnList[k].OnTouchHold(touch);
					}
					btnSetup.btnList[k].HoldInformation(touch);
				}
			}
			if (touch.phase != TouchPhase.Ended && touch.phase != TouchPhase.Canceled)
			{
				continue;
			}
			for (int l = 0; l < btnSetup.btnList.Count; l++)
			{
				if (touch.fingerId == btnSetup.btnList[l].btnInfo.fingerId)
				{
					btnSetup.btnList[l].OnTouchUp(touch);
					btnSetup.btnList[l].btnInfo.fingerId = 1111;
				}
				btnSetup.btnList[l].UpInformation(touch);
			}
		}
	}

	public virtual void InputMovementVector(Vector3 movement)
	{
		if (OnInputMovementVector__BackingField != null)
		{
			OnInputMovementVector__BackingField(movement);
		}
	}

	public virtual void InputRotationVector(Vector3 rotation)
	{
		if (OnInputRotationVector__BackingField != null)
		{
			OnInputRotationVector__BackingField(rotation);
		}
	}

	public virtual void InputAcceleration(float accel)
	{
	}

	public virtual void InputBrake(float brake)
	{
	}

	public virtual void InputFire()
	{
		if (OnInputFire__BackingField != null)
		{
			OnInputFire__BackingField();
		}
	}

	public virtual void InputCrouch(bool isCrouching)
	{
		if (OnInputCrouch__BackingField != null)
		{
			OnInputCrouch__BackingField(isCrouching);
		}
	}

	public virtual void InputJump(bool isJumping)
	{
		if (OnInputJump__BackingField != null)
		{
			OnInputJump__BackingField(isJumping);
		}
	}

	public virtual void InputString(string command)
	{
	}

	public virtual void InputKeyboardDown(string buttonName)
	{
		for (int i = 0; i < btnSetup.btnList.Count; i++)
		{
			btnSetup.btnList[i].KeyboardDownInfo(buttonName);
		}
	}

	public virtual void InputKeyboardHold(string buttonName)
	{
		for (int i = 0; i < btnSetup.btnList.Count; i++)
		{
			btnSetup.btnList[i].KeyboardDownInfo(buttonName);
		}
	}

	public virtual void InputKeybaordUp(string buttonName)
	{
		for (int i = 0; i < btnSetup.btnList.Count; i++)
		{
			btnSetup.btnList[i].KeyboardDownInfo(buttonName);
		}
	}

	public virtual void SwitchWeapon(int num)
	{
		if (OnSwitchWeapon__BackingField != null)
		{
			OnSwitchWeapon__BackingField(num);
		}
	}

	public virtual void DisableAgent()
	{
		if (OnDisableAgent__BackingField != null)
		{
			OnDisableAgent__BackingField();
		}
	}

	public virtual void EnableAgent()
	{
		if (OnEnableAgent__BackingField != null)
		{
			OnEnableAgent__BackingField();
		}
	}

	public virtual void TakeDamage(int damage)
	{
		if (OnTakeDamage__BackingField != null)
		{
			OnTakeDamage__BackingField(damage);
		}
	}

	public virtual void TakeDamage(O_DamageObj damage)
	{
		if (OnTakeDamageObj__BackingField != null)
		{
			OnTakeDamageObj__BackingField(damage);
		}
	}

	public virtual void Death()
	{
		if (OnEventDeath__BackingField != null)
		{
			OnEventDeath__BackingField();
		}
	}

	public virtual void Modify(O_Modifier modifier)
	{
		if (OnModify__BackingField != null)
		{
			OnModify__BackingField(modifier);
		}
	}

	private void OnControllerColliderHit(ControllerColliderHit hit)
	{
		if (OnEventControllerColliderHit__BackingField != null)
		{
			OnEventControllerColliderHit__BackingField(hit);
		}
	}

	[ContextMenu("Set Button Setup Variables")]
	public void SetButtonSetupVariables()
	{
		btnSetup.btnList.Clear();
		btnSetup.btnList.AddRange(base.gameObject.GetComponentsInChildren<M_GenericButton>());
	}
}
