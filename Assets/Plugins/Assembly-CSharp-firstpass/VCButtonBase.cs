using System.Collections.Generic;
using UnityEngine;

public abstract class VCButtonBase : VCCollideableObject
{
	public delegate void VCButtonDelegate(VCButtonBase button);

	public string vcName;

	protected static Dictionary<string, VCButtonBase> _instancesByVcName;

	public bool touchMustBeginOnCollider = true;

	public bool releaseOnMoveOut = true;

	public bool anyTouchActivatesControl;

	public bool toggle;

	public bool skipCollisionDetection;

	public bool debugKeyEnabled;

	public KeyCode debugTouchKey = KeyCode.A;

	public bool debugTouchKeyTogglesPress;

	protected bool _visible;

	protected bool _pressed;

	protected bool _forcePressed;

	protected bool _lastPressedState;

	protected VCTouchWrapper _touch;

	public VCButtonDelegate OnHold;

	public VCButtonDelegate OnPress;

	public VCButtonDelegate OnRelease;

	public bool Pressed
	{
		get
		{
			return _pressed;
		}
		private set
		{
			if (_pressed == value)
			{
				return;
			}
			_pressed = value;
			if (_pressed)
			{
				if (OnPress != null)
				{
					OnPress(this);
				}
				PressBeganThisFrame = true;
				return;
			}
			if (OnRelease != null)
			{
				OnRelease(this);
			}
			PressEndedThisFrame = true;
			HoldTime = 0f;
			_touch = null;
		}
	}

	public bool ForcePressed
	{
		get
		{
			return _forcePressed;
		}
		set
		{
			_forcePressed = value;
			if (_forcePressed)
			{
				Pressed = true;
			}
			else
			{
				Pressed = !PressEnded;
			}
		}
	}

	public float HoldTime { get; private set; }

	public VCTouchWrapper TouchWrapper
	{
		get
		{
			return _touch;
		}
	}

	public bool PressBeganThisFrame { get; private set; }

	public bool PressEndedThisFrame { get; private set; }

	protected bool PressEnded
	{
		get
		{
			if (ForcePressed)
			{
				return false;
			}
			if (_touch == null || !_touch.Active)
			{
				return true;
			}
			if (!anyTouchActivatesControl && releaseOnMoveOut && !Colliding(_touch))
			{
				return true;
			}
			return false;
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
			_instancesByVcName = new Dictionary<string, VCButtonBase>();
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

	public static VCButtonBase GetInstance(string vcName)
	{
		if (_instancesByVcName == null || !_instancesByVcName.ContainsKey(vcName))
		{
			return null;
		}
		return _instancesByVcName[vcName];
	}

	protected abstract void ShowPressedState(bool pressed);

	protected abstract bool Colliding(VCTouchWrapper tw);

	public void ForceRelease()
	{
		Pressed = false;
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
		_lastPressedState = true;
		Pressed = false;
		HoldTime = 0f;
		AddInstance();
		return true;
	}

	protected void Update()
	{
		PressBeganThisFrame = false;
		PressEndedThisFrame = false;
		if (!skipCollisionDetection)
		{
			if (Pressed && PressEnded && !toggle)
			{
				Pressed = false;
			}
			if (!Pressed || toggle)
			{
				for (int i = 0; i < VCTouchController.Instance.touches.Count; i++)
				{
					VCTouchWrapper vCTouchWrapper = VCTouchController.Instance.touches[i];
					if (vCTouchWrapper.Active && (!touchMustBeginOnCollider || vCTouchWrapper.phase == TouchPhase.Began) && (anyTouchActivatesControl || Colliding(vCTouchWrapper)))
					{
						_touch = vCTouchWrapper;
						if (toggle)
						{
							Pressed = !Pressed;
						}
						else
						{
							Pressed = true;
						}
					}
				}
			}
		}
		if (Pressed && !PressBeganThisFrame)
		{
			HoldTime += Time.deltaTime;
			if (OnHold != null)
			{
				OnHold(this);
			}
		}
		UpdateVisibility();
	}

	protected virtual void UpdateVisibility()
	{
		if (Pressed != _lastPressedState)
		{
			_lastPressedState = Pressed;
			if (Pressed)
			{
				ShowPressedState(true);
			}
			else
			{
				ShowPressedState(false);
			}
		}
	}
}
