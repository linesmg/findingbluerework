using System;
using System.Collections.Generic;
using UnityEngine;

public class FPS_Input : FPS_Root
{
	[Serializable]
	public class Button
	{
		[HideInInspector]
		public int fingerId = 1111;

		public Collider collider;

		public string buttonName;

		public Camera guiCam;

		[HideInInspector]
		public Action<Touch> OnTouchDown;

		[HideInInspector]
		public Action<Touch> OnTouchHold;

		[HideInInspector]
		public Action<Touch> OnTouchUp;

		public void Init()
		{
			AddButton(this);
		}
	}

	private static List<Button> buttonList = new List<Button>();

	private static List<Camera> cameraList = new List<Camera>();

	private int i;

	private int r;

	private int x;

	private Touch touch;

	private RaycastHit hitInfo;

	private void Awake()
	{
	}

	private void Update()
	{
		if (Input.touches.Length <= 0)
		{
			return;
		}
		for (i = 0; i < Input.touches.Length; i++)
		{
			touch = Input.touches[i];
			if (touch.phase == TouchPhase.Began)
			{
				for (r = 0; r < cameraList.Count; r++)
				{
					try
					{
						if (Physics.Raycast(cameraList[r].ScreenPointToRay(new Vector3(touch.position.x, touch.position.y, 0f)), out hitInfo, cameraList[r].farClipPlane))
						{
							for (x = 0; x < buttonList.Count; x++)
							{
								try
								{
									if (buttonList[x].collider == hitInfo.collider && buttonList[x].fingerId == 1111)
									{
										buttonList[x].OnTouchDown(touch);
										buttonList[x].fingerId = touch.fingerId;
									}
								}
								catch
								{
								}
							}
						}
					}
					catch
					{
					}
				}
			}
			if (touch.phase == TouchPhase.Moved || touch.phase == TouchPhase.Stationary)
			{
				for (r = 0; r < buttonList.Count; r++)
				{
					try
					{
						if (buttonList[r].fingerId == touch.fingerId)
						{
							buttonList[r].OnTouchHold(touch);
						}
					}
					catch
					{
					}
				}
			}
			if (touch.phase == TouchPhase.Ended || touch.phase == TouchPhase.Canceled)
			{
				for (r = 0; r < buttonList.Count; r++)
				{
					try
					{
						if (buttonList[r].fingerId == touch.fingerId)
						{
							buttonList[r].fingerId = 1111;
							buttonList[r].OnTouchUp(touch);
						}
					}
					catch
					{
					}
				}
			}
		}
	}

	private void OnDestroy()
	{
		buttonList.Clear();
		cameraList.Clear();
	}

	public static void AddButton(Button button)
	{
		try
		{
			buttonList.Add(button);
			if (cameraList.Count == 0)
			{
				cameraList.Add(button.guiCam);
			}
			else if (!cameraList.Contains(button.guiCam))
			{
				cameraList.Add(button.guiCam);
			}
		}
		catch
		{
		}
	}

	public static void RemoveButton(Button button)
	{
		try
		{
			if (!buttonList.Contains(button))
			{
				return;
			}
			if (button.guiCam != null)
			{
				int num = 0;
				for (int i = 0; i < buttonList.Count; i++)
				{
					if (buttonList[i].guiCam == button.guiCam)
					{
						num++;
					}
				}
				if (num == 0)
				{
					cameraList.Remove(button.guiCam);
				}
			}
			buttonList.Remove(button);
		}
		catch
		{
		}
	}
}
