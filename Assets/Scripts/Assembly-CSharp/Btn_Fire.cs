using System;
using UnityEngine;

public class Btn_Fire : MonoBehaviour
{
	[Serializable]
	public class FireButtonProperties
	{
		public MeshRenderer meshRend;

		public float dragDivider = 2.5f;
	}

	public FPS_Input.Button btnInfo = new FPS_Input.Button();

	public FireButtonProperties fireBtn = new FireButtonProperties();

	private bool isComputerControlled;

	private void Reset()
	{
		fireBtn.meshRend = base.gameObject.GetComponent<MeshRenderer>();
	}

	public void Awake()
	{
		isComputerControlled = ((Application.platform != RuntimePlatform.IPhonePlayer && Application.platform != RuntimePlatform.Android) ? true : false);
		if (fireBtn.meshRend != null)
		{
		}
		btnInfo.OnTouchDown = OnTouchDown;
		btnInfo.OnTouchHold = OnTouchHold;
		btnInfo.OnTouchUp = OnTouchUp;
	}

	private void Start()
	{
	}

	private void Update()
	{
		if (isComputerControlled && Input.GetButton("Fire1"))
		{
			try
			{
			}
			catch
			{
			}
		}
	}

	private void OnTouchDown(Touch touch)
	{
		try
		{
			FPS_Weapons.GetCurrentWeapon().Fire();
		}
		catch
		{
		}
	}

	private void OnTouchHold(Touch touch)
	{
		try
		{
			FPS_Weapons.GetCurrentWeapon().Fire();
			FPS_Events.InputRotationVector(new Vector3(touch.deltaPosition.x / fireBtn.dragDivider, touch.deltaPosition.y / fireBtn.dragDivider, 0f));
		}
		catch
		{
		}
	}

	private void OnTouchUp(Touch touch)
	{
	}

	private void OnEnable()
	{
		FPS_Input.AddButton(btnInfo);
	}

	private void OnDisable()
	{
		FPS_Input.RemoveButton(btnInfo);
	}
}
