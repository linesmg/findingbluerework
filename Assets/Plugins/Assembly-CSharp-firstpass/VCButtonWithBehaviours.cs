using UnityEngine;

public class VCButtonWithBehaviours : VCButtonBase
{
	public GameObject upStateObject;

	public GameObject pressedStateObject;

	public GameObject colliderObject;

	protected Behaviour _upBehaviour;

	protected Behaviour _pressedBehavior;

	protected bool _requireCollider = true;

	protected override bool Init()
	{
		if (!base.Init())
		{
			return false;
		}
		InitGameObjects();
		InitBehaviours();
		return true;
	}

	protected void InitGameObjects()
	{
		if (upStateObject == null && pressedStateObject == null)
		{
			Debug.LogWarning("No up or pressed state GameObjects specified! Setting upStateObject to this.gameObject.");
			upStateObject = base.gameObject;
		}
		if (colliderObject == null)
		{
			colliderObject = upStateObject ?? pressedStateObject ?? base.gameObject;
		}
		InitCollider(colliderObject);
		if (_requireCollider && _collider == null)
		{
			VCUtils.DestroyWithError(base.gameObject, "colliderObject must have a Collider component!  Destroying this control.");
		}
	}

	protected virtual void InitBehaviours()
	{
	}

	protected override bool Colliding(VCTouchWrapper tw)
	{
		return AABBContains(tw.position);
	}

	protected override void ShowPressedState(bool pressed)
	{
		if (pressed)
		{
			if (_upBehaviour != null)
			{
				_upBehaviour.enabled = false;
			}
			if (_pressedBehavior != null)
			{
				_pressedBehavior.enabled = true;
			}
		}
		else
		{
			if (_upBehaviour != null)
			{
				_upBehaviour.enabled = true;
			}
			if (_pressedBehavior != null)
			{
				_pressedBehavior.enabled = false;
			}
		}
	}
}
