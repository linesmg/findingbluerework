using System;
using System.Collections;
using System.Collections.Generic;
using Boo.Lang;
using Boo.Lang.Runtime;
using UnityEngine;

[Serializable]
public class VehicleScript1 : MonoBehaviour
{
	[Serializable]
	internal sealed class _0024Action_0024890 : GenericGenerator<WaitForSeconds>
	{
		[Serializable]
		internal sealed class _0024 : GenericGeneratorEnumerator<WaitForSeconds>, IEnumerator
		{
			internal VehicleScript1 _0024self__0024891;

			public _0024(VehicleScript1 self_)
			{
				_0024self__0024891 = self_;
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
					if (!_0024self__0024891.opened && !_0024self__0024891.temp)
					{
						VehicleScript1 vehicleScript = _0024self__0024891;
						object obj = _0024self__0024891.Player;
						if (!(obj is GameObject))
						{
							obj = RuntimeServices.Coerce(obj, typeof(GameObject));
						}
						vehicleScript.GetIn((GameObject)obj);
						_0024self__0024891.opened = true;
						_0024self__0024891.temp = true;
						num = (Yield(2, new WaitForSeconds(_0024self__0024891.waitTime)) ? 1 : 0);
						goto IL_00e0;
					}
				}
				else
				{
					_0024self__0024891.temp = false;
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

		internal VehicleScript1 _0024self__0024892;

		public _0024Action_0024890(VehicleScript1 self_)
		{
			_0024self__0024892 = self_;
		}

		public override IEnumerator<WaitForSeconds> GetEnumerator()
		{
			return new _0024(_0024self__0024892);
		}
	}

	private GameObject weaponCamera;

	public GameObject vehicleCam;

	public Transform vehicleCameraTarget;

	public GameObject vehicle;

	private object Player;

	public Transform GetOutPosition;

	public HelicopterController VehicleControllScript;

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

	public UIButton btn8;

	public SpriteText txt;

	public J4 roketSC;

	public WeaponManager weaponSC;

	public VehicleScript1()
	{
		waitTime = 1f;
	}

	public virtual void Awake()
	{
		radar = (RadarTargetShift)GameObject.Find("RadarController").GetComponent("RadarTargetShift");
		btn1 = (UIButton)GameObject.Find("EZrunBtn").GetComponent("UIButton");
		btn2 = (UIButton)GameObject.Find("EZButton3").GetComponent("UIButton");
		btn3 = (UIButton)GameObject.Find("EZButton4").GetComponent("UIButton");
		btn4 = (UIButton)GameObject.Find("EZButton6").GetComponent("UIButton");
		btn5 = (UIStateToggleBtn)GameObject.Find("EZButton1").GetComponent("UIStateToggleBtn");
		btn6 = (UIButton)GameObject.Find("EZButton8").GetComponent("UIButton");
		btn7 = (UIButton)GameObject.Find("EZButton9").GetComponent("UIButton");
		btn8 = (UIButton)GameObject.Find("EZButton7").GetComponent("UIButton");
		txt = (SpriteText)GameObject.Find("EZbulletLeft7").GetComponent("SpriteText");
		weaponSC = (WeaponManager)GameObject.Find("WeaponManager").GetComponent("WeaponManager");
	}

	public virtual void Start()
	{
		VehicleControllScript = (HelicopterController)GameObject.Find("Helicopter").GetComponent("HelicopterController");
		Player = GameObject.FindWithTag("Player");
		mainCamera = GameObject.FindWithTag("MainCamera");
		weaponCamera = GameObject.FindWithTag("WeaponCamera");
		vehicleCam.GetComponent<Camera>().enabled = false;
		VehicleControllScript.controlsEnabled = false;
		((AudioListener)vehicleCam.GetComponent(typeof(AudioListener))).enabled = false;
	}

	public virtual void Update()
	{
		EZButtoncs eZButtoncs = null;
		eZButtoncs = (EZButtoncs)GameObject.Find("EZButtonController").GetComponent("EZButtoncs");
		if (eZButtoncs.btpress5 && opened && !temp)
		{
			object obj = Player;
			if (!(obj is GameObject))
			{
				obj = RuntimeServices.Coerce(obj, typeof(GameObject));
			}
			GetOut((GameObject)obj);
			opened = false;
			temp = false;
		}
	}

	public virtual IEnumerator Action()
	{
		return new _0024Action_0024890(this).GetEnumerator();
	}

	public virtual void GetIn(GameObject Player)
	{
		weaponSC.HideAll();
		btn1.Hide(true);
		btn2.Hide(true);
		btn3.Hide(true);
		btn4.Hide(true);
		btn5.Hide(true);
		btn6.Hide(false);
		btn7.Hide(false);
		btn8.Hide(false);
		txt.Hide(false);
		radar.ht = true;
		roketSC.controlEnable = true;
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
		btn1.Hide(false);
		btn2.Hide(false);
		btn3.Hide(false);
		btn4.Hide(false);
		btn5.Hide(false);
		btn6.Hide(true);
		btn7.Hide(true);
		btn8.Hide(true);
		txt.Hide(true);
		roketSC.controlEnable = false;
		radar.ht = false;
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
