using System;
using System.Collections;
using System.Collections.Generic;
using Boo.Lang;
using Boo.Lang.Runtime;
using UnityEngine;

[Serializable]
public class Turret : MonoBehaviour
{
	[Serializable]
	internal sealed class _0024Action_0024884 : GenericGenerator<WaitForSeconds>
	{
		[Serializable]
		internal sealed class _0024 : GenericGeneratorEnumerator<WaitForSeconds>, IEnumerator
		{
			internal Turret _0024self__0024885;

			public _0024(Turret self_)
			{
				_0024self__0024885 = self_;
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
					if (!_0024self__0024885.opened && !_0024self__0024885.temp)
					{
						Turret turret = _0024self__0024885;
						object obj = _0024self__0024885.Player;
						if (!(obj is GameObject))
						{
							obj = RuntimeServices.Coerce(obj, typeof(GameObject));
						}
						turret.GetIn((GameObject)obj);
						_0024self__0024885.opened = true;
						_0024self__0024885.temp = true;
						num = (Yield(2, new WaitForSeconds(_0024self__0024885.waitTime)) ? 1 : 0);
						goto IL_00e0;
					}
				}
				else
				{
					_0024self__0024885.temp = false;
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

		internal Turret _0024self__0024886;

		public _0024Action_0024884(Turret self_)
		{
			_0024self__0024886 = self_;
		}

		public override IEnumerator<WaitForSeconds> GetEnumerator()
		{
			return new _0024(_0024self__0024886);
		}
	}

	private GameObject weaponCamera;

	public GameObject vehicleCam;

	public Transform vehicleCameraTarget;

	public GameObject vehicle;

	private object Player;

	public Transform GetOutPosition;

	public MouseLook1 VehicleControllScript;

	public WeaponScript2 VehicleControllScript2;

	public RadarTargetShift radar;

	private bool opened;

	private float waitTime;

	private bool temp;

	private GameObject mainCamera;

	public Turret()
	{
		waitTime = 1f;
	}

	public virtual void Start()
	{
		VehicleControllScript = (MouseLook1)GameObject.Find("turret").GetComponent("MouseLook1");
		VehicleControllScript2 = (WeaponScript2)GameObject.Find("MGS").GetComponent("WeaponScript2");
		radar = (RadarTargetShift)GameObject.Find("RadarController").GetComponent("RadarTargetShift");
		Player = GameObject.FindWithTag("Player");
		mainCamera = GameObject.FindWithTag("MainCamera");
		weaponCamera = GameObject.FindWithTag("WeaponCamera");
		vehicleCam.GetComponent<Camera>().enabled = false;
		VehicleControllScript.controlsEnabled = false;
		VehicleControllScript2.controlsEnabled = false;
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
		return new _0024Action_0024884(this).GetEnumerator();
	}

	public virtual void GetIn(GameObject Player)
	{
		radar.ct = true;
		VehicleCamera vehicleCamera = (VehicleCamera)vehicleCam.transform.GetComponent("VehicleCamera");
		vehicleCamera.target = vehicleCameraTarget;
		Component[] componentsInChildren = Player.GetComponentsInChildren(typeof(MonoBehaviour));
		int i = 0;
		Component[] array = componentsInChildren;
		for (int num = array.Length; i < num; i++)
		{
			MonoBehaviour monoBehaviour = (MonoBehaviour)array[i];
			if ((bool)monoBehaviour)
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
		VehicleControllScript2.controlsEnabled = true;
		((AudioListener)vehicleCam.GetComponent(typeof(AudioListener))).enabled = true;
	}

	public virtual void GetOut(GameObject Player)
	{
		radar.ct = false;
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
		weaponCamera.GetComponent<Camera>().enabled = true;
		((AudioListener)weaponCamera.GetComponent(typeof(AudioListener))).enabled = true;
		mainCamera.GetComponent<Camera>().enabled = true;
		vehicleCam.GetComponent<Camera>().enabled = false;
		((AudioListener)vehicleCam.GetComponent(typeof(AudioListener))).enabled = false;
		VehicleControllScript.controlsEnabled = false;
		VehicleControllScript2.controlsEnabled = false;
	}

	public virtual void Main()
	{
	}
}
