using UnityEngine;

public class VCButtonEzgui : VCButtonWithBehaviours
{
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
		if (colliderObject == upStateObject || colliderObject == pressedStateObject)
		{
			Debug.LogWarning("VCButtonEZGUI may not behave properly when the hitTestGameObject is the same as the up or pressedStateGameObject!  You should add a Collider to a gameObject independent from the EZGUI UI components.");
		}
		return true;
	}

	protected override void InitBehaviours()
	{
		_upBehaviour = GetEzguiBehavior(upStateObject);
		_pressedBehavior = GetEzguiBehavior(pressedStateObject);
	}

	protected override void ShowPressedState(bool pressed)
	{
		if (pressed)
		{
			if (_upBehaviour != null)
			{
				(_upBehaviour as SpriteRoot).Hide(true);
			}
			if (_pressedBehavior != null)
			{
				(_pressedBehavior as SpriteRoot).Hide(false);
			}
		}
		else
		{
			if (_upBehaviour != null)
			{
				(_upBehaviour as SpriteRoot).Hide(false);
			}
			if (_pressedBehavior != null)
			{
				(_pressedBehavior as SpriteRoot).Hide(true);
			}
		}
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
