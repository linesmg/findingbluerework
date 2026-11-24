using System.Collections.Generic;
using UnityEngine;

public class VCAnalogJoystickEzgui : VCAnalogJoystickBase
{
	protected Behaviour _movingPartBehaviorComponent;

	protected override bool Init()
	{
		if (!VCPluginSettings.EzguiEnabled(base.gameObject))
		{
			return false;
		}
		if (!base.Init())
		{
			return false;
		}
		if (colliderObject == movingPart)
		{
			Debug.LogWarning("VCAnalogJoystickEzgui may not behave properly when the colliderObject is the same as the movingPart! You should add a Collider to a gameObject independent from the EZGUI UI components.");
		}
		_movingPartBehaviorComponent = GetEzguiBehavior(movingPart);
		if (_movingPartBehaviorComponent == null)
		{
			VCUtils.DestroyWithError(base.gameObject, "Cannot find a SimpleSprite or UIButton component on movingPart.  Destroying this control.");
			return false;
		}
		if (_collider == null)
		{
			VCUtils.DestroyWithError(base.gameObject, "No collider attached to colliderGameObject!  Destroying this control.");
			return false;
		}
		return true;
	}

	protected override void InitOriginValues()
	{
		_touchOrigin = _colliderCamera.WorldToViewportPoint(movingPart.transform.position);
		_touchOriginScreen = _colliderCamera.WorldToScreenPoint(movingPart.transform.position);
		_movingPartOrigin = movingPart.transform.localPosition;
	}

	protected override bool Colliding(VCTouchWrapper tw)
	{
		if (!tw.Active)
		{
			return false;
		}
		return AABBContains(tw.position);
	}

	protected override void ProcessTouch(VCTouchWrapper tw)
	{
		if (measureDeltaRelativeToCenter)
		{
			_touchOrigin = movingPart.transform.position;
			_touchOriginScreen = _colliderCamera.WorldToScreenPoint(movingPart.transform.position);
		}
		else
		{
			_touchOrigin = _colliderCamera.ScreenToWorldPoint(tw.position);
			_touchOrigin.Set(_touchOrigin.x, _touchOrigin.y, basePart.transform.position.z);
			_touchOriginScreen.x = tw.position.x;
			_touchOriginScreen.y = tw.position.y;
		}
		if (positionAtTouchLocation)
		{
			float z = movingPart.transform.localPosition.z;
			basePart.transform.localPosition = _touchOrigin;
			movingPart.transform.position = _touchOrigin;
			_movingPartOrigin.Set(movingPart.transform.localPosition.x, movingPart.transform.localPosition.y, z);
		}
	}

	protected override void SetVisible(bool visible, bool forceUpdate)
	{
		if (!forceUpdate && _visible == visible)
		{
			return;
		}
		if (_visibleBehaviourComponents == null)
		{
			_visibleBehaviourComponents = new List<Behaviour>(basePart.GetComponentsInChildren<SimpleSprite>());
			_visibleBehaviourComponents.AddRange(basePart.GetComponentsInChildren<UIButton>());
		}
		foreach (Behaviour visibleBehaviourComponent in _visibleBehaviourComponents)
		{
			(visibleBehaviourComponent as SpriteRoot).Hide(!visible);
		}
		_movingPartVisible = visible && !hideMovingPart;
		(_movingPartBehaviorComponent as SpriteRoot).Hide(!_movingPartVisible);
		_visible = visible;
	}

	protected override void SetPosition(GameObject go, Vector3 vec)
	{
		go.transform.localPosition = vec;
	}

	protected Behaviour GetEzguiBehavior(GameObject go)
	{
		if (go == null)
		{
			return null;
		}
		Behaviour component = go.GetComponent<SimpleSprite>();
		if (component == null)
		{
			component = go.GetComponent<UIButton>();
		}
		return component;
	}
}
