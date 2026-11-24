using System;
using System.Collections.Generic;
using UnityEngine;

public abstract class VCAnalogJoystickBase : VCCollideableObject
{
	public delegate void VCJoystickDelegate(VCAnalogJoystickBase joystick);

	public string vcName;

	protected static Dictionary<string, VCAnalogJoystickBase> _instancesByVcName;

	public static List<VCTouchWrapper> touchesInUse = new List<VCTouchWrapper>();

	public GameObject movingPart;

	public GameObject basePart;

	public GameObject colliderObject;

	public bool visibleWhenNotActive = true;

	public bool positionAtTouchLocation;

	public Vector2 positionAtTouchLocationAreaMin = new Vector2(0f, 0f);

	public Vector2 positionAtTouchLocationAreaMax = new Vector2(1f, 1f);

	public bool stopDraggingOnMoveOut;

	public bool anyTouchActivatesControl;

	public bool measureDeltaRelativeToCenter;

	public bool hideMovingPart;

	public bool useLateUpdate;

	public bool requireExclusiveTouch;

	public float dragDeltaMagnitudeMaxPixels = 50f;

	public float tapCountResetTime = 0.2f;

	public Vector2 dragScaleFactor = new Vector2(1f, 1f);

	public Vector2 rangeMin = new Vector2(0f, 0f);

	public Vector2 rangeMax = new Vector2(1f, 1f);

	public bool debugKeysEnabled;

	public float debugTouchMovementSpeedPixels = 100f;

	public KeyCode debugTouchKey = KeyCode.LeftControl;

	public bool debugTouchKeyTogglesTouch;

	public KeyCode debugLeftKey = KeyCode.LeftArrow;

	public KeyCode debugRightKey = KeyCode.RightArrow;

	public KeyCode debugUpKey = KeyCode.UpArrow;

	public KeyCode debugDownKey = KeyCode.DownArrow;

	protected float _dragDeltaMagnitudeMaxSq;

	protected Vector3 _movingPartOrigin;

	protected Vector3 _touchOrigin;

	protected Vector2 _touchOriginScreen;

	protected bool _wasDragging;

	protected Vector2 _deltaPixels;

	protected Vector2 _movingPartOffset;

	protected bool _visible = true;

	protected bool _movingPartVisible = true;

	protected List<Behaviour> _visibleBehaviourComponents;

	protected VCTouchWrapper _touch;

	public VCJoystickDelegate OnDoubleTap;

	private float _tapTime;

	public float AxisX
	{
		get
		{
			float axisRaw = Input.GetAxisRaw("Horizontal");
			if (axisRaw != 0f)
			{
				return axisRaw;
			}
			return RangeAdjust(_deltaPixels.x / dragDeltaMagnitudeMaxPixels, rangeMin.x, rangeMax.x);
		}
	}

	public float AxisY
	{
		get
		{
			float axisRaw = Input.GetAxisRaw("Vertical");
			if (axisRaw != 0f)
			{
				return axisRaw;
			}
			return RangeAdjust(_deltaPixels.y / dragDeltaMagnitudeMaxPixels, rangeMin.y, rangeMax.y);
		}
	}

	public float AxisXRaw
	{
		get
		{
			return _deltaPixels.x / dragDeltaMagnitudeMaxPixels;
		}
	}

	public float AxisYRaw
	{
		get
		{
			return _deltaPixels.y / dragDeltaMagnitudeMaxPixels;
		}
	}

	public float MagnitudeSqr
	{
		get
		{
			return AxisX * AxisX + AxisY * AxisY;
		}
	}

	public float AngleRadians
	{
		get
		{
			return Mathf.Atan2(AxisY, AxisX);
		}
	}

	public float AngleDegrees
	{
		get
		{
			return 180f / (float)Math.PI * Mathf.Atan2(AxisY, AxisX);
		}
	}

	public bool Dragging
	{
		get
		{
			return _touch != null && _touch.Active;
		}
	}

	public int TapCount { get; private set; }

	public VCTouchWrapper TouchWrapper
	{
		get
		{
			return _touch;
		}
	}

	protected float RangeX
	{
		get
		{
			return rangeMax.x - rangeMin.x;
		}
	}

	protected float RangeY
	{
		get
		{
			return rangeMax.y - rangeMin.y;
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
			_instancesByVcName = new Dictionary<string, VCAnalogJoystickBase>();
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

	public static VCAnalogJoystickBase GetInstance(string vcName)
	{
		if (_instancesByVcName == null || !_instancesByVcName.ContainsKey(vcName))
		{
			return null;
		}
		return _instancesByVcName[vcName];
	}

	protected abstract void InitOriginValues();

	protected abstract bool Colliding(VCTouchWrapper tw);

	protected abstract void ProcessTouch(VCTouchWrapper tw);

	protected abstract void SetVisible(bool visible, bool forceUpdate);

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
			VCUtils.AddTouchController(base.gameObject);
		}
		if (!movingPart)
		{
			VCUtils.DestroyWithError(base.gameObject, "movingPart is null, VCAnalogJoystick requires it to be assigned to a gameObject! Destroying this control.");
			return false;
		}
		if (RangeX <= 0f)
		{
			VCUtils.DestroyWithError(base.gameObject, "rangeMin must be less than rangeMax!  Destroying this control.");
			return false;
		}
		if (RangeY <= 0f)
		{
			VCUtils.DestroyWithError(base.gameObject, "rangeMin must be less than rangeMax!  Destroying this control.");
			return false;
		}
		if (basePart == null)
		{
			basePart = base.gameObject;
		}
		if (colliderObject == null)
		{
			colliderObject = movingPart;
		}
		_deltaPixels = default(Vector2);
		_dragDeltaMagnitudeMaxSq = dragDeltaMagnitudeMaxPixels * dragDeltaMagnitudeMaxPixels;
		InitCollider(colliderObject);
		InitOriginValues();
		TapCount = 0;
		AddInstance();
		return true;
	}

	protected virtual void SetPosition(GameObject go, Vector3 vec)
	{
		go.transform.position = vec;
	}

	protected virtual void LateUpdate()
	{
		if (useLateUpdate)
		{
			PerformUpdate();
		}
	}

	protected virtual void Update()
	{
		if (!useLateUpdate)
		{
			PerformUpdate();
		}
	}

	protected void PerformUpdate()
	{
		if (Time.time - _tapTime >= tapCountResetTime)
		{
			TapCount = 0;
		}
		if (Dragging)
		{
			UpdateDelta();
			SetPosition(vec: new Vector3(_movingPartOrigin.x + _movingPartOffset.x, _movingPartOrigin.y + _movingPartOffset.y, 0f), go: movingPart);
			if (stopDraggingOnMoveOut && !Colliding(_touch))
			{
				StopDragging();
				return;
			}
		}
		else
		{
			if (_wasDragging)
			{
				StopDragging();
			}
			for (int i = 0; i < VCTouchController.Instance.touches.Count; i++)
			{
				VCTouchWrapper vCTouchWrapper = VCTouchController.Instance.touches[i];
				if (vCTouchWrapper.phase != TouchPhase.Began)
				{
					continue;
				}
				if (anyTouchActivatesControl && SetTouch(vCTouchWrapper))
				{
					break;
				}
				if (positionAtTouchLocation)
				{
					Vector2 vector = new Vector2(vCTouchWrapper.position.x / (float)Screen.width, vCTouchWrapper.position.y / (float)Screen.height);
					if (vector.x < positionAtTouchLocationAreaMin.x || vector.x > positionAtTouchLocationAreaMax.x || vector.y < positionAtTouchLocationAreaMin.y || vector.y > positionAtTouchLocationAreaMax.y)
					{
						continue;
					}
					if (SetTouch(vCTouchWrapper))
					{
						break;
					}
				}
				if (!Colliding(vCTouchWrapper) || !SetTouch(vCTouchWrapper))
				{
					continue;
				}
				break;
			}
			if (_touch != null)
			{
				ProcessTouch(_touch);
			}
		}
		SetVisible(visibleWhenNotActive || Dragging, _movingPartVisible == hideMovingPart);
	}

	protected virtual void UpdateDelta()
	{
		_deltaPixels.x = (_touch.position.x - _touchOriginScreen.x) * dragScaleFactor.x;
		_deltaPixels.y = (_touch.position.y - _touchOriginScreen.y) * dragScaleFactor.y;
		if (_deltaPixels.sqrMagnitude > _dragDeltaMagnitudeMaxSq)
		{
			_deltaPixels = _deltaPixels.normalized * dragDeltaMagnitudeMaxPixels;
		}
		_movingPartOffset.x = _deltaPixels.x;
		_movingPartOffset.y = _deltaPixels.y;
	}

	protected bool SetTouch(VCTouchWrapper tw)
	{
		if (requireExclusiveTouch)
		{
			foreach (VCTouchWrapper item in touchesInUse)
			{
				if (item.fingerId == tw.fingerId)
				{
					return false;
				}
			}
		}
		_touch = tw;
		TapCount++;
		if (TapCount == 1)
		{
			_tapTime = Time.time;
		}
		else if (TapCount > 0 && TapCount % 2 == 0 && OnDoubleTap != null)
		{
			OnDoubleTap(this);
		}
		touchesInUse.Add(tw);
		_wasDragging = true;
		return true;
	}

	protected void StopDragging()
	{
		SetPosition(movingPart, _movingPartOrigin);
		_deltaPixels = Vector2.zero;
		_wasDragging = false;
		touchesInUse.Remove(_touch);
		_touch = null;
	}

	protected float RangeAdjust(float val, float min, float max)
	{
		float num = max - min;
		float num2 = Mathf.Abs(val);
		if (num2 < min)
		{
			return 0f;
		}
		if (num2 > max)
		{
			return 1f * VCUtils.GetSign(val);
		}
		return (num2 - min) / num * VCUtils.GetSign(val);
	}
}
