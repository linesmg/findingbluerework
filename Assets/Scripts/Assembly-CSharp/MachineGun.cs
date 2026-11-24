using System;
using System.Collections;
using System.Collections.Generic;
using Boo.Lang;
using UnityEngine;

[Serializable]
public class MachineGun : MonoBehaviour
{
	[Serializable]
	internal sealed class _0024FireOneShot_0024849 : GenericGenerator<WaitForSeconds>
	{
		[Serializable]
		internal sealed class _0024 : GenericGeneratorEnumerator<WaitForSeconds>, IEnumerator
		{
			internal Vector3 _0024direction_0024850;

			internal RaycastHit _0024hit_0024851;

			internal MachineGun _0024self__0024852;

			public _0024(MachineGun self_)
			{
				_0024self__0024852 = self_;
			}

			public override bool MoveNext()
			{
				int state = _state;
				int num;
				if (state != 2)
				{
					if (state == 1)
					{
						goto IL_0164;
					}
					if (_0024self__0024852.bulletsLeft == 0)
					{
						goto IL_0180;
					}
					_0024self__0024852.bulletsLeft--;
					_0024direction_0024850 = _0024self__0024852.transform.TransformDirection(Vector3.forward);
					_0024hit_0024851 = default(RaycastHit);
					if (Physics.Raycast(_0024self__0024852.transform.position, _0024direction_0024850, out _0024hit_0024851, _0024self__0024852.range))
					{
						if ((bool)_0024hit_0024851.rigidbody)
						{
							_0024hit_0024851.rigidbody.AddForceAtPosition(_0024self__0024852.force * _0024direction_0024850, _0024hit_0024851.point);
						}
						if (!_0024self__0024852.turnOn)
						{
							_0024self__0024852.turnOn = true;
							_0024hit_0024851.collider.SendMessageUpwards("PlayerDamage", _0024self__0024852.damage, SendMessageOptions.DontRequireReceiver);
							num = (Yield(2, new WaitForSeconds(_0024self__0024852.damageWait)) ? 1 : 0);
							goto IL_018d;
						}
					}
				}
				else
				{
					_0024self__0024852.turnOn = false;
				}
				_0024self__0024852.m_LastFrameShot = Time.frameCount;
				goto IL_0180;
				IL_018d:
				return (byte)num != 0;
				IL_0180:
				YieldDefault(1);
				goto IL_0164;
				IL_0164:
				num = 0;
				goto IL_018d;
			}
		}

		internal MachineGun _0024self__0024853;

		public _0024FireOneShot_0024849(MachineGun self_)
		{
			_0024self__0024853 = self_;
		}

		public override IEnumerator<WaitForSeconds> GetEnumerator()
		{
			return new _0024(_0024self__0024853);
		}
	}

	[Serializable]
	internal sealed class _0024Reload_0024854 : GenericGenerator<WaitForSeconds>
	{
		[Serializable]
		internal sealed class _0024 : GenericGeneratorEnumerator<WaitForSeconds>, IEnumerator
		{
			internal MachineGun _0024self__0024855;

			public _0024(MachineGun self_)
			{
				_0024self__0024855 = self_;
			}

			public override bool MoveNext()
			{
				int state = _state;
				int num;
				if (state != 2)
				{
					if (state == 1)
					{
						goto IL_009c;
					}
					if (!_0024self__0024855.turnOn2)
					{
						_0024self__0024855.turnOn2 = true;
						num = (Yield(2, new WaitForSeconds(_0024self__0024855.reloadTime)) ? 1 : 0);
						goto IL_00b0;
					}
				}
				else
				{
					if (_0024self__0024855.clips > 0)
					{
						_0024self__0024855.bulletsLeft = _0024self__0024855.bulletsPerClip;
					}
					_0024self__0024855.turnOn2 = false;
				}
				YieldDefault(1);
				goto IL_009c;
				IL_009c:
				num = 0;
				goto IL_00b0;
				IL_00b0:
				return (byte)num != 0;
			}
		}

		internal MachineGun _0024self__0024856;

		public _0024Reload_0024854(MachineGun self_)
		{
			_0024self__0024856 = self_;
		}

		public override IEnumerator<WaitForSeconds> GetEnumerator()
		{
			return new _0024(_0024self__0024856);
		}
	}

	public float range;

	public float fireRate;

	public float force;

	public float damage;

	public int bulletsPerClip;

	public int clips;

	public float reloadTime;

	private ParticleEmitter hitParticles;

	public Renderer muzzleFlash;

	public Renderer muzzleFlash2;

	public float damageWait;

	public int bulletsLeft;

	private float nextFireTime;

	private int m_LastFrameShot;

	private bool turnOn;

	private bool turnOn2;

	private SaveTool stScript;

	public MachineGun()
	{
		range = 100f;
		fireRate = 0.05f;
		force = 10f;
		damage = 5f;
		bulletsPerClip = 40;
		clips = 20;
		reloadTime = 0.5f;
		m_LastFrameShot = -1;
	}

	public virtual void Awake()
	{
		stScript = (SaveTool)GameObject.Find("SaveTool").GetComponent("SaveTool");
	}

	public virtual void Start()
	{
		damage = damage * stScript.enemyF * 10f;
		bulletsLeft = bulletsPerClip;
	}

	public virtual void LateUpdate()
	{
		if (bulletsLeft != 0 && (bool)muzzleFlash)
		{
			if (m_LastFrameShot == Time.frameCount)
			{
				muzzleFlash.transform.localRotation = Quaternion.AngleAxis(UnityEngine.Random.value * 360f, Vector3.forward);
				muzzleFlash2.transform.localRotation = Quaternion.AngleAxis(UnityEngine.Random.value * 360f, Vector3.forward);
				muzzleFlash.enabled = true;
				muzzleFlash2.enabled = true;
				if (stScript.soundOn == 0 && (bool)GetComponent<AudioSource>() && !GetComponent<AudioSource>().isPlaying)
				{
					GetComponent<AudioSource>().Play();
				}
			}
			else
			{
				muzzleFlash.enabled = false;
				muzzleFlash2.enabled = false;
				if (stScript.soundOn == 0 && (bool)GetComponent<AudioSource>())
				{
					GetComponent<AudioSource>().Stop();
				}
			}
		}
		if (bulletsLeft == 0)
		{
			muzzleFlash.enabled = false;
			muzzleFlash2.enabled = false;
			if (stScript.soundOn == 0 && (bool)GetComponent<AudioSource>())
			{
				GetComponent<AudioSource>().Stop();
			}
		}
	}

	public virtual void Fire()
	{
		if (bulletsLeft > 0)
		{
			StartCoroutine(FireOneShot());
		}
		if (bulletsLeft == 0)
		{
			StartCoroutine(Reload());
		}
		if (bulletsLeft == -1)
		{
			Debug.Log("-1");
		}
	}

	public virtual IEnumerator FireOneShot()
	{
		return new _0024FireOneShot_0024849(this).GetEnumerator();
	}

	public virtual IEnumerator Reload()
	{
		return new _0024Reload_0024854(this).GetEnumerator();
	}

	public virtual int GetBulletsLeft()
	{
		return bulletsLeft;
	}

	public virtual void Main()
	{
	}
}
