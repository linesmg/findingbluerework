using UnityEngine;
using UnityEngine.UI;

public class VCButtonGuiTexture : VCButtonWithBehaviours
{
	public Vector2 hitRectScale = new Vector2(1f, 1f);

	protected Image _colliderGuiTexture;

	protected override bool Init()
	{
		_requireCollider = false;
		if (!base.Init())
		{
			return false;
		}
		if (_collider == null)
		{
			_colliderGuiTexture = colliderObject.GetComponent<Image>();
			if (_colliderGuiTexture == null)
			{
				VCUtils.DestroyWithError(base.gameObject, "There is no Collider attached to colliderObject, as well as no Image, attach one or the other.  Destroying this control.");
				return false;
			}
		}
		return true;
	}

	protected override void InitBehaviours()
	{
		if (upStateObject != null)
		{
			_upBehaviour = upStateObject.GetComponent<Image>();
		}
		if (pressedStateObject != null)
		{
			_pressedBehavior = pressedStateObject.GetComponent<Image>();
		}
	}

	protected override bool Colliding(VCTouchWrapper tw)
	{
		if (_collider != null)
		{
			return AABBContains(tw.position);
		}
		Rect r = GetScreenRect(_colliderGuiTexture);
		VCUtils.ScaleRect(ref r, hitRectScale);
		return r.Contains(tw.position);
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
