using UnityEngine;

public class VCDPadWithButtons : VCDPadBase
{
	public GameObject leftVCButtonObject;

	public GameObject rightVCButtonObject;

	public GameObject upVCButtonObject;

	public GameObject downVCButtonObject;

	public VCButtonBase LeftButton { get; private set; }

	public VCButtonBase RightButton { get; private set; }

	public VCButtonBase UpButton { get; private set; }

	public VCButtonBase DownButton { get; private set; }

	protected override bool Init()
	{
		if (!base.Init())
		{
			return false;
		}
		if ((bool)leftVCButtonObject)
		{
			LeftButton = leftVCButtonObject.GetComponent<VCButtonBase>();
		}
		if ((bool)rightVCButtonObject)
		{
			RightButton = rightVCButtonObject.GetComponent<VCButtonBase>();
		}
		if ((bool)upVCButtonObject)
		{
			UpButton = upVCButtonObject.GetComponent<VCButtonBase>();
		}
		if ((bool)downVCButtonObject)
		{
			DownButton = downVCButtonObject.GetComponent<VCButtonBase>();
		}
		SetPressedGraphics(EDirection.Left, false);
		SetPressedGraphics(EDirection.Right, false);
		SetPressedGraphics(EDirection.Up, false);
		SetPressedGraphics(EDirection.Down, false);
		if (base.JoystickMode)
		{
			if ((bool)LeftButton && !LeftButton.skipCollisionDetection)
			{
				Debug.LogWarning("When DPad is in JoystickMode, Buttons should have skipCollisionDetection set to true.  Setting it automatically for LeftButton");
				LeftButton.skipCollisionDetection = true;
			}
			if ((bool)RightButton && !RightButton.skipCollisionDetection)
			{
				Debug.LogWarning("When DPad is in JoystickMode, Buttons should have skipCollisionDetection set to true.  Setting it automatically for RightButton");
				RightButton.skipCollisionDetection = true;
			}
			if ((bool)DownButton && !DownButton.skipCollisionDetection)
			{
				Debug.LogWarning("When DPad is in JoystickMode, Buttons should have skipCollisionDetection set to true.  Setting it automatically for DownButton");
				DownButton.skipCollisionDetection = true;
			}
			if ((bool)UpButton && !UpButton.skipCollisionDetection)
			{
				Debug.LogWarning("When DPad is in JoystickMode, Buttons should have skipCollisionDetection set to true.  Setting it automatically for UpButton");
				UpButton.skipCollisionDetection = true;
			}
		}
		return true;
	}

	protected override void SetPressedGraphics(EDirection dir, bool pressed)
	{
		if (base.JoystickMode)
		{
			if (dir == EDirection.Left && LeftButton != null)
			{
				LeftButton.ForcePressed = pressed;
			}
			if (dir == EDirection.Right && RightButton != null)
			{
				RightButton.ForcePressed = pressed;
			}
			if (dir == EDirection.Up && UpButton != null)
			{
				UpButton.ForcePressed = pressed;
			}
			if (dir == EDirection.Down && DownButton != null)
			{
				DownButton.ForcePressed = pressed;
			}
		}
	}

	protected override void UpdateStateNonJoystickMode()
	{
		if (XAxisEnabled)
		{
			SetPressed(EDirection.Left, ButtonExistsAndIsPressed(LeftButton));
			SetPressed(EDirection.Right, ButtonExistsAndIsPressed(RightButton));
		}
		if (YAxisEnabled)
		{
			SetPressed(EDirection.Up, ButtonExistsAndIsPressed(UpButton));
			SetPressed(EDirection.Down, ButtonExistsAndIsPressed(DownButton));
		}
	}

	protected bool ButtonExistsAndIsPressed(VCButtonBase button)
	{
		if (button == null)
		{
			return false;
		}
		return button.Pressed;
	}
}
