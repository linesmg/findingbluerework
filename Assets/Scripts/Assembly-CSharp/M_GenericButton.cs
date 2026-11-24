using System;
using UnityEngine;

public class M_GenericButton : MonoBehaviour
{
	[Serializable]
	public class ButtonInfo
	{
		public Collider colBtn;

		[HideInInspector]
		public int fingerId = 1111;

		public bool isEnabled = true;

		public M_GenericAgent agent;

		[HideInInspector]
		public bool isComputerControlled;

		public string buttonName;

		public MeshRenderer meshRend;
	}

	public ButtonInfo btnInfo = new ButtonInfo();

	private O_GeneralInfo info;

	public virtual void Reset()
	{
		SetButtonInfoVariables();
	}

	public virtual void Awake()
	{
		info = new O_GeneralInfo(this);
		if (btnInfo.agent == null || btnInfo.colBtn == null)
		{
			btnInfo.isEnabled = false;
			Debug.Log("Button Disabled Because of Invalid Fields: " + info.obj.name);
		}
	}

	public virtual void OnTouchDown(Touch touch)
	{
	}

	public virtual void OnTouchHold(Touch touch)
	{
	}

	public virtual void OnTouchUp(Touch touch)
	{
	}

	public virtual void DownInformation(Touch touch)
	{
	}

	public virtual void HoldInformation(Touch touch)
	{
	}

	public virtual void UpInformation(Touch touch)
	{
	}

	public virtual void DisableBtn()
	{
		btnInfo.isEnabled = false;
		btnInfo.meshRend.enabled = false;
	}

	public virtual void EnableBtn()
	{
		btnInfo.isEnabled = true;
		btnInfo.meshRend.enabled = true;
	}

	public virtual void OnKeyboardDown()
	{
	}

	public virtual void OnKeyboardHold()
	{
	}

	public virtual void OnKeyboardUp()
	{
	}

	public virtual void KeyboardDownInfo(string buttonName)
	{
	}

	public virtual void KeyboardHoldInfo(string buttonName)
	{
	}

	public virtual void KeyboardUpInfo(string buttonName)
	{
	}

	public virtual void MouseMoveInfo(Vector3 mouseMovement)
	{
	}

	public virtual void MouseClickDown(int mouseClick)
	{
	}

	public virtual void MouseClickHold(int mouseClick)
	{
	}

	public virtual void MouseClickUp(int mouseClick)
	{
	}

	public virtual void SwitchToComputerControlled()
	{
		btnInfo.isComputerControlled = true;
		if (btnInfo.meshRend != null)
		{
			btnInfo.meshRend.enabled = false;
		}
	}

	public virtual void SwitchToMobileControlled()
	{
		btnInfo.isComputerControlled = false;
		if (btnInfo.meshRend != null)
		{
			btnInfo.meshRend.enabled = true;
		}
	}

	[ContextMenu("Set Button Info Variables")]
	public void SetButtonInfoVariables()
	{
		btnInfo.agent = base.transform.root.GetComponent<M_GenericAgent>();
		if (GetComponent<Collider>() == null)
		{
			base.gameObject.AddComponent<BoxCollider>();
		}
		btnInfo.colBtn = GetComponent<Collider>();
		btnInfo.meshRend = base.gameObject.GetComponent<MeshRenderer>();
	}
}
