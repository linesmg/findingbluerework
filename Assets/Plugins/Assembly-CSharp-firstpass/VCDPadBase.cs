using System.Collections.Generic;
using UnityEngine;

public abstract class VCDPadBase : MonoBehaviour
{
	public enum EDirection
	{
		None = 0,
		Up = 1,
		Down = 2,
		Left = 4,
		Right = 8
	}

	public string vcName;

	private static Dictionary<string, VCDPadBase> _instancesByVcName;

	public VCAnalogJoystickBase joystick;

	public bool XAxisEnabled = true;

	public bool YAxisEnabled = true;

	public bool debugKeysEnabled;

	public bool debugTouchKeysTogglesPress;

	public KeyCode debugLeftKey = KeyCode.Keypad4;

	public KeyCode debugRightKey = KeyCode.Keypad6;

	public KeyCode debugUpKey = KeyCode.Keypad8;

	public KeyCode debugDownKey = KeyCode.Keypad5;

	protected int _pressedField;

	public bool Up
	{
		get
		{
			return Pressed(EDirection.Up);
		}
	}

	public bool Down
	{
		get
		{
			return Pressed(EDirection.Down);
		}
	}

	public bool Left
	{
		get
		{
			return Pressed(EDirection.Left);
		}
	}

	public bool Right
	{
		get
		{
			return Pressed(EDirection.Right);
		}
	}

	protected bool JoystickMode
	{
		get
		{
			return joystick != null;
		}
	}

	protected void AddInstance()
	{
		if (string.IsNullOrEmpty(vcName))
		{
			return;
		}
		if (_instancesByVcName == null)
		{
			_instancesByVcName = new Dictionary<string, VCDPadBase>();
		}
		while (_instancesByVcName.ContainsKey(vcName))
		{
			if (_instancesByVcName[vcName] == null)
			{
				_instancesByVcName.Remove(vcName);
				continue;
			}
			vcName += "_copy";
			Debug.LogWarning("Attempting to add instance with duplicate VCName!\nVCNames must be unique -- renaming this instance to " + vcName);
		}
		_instancesByVcName.Add(vcName, this);
	}

	public static VCDPadBase GetInstance(string vcName)
	{
		if (_instancesByVcName == null || !_instancesByVcName.ContainsKey(vcName))
		{
			return null;
		}
		return _instancesByVcName[vcName];
	}

	protected abstract void SetPressedGraphics(EDirection dir, bool pressed);

	public bool Pressed(EDirection dir)
	{
		if (dir == EDirection.None)
		{
			return _pressedField == 0;
		}
		return ((uint)_pressedField & (uint)dir) != 0;
	}

	protected void Start()
	{
		Init();
	}

	protected virtual bool Init()
	{
		base.useGUILayout = false;
		if (VCTouchController.Instance == null)
		{
			Debug.LogWarning("Cannot find VCTouchController!\nVirtualControls requires a gameObject which has VCTouchController component attached in scene. Adding one for you...");
			base.gameObject.AddComponent<VCTouchController>();
		}
		if (JoystickMode && !joystick.measureDeltaRelativeToCenter)
		{
			Debug.LogWarning("DPad in joystickMode may not function correctly when joystick's measureDeltaRelativeToCenter is not true.");
		}
		AddInstance();
		return true;
	}

	protected virtual void Update()
	{
		if (JoystickMode)
		{
			UpdateStateJoystickMode();
		}
		else
		{
			UpdateStateNonJoystickMode();
		}
	}

	protected virtual void UpdateStateJoystickMode()
	{
		SetPressed(EDirection.Right, joystick.AxisX > 0f && XAxisEnabled);
		SetPressed(EDirection.Left, joystick.AxisX < 0f && XAxisEnabled);
		SetPressed(EDirection.Up, joystick.AxisY > 0f && YAxisEnabled);
		SetPressed(EDirection.Down, joystick.AxisY < 0f && YAxisEnabled);
	}

	protected virtual void UpdateStateNonJoystickMode()
	{
	}

	protected virtual void SetPressed(EDirection dir, bool pressed)
	{
		if (Pressed(dir) != pressed)
		{
			SetBitfield(dir, pressed);
			SetPressedGraphics(dir, pressed);
		}
	}

	protected void SetBitfield(EDirection dir, bool pressed)
	{
		_pressedField &= (int)(~dir);
		if (pressed)
		{
			_pressedField |= (int)dir;
		}
	}

	protected EDirection GetOpposite(EDirection dir)
	{
		switch (dir)
		{
		case EDirection.Up:
			return EDirection.Down;
		case EDirection.Down:
			return EDirection.Up;
		case EDirection.Left:
			return EDirection.Right;
		case EDirection.Right:
			return EDirection.Left;
		default:
			return EDirection.None;
		}
	}
}
