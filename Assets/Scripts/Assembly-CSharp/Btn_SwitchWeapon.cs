using System;
using UnityEngine;

public class Btn_SwitchWeapon : MonoBehaviour
{
	[Serializable]
	public class SwitchWeaponBtn
	{
		public Material standingMat;

		public Material crouchMat;

		public float timeBeforeTouchAgain = 1f;

		private int weaponIndex;

		private float timeBeforeTouchCounter;

		public int WeaponIndex
		{
			get
			{
				return weaponIndex;
			}
		}

		public void SwitchWeapon(int index)
		{
			if (Time.time - timeBeforeTouchCounter > timeBeforeTouchAgain)
			{
				FPS_Weapons.SwitchWeapon(index);
				weaponIndex = index;
				timeBeforeTouchCounter = Time.time;
			}
		}

		public void SwitchWeapon()
		{
			if (Time.time - timeBeforeTouchCounter > timeBeforeTouchAgain)
			{
				FPS_Weapons.SwitchWeapon();
				weaponIndex = FPS_Weapons.GetCurrentWeapon().index;
				timeBeforeTouchCounter = Time.time;
			}
		}
	}

	public FPS_Input.Button btnInfo = new FPS_Input.Button();

	public SwitchWeaponBtn switchBtn = new SwitchWeaponBtn();

	private bool isComputerControlled;

	public void Awake()
	{
		isComputerControlled = ((Application.platform != RuntimePlatform.IPhonePlayer && Application.platform != RuntimePlatform.Android) ? true : false);
		btnInfo.OnTouchDown = OnTouchDown;
		btnInfo.OnTouchHold = OnTouchHold;
		btnInfo.OnTouchUp = OnTouchUp;
		if (isComputerControlled)
		{
		}
	}

	private void Start()
	{
		FPS_Weapons.ForceSwitchWeapon(0);
	}

	public void Update()
	{
		if (isComputerControlled && Input.GetButtonDown("Switch Weapon"))
		{
			switchBtn.SwitchWeapon();
		}
	}

	private void OnTouchDown(Touch touch)
	{
		switchBtn.SwitchWeapon();
	}

	private void OnTouchHold(Touch touch)
	{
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
