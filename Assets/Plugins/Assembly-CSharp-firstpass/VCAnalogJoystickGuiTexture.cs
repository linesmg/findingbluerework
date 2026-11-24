using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class VCAnalogJoystickGuiTexture : VCAnalogJoystickBase
{
	public Vector2 hitRectScale = new Vector2(1f, 1f);

	protected Image _movingPartGuiTexture;

	protected override bool Init()
	{
		if (!base.Init())
		{
			return false;
		}
		_movingPartGuiTexture = movingPart.GetComponent<Image>();
		return true;
	}

	protected override void InitOriginValues()
	{
		_touchOrigin = movingPart.transform.position;
		_touchOriginScreen = new Vector2(_touchOrigin.x * (float)Screen.width, _touchOrigin.y * (float)Screen.height);
		_movingPartOrigin = movingPart.transform.position;
	}

	protected override void UpdateDelta()
	{
		base.UpdateDelta();
		_movingPartOffset.x = _deltaPixels.x / (float)Screen.width;
		_movingPartOffset.y = _deltaPixels.y / (float)Screen.height;
	}

	protected override bool Colliding(VCTouchWrapper tw)
	{
		if (!tw.Active)
		{
			return false;
		}
		if (_collider != null)
		{
			return AABBContains(tw.position);
		}
		Rect r = GetScreenRect(_movingPartGuiTexture);
		VCUtils.ScaleRect(ref r, hitRectScale);
		return r.Contains(tw.position);
	}

	protected override void ProcessTouch(VCTouchWrapper tw)
	{
		if (measureDeltaRelativeToCenter)
		{
			_touchOrigin = movingPart.transform.position;
			_touchOriginScreen.x = _touchOrigin.x * (float)Screen.width;
			_touchOriginScreen.y = _touchOrigin.y * (float)Screen.height;
		}
		else
		{
			_touchOrigin.x = tw.position.x / (float)Screen.width;
			_touchOrigin.y = tw.position.y / (float)Screen.height;
			_touchOrigin.z = movingPart.transform.position.z;
			_touchOriginScreen.x = tw.position.x;
			_touchOriginScreen.y = tw.position.y;
		}
		if (positionAtTouchLocation)
		{
			_movingPartOrigin = _touchOrigin;
			basePart.transform.position = new Vector3(_touchOrigin.x, _touchOrigin.y, basePart.transform.position.z);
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
			_visibleBehaviourComponents = new List<Behaviour>(basePart.GetComponentsInChildren<Image>());
		}
		foreach (Behaviour visibleBehaviourComponent in _visibleBehaviourComponents)
		{
			visibleBehaviourComponent.enabled = visible;
		}
		_movingPartVisible = visible && !hideMovingPart;
		if (_movingPartGuiTexture != null)
		{
			_movingPartGuiTexture.enabled = _movingPartVisible;
		}
		_visible = visible;
	}

	private static Rect GetScreenRect(Image img)
	{
		if (img == null) return new Rect();
		RectTransform rt = img.rectTransform;
		Vector3[] corners = new Vector3[4];
		rt.GetWorldCorners(corners);
		return new Rect(corners[0].x, corners[0].y, corners[2].x - corners[0].x, corners[2].y - corners[0].y);
	}
}
