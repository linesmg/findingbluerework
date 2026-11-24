using System;
using EleckTek;
using UnityEngine;

public class PauseControllerInputDetector : MonoBehaviour
{
	public enum InputPressStyle
	{
		Tapped = 0,
		Held = 1
	}

	public enum ActivationBehaviour
	{
		Toggle = 0,
		Activate = 1,
		Deactivate = 2
	}

	public enum GameObjectActivationBehaviour
	{
		ActivateWithPauseActivation = 0,
		ActivateInverseWithPauseActivation = 1,
		ActivationWithInput = 2,
		DeactivationWithInput = 3
	}

	[Serializable]
	public class PauseControllerHandler
	{
		public ActivationBehaviour activationBehaviour;

		public PauseController pauseController;
	}

	[Serializable]
	public class ActivateGameObject
	{
		public GameObjectActivationBehaviour activationBehaviour;

		public bool affectsChildren;

		public GameObject gobj;
	}

	[Serializable]
	public class GuiStateHandler
	{
		public GuiHandler pauseGui;

		public GuiHandler unpauseGui;
	}

	[Serializable]
	public class GuiHandler
	{
		public enum DisplayMode
		{
			Button = 0,
			Label = 1
		}

		public DisplayMode displayMode;

		public bool normalizedScreenRect;

		public Rect screenRect;

		public Color rectColor;

		public string textToDisplay;

		public Texture2D textureToDisplay;

		public string toolTip;

		public GuiHandler()
		{
			rectColor = Color.white;
		}
	}

	public string a_Description;

	public string pauseControllerName;

	public InputPressStyle inputPressStyle;

	public ActivationBehaviour activationBehaviour;

	public PauseController pauseController;

	public KeyCode[] keys;

	public string[] inputNames;

	public bool guiOff;

	public GuiHandler pauseActiveGui;

	public GuiHandler pauseInactiveGui;

	private bool guiButtonDown;

	public ActivateGameObject[] gameObjectActivations;

	private bool inputManagerAxisDown;

	private bool inputManagerActivate;

	private void SeekPauseControllersOnGameObject(ActivationBehaviour behaviour)
	{
		pauseController = base.gameObject.GetComponent<PauseController>();
		if ((bool)pauseController)
		{
			pauseControllerName = pauseController.pauseName;
		}
	}

	private void ProcessButtonPress(bool inputActivated)
	{
		if (inputPressStyle == InputPressStyle.Tapped)
		{
			if (inputActivated && !inputManagerAxisDown)
			{
				inputManagerAxisDown = true;
				ProcessButtonPress();
			}
			else if (!inputActivated && inputManagerAxisDown)
			{
				inputManagerAxisDown = false;
			}
		}
		else if (inputPressStyle == InputPressStyle.Held)
		{
			if (inputActivated && !inputManagerAxisDown)
			{
				inputManagerAxisDown = true;
				ProcessButtonPress();
			}
			else if (!inputActivated && inputManagerAxisDown)
			{
				inputManagerAxisDown = false;
				ProcessButtonPress();
			}
		}
	}

	private void ProcessButtonPress()
	{
		if (activationBehaviour == ActivationBehaviour.Toggle)
		{
			pauseController.activatePause = !pauseController.activatePause;
		}
		else if (activationBehaviour == ActivationBehaviour.Activate)
		{
			pauseController.activatePause = true;
		}
		else if (activationBehaviour == ActivationBehaviour.Deactivate)
		{
			pauseController.activatePause = false;
		}
		ActivateGameObject[] array = gameObjectActivations;
		ActivateGameObject[] array2 = array;
		foreach (ActivateGameObject activateGameObject in array2)
		{
			if (!activateGameObject.gobj)
			{
				continue;
			}
			GameObject gobj = activateGameObject.gobj;
			switch (activateGameObject.activationBehaviour)
			{
			case GameObjectActivationBehaviour.ActivationWithInput:
				if (activateGameObject.affectsChildren)
				{
					gobj.SetActiveRecursively(true);
				}
				else
				{
					gobj.active = true;
				}
				break;
			case GameObjectActivationBehaviour.DeactivationWithInput:
				if (activateGameObject.affectsChildren)
				{
					gobj.SetActiveRecursively(false);
				}
				else
				{
					gobj.active = false;
				}
				break;
			}
		}
	}

	protected void Reset()
	{
		SeekPauseControllersOnGameObject(activationBehaviour);
		if (pauseActiveGui != null)
		{
			pauseActiveGui.rectColor = Color.white;
		}
		if (pauseInactiveGui != null)
		{
			pauseInactiveGui.rectColor = Color.white;
		}
	}

	private void Start()
	{
	}

	private void OnGUI()
	{
		if (!pauseController || guiOff)
		{
			return;
		}
		GuiHandler guiHandler = (pauseController.activatePause ? pauseActiveGui : pauseInactiveGui);
		Rect position = new Rect(guiHandler.screenRect);
		if (guiHandler.normalizedScreenRect)
		{
			position.x *= Screen.width;
			position.y *= Screen.height;
			position.width *= Screen.width;
			position.height *= Screen.height;
		}
		GUIContent content = new GUIContent(guiHandler.textToDisplay, guiHandler.textureToDisplay, guiHandler.toolTip);
		GUI.backgroundColor = guiHandler.rectColor;
		if (guiHandler.displayMode == GuiHandler.DisplayMode.Button)
		{
			if (GUI.RepeatButton(position, content))
			{
				guiButtonDown = true;
			}
			else if (Event.current.type == EventType.Repaint)
			{
				guiButtonDown = false;
			}
		}
		else if (guiHandler.displayMode == GuiHandler.DisplayMode.Label)
		{
			GUI.Label(position, content);
		}
	}

	private void DoGameObjectActivationWatch()
	{
		bool activatePause = pauseController.activatePause;
		ActivateGameObject[] array = gameObjectActivations;
		ActivateGameObject[] array2 = array;
		foreach (ActivateGameObject activateGameObject in array2)
		{
			if (!activateGameObject.gobj)
			{
				continue;
			}
			GameObject gobj = activateGameObject.gobj;
			switch (activateGameObject.activationBehaviour)
			{
			case GameObjectActivationBehaviour.ActivateWithPauseActivation:
				if (activateGameObject.affectsChildren)
				{
					gobj.SetActiveRecursively(activatePause);
				}
				else
				{
					gobj.active = activatePause;
				}
				break;
			case GameObjectActivationBehaviour.ActivateInverseWithPauseActivation:
				if (activateGameObject.affectsChildren)
				{
					gobj.SetActiveRecursively(!activatePause);
				}
				else
				{
					gobj.active = !activatePause;
				}
				break;
			}
		}
	}

	private void Update()
	{
		bool flag = false;
		KeyCode[] array = keys;
		KeyCode[] array2 = array;
		foreach (KeyCode key in array2)
		{
			flag |= Input.GetKey(key);
		}
		string[] array3 = inputNames;
		string[] array4 = array3;
		foreach (string axisName in array4)
		{
			flag |= !Mathf.Approximately(Input.GetAxis(axisName), 0f);
		}
		flag |= guiButtonDown;
		ProcessButtonPress(flag);
		DoGameObjectActivationWatch();
	}

	private void OnDrawGizmosSelected()
	{
		if ((bool)pauseController && pauseControllerName != pauseController.pauseName)
		{
			pauseControllerName = pauseController.pauseName;
		}
	}
}
