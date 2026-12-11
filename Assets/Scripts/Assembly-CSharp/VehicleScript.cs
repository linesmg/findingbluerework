using System;
using System.Collections;
using System.Collections.Generic;
using Boo.Lang;
using Boo.Lang.Runtime;
using UnityEngine;

[Serializable]
public class VehicleScript : MonoBehaviour
{
	[Serializable]
	internal sealed class _0024Action_0024887 : GenericGenerator<WaitForSeconds>
	{
		[Serializable]
		internal sealed class _0024 : GenericGeneratorEnumerator<WaitForSeconds>, IEnumerator
		{
			internal VehicleScript _0024self__0024888;

			public _0024(VehicleScript self_)
			{
				_0024self__0024888 = self_;
			}

			public override bool MoveNext()
			{
				int state = _state;
				int num;
				if (state != 2)
				{
					if (state == 1)
					{
						goto IL_00cc;
					}
					if (!_0024self__0024888.opened && !_0024self__0024888.temp)
					{
						VehicleScript vehicleScript = _0024self__0024888;
						object obj = _0024self__0024888.Player;
						if (!(obj is GameObject))
						{
							obj = RuntimeServices.Coerce(obj, typeof(GameObject));
						}
						vehicleScript.GetIn((GameObject)obj);
						_0024self__0024888.opened = true;
						_0024self__0024888.temp = true;
						num = (Yield(2, new WaitForSeconds(_0024self__0024888.waitTime)) ? 1 : 0);
						goto IL_00e0;
					}
				}
				else
				{
					_0024self__0024888.temp = false;
				}
				YieldDefault(1);
				goto IL_00cc;
				IL_00cc:
				num = 0;
				goto IL_00e0;
				IL_00e0:
				return (byte)num != 0;
			}
		}

		internal VehicleScript _0024self__0024889;

		public _0024Action_0024887(VehicleScript self_)
		{
			_0024self__0024889 = self_;
		}

		public override IEnumerator<WaitForSeconds> GetEnumerator()
		{
			return new _0024(_0024self__0024889);
		}
	}

	public int number;

	private GameObject weaponCamera;

	public GameObject vehicleCam;

	public Transform vehicleCameraTarget;

	public GameObject vehicle;

	private object Player;

	public Transform GetOutPosition;

	public CarController VehicleControllScript;

	public RadarTargetShift radar;

	private bool opened;

	private float waitTime;

	private bool temp;

	private GameObject mainCamera;

	public UIButton btn1;

	public UIButton btn2;

	public UIButton btn3;

	public UIButton btn4;

	public UIStateToggleBtn btn5;

	public UIButton btn6;

	public UIButton btn7;

	public GameObject bottom;

	private Transform myTransform;

	public VehicleScript()
	{
		number = 1;
		waitTime = 1f;
	}

		public virtual void Awake()
	{
		GameObject rc = GameObject.Find("RadarController");
		if (rc != null) radar = (RadarTargetShift)rc.GetComponent("RadarTargetShift");
		bottom = GameObject.Find("limitdeadlineForPlayerAndEnemy");
		btn1 = FindEZBtn("EZrunBtn");
		btn2 = FindEZBtn("EZButton3");
		btn3 = FindEZBtn("EZButton4");
		btn4 = FindEZBtn("EZButton6");
		GameObject b5 = GameObject.Find("EZButton1");
		if (b5 != null) btn5 = (UIStateToggleBtn)b5.GetComponent("UIStateToggleBtn");
		btn6 = FindEZBtn("EZButton8");
		btn7 = FindEZBtn("EZButton9");
		myTransform = base.transform;
	}

	private static UIButton FindEZBtn(string n)
	{
		GameObject g = GameObject.Find(n);
		return g != null ? (UIButton)g.GetComponent("UIButton") : null;
	}


	public virtual void Start()
	{
		Player = GameObject.FindWithTag("Player");
		mainCamera = GameObject.FindWithTag("MainCamera");
		weaponCamera = GameObject.FindWithTag("WeaponCamera");
		vehicleCam.GetComponent<Camera>().enabled = false;
		VehicleControllScript.controlsEnabled = false;
		((AudioListener)vehicleCam.GetComponent(typeof(AudioListener))).enabled = false;
	}

		public virtual void Update()
	{
		if (bottom != null && !(myTransform.position.y >= bottom.transform.position.y) && opened)
		{
			GetOut((GameObject)Player);
		}
		EZButtoncs eZButtoncs = null;
		GameObject ezCtrl = GameObject.Find("EZButtonController");
		if (ezCtrl != null) eZButtoncs = (EZButtoncs)ezCtrl.GetComponent("EZButtoncs");
		bool exitPressed = (eZButtoncs != null && eZButtoncs.btpress5) || Input.GetKeyDown(KeyCode.E) || Input.GetKeyDown(KeyCode.F);
		if (exitPressed && opened && !temp)
		{
			GetOut((GameObject)Player);
			opened = false;
			temp = false;
		}
	}


	public virtual IEnumerator Action()
	{
		return new _0024Action_0024887(this).GetEnumerator();
	}

	public virtual void GetIn(GameObject Player)
	{
				if (btn1 != null) btn1.Hide(true);
		if (btn2 != null) btn2.Hide(true);
		if (btn3 != null) btn3.Hide(true);
		if (btn4 != null) btn4.Hide(true);
		if (btn5 != null) btn5.Hide(true);
		if (btn6 != null) btn6.Hide(false);
		if (btn7 != null) btn7.Hide(false);
		if (radar != null)
		{
			if (number == 1) radar.ct = true;
			if (number == 2) radar.ct2 = true;
			if (number == 3) radar.ct3 = true;
		}

		VehicleCamera vehicleCamera = (VehicleCamera)vehicleCam.transform.GetComponent("VehicleCamera");
		vehicleCamera.target = vehicleCameraTarget;
		Component[] componentsInChildren = Player.GetComponentsInChildren(typeof(MonoBehaviour));
		int i = 0;
		Component[] array = componentsInChildren;
		for (int num = array.Length; i < num; i++)
		{
			MonoBehaviour monoBehaviour = (MonoBehaviour)array[i];
			if ((bool)monoBehaviour && monoBehaviour != (DontGoThroughThingsJS)Player.GetComponent(typeof(DontGoThroughThingsJS)))
			{
				monoBehaviour.enabled = false;
			}
		}
		Component[] componentsInChildren2 = Player.GetComponentsInChildren(typeof(Renderer));
		int j = 0;
		Component[] array2 = componentsInChildren2;
		for (int num2 = array2.Length; j < num2; j++)
		{
			((Renderer)array2[j]).enabled = false;
		}
		Player.transform.parent = vehicle.transform;
		Player.transform.position = vehicleCameraTarget.transform.position;
		Player.GetComponent<Rigidbody>().isKinematic = true;
		Player.GetComponent<Collider>().isTrigger = true;
		weaponCamera.GetComponent<Camera>().enabled = false;
		((AudioListener)weaponCamera.GetComponent(typeof(AudioListener))).enabled = false;
		mainCamera.GetComponent<Camera>().enabled = false;
		vehicleCam.GetComponent<Camera>().enabled = true;
		VehicleControllScript.controlsEnabled = true;
		((AudioListener)vehicleCam.GetComponent(typeof(AudioListener))).enabled = true;
	}

		public virtual void GetOut(GameObject Player)
	{
		if (btn1 != null) btn1.Hide(false);
		if (btn2 != null) btn2.Hide(false);
		if (btn3 != null) btn3.Hide(false);
		if (btn4 != null) btn4.Hide(false);
		if (btn5 != null) btn5.Hide(false);
		if (btn6 != null) btn6.Hide(true);
		if (btn7 != null) btn7.Hide(true);
		if (radar != null)
		{
			if (number == 1) radar.ct = false;
			if (number == 2) radar.ct2 = false;
			if (number == 3) radar.ct3 = false;
		}
		Component[] componentsInChildren = Player.GetComponentsInChildren(typeof(MonoBehaviour));
		int i = 0;
		Component[] array = componentsInChildren;
		for (int num = array.Length; i < num; i++)
		{
			MonoBehaviour monoBehaviour = array[i] as MonoBehaviour;
			if ((bool)monoBehaviour)
			{
				monoBehaviour.enabled = true;
			}
		}
		Component[] componentsInChildren2 = Player.GetComponentsInChildren(typeof(Renderer));
		int j = 0;
		Component[] array2 = componentsInChildren2;
		for (int num2 = array2.Length; j < num2; j++)
		{
			((Renderer)array2[j]).enabled = true;
		}
		Player.transform.parent = null;
		Player.GetComponent<Rigidbody>().isKinematic = false;
		Player.GetComponent<Collider>().isTrigger = false;
		Player.transform.position = GetOutPosition.transform.position;
		Player.transform.rotation = Quaternion.identity;
		weaponCamera.GetComponent<Camera>().enabled = true;
		((AudioListener)weaponCamera.GetComponent(typeof(AudioListener))).enabled = true;
		mainCamera.GetComponent<Camera>().enabled = true;
		vehicleCam.GetComponent<Camera>().enabled = false;
		((AudioListener)vehicleCam.GetComponent(typeof(AudioListener))).enabled = false;
		VehicleControllScript.controlsEnabled = false;
	}

	public virtual void Main()
	{
	}
}
