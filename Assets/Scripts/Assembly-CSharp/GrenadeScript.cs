using System;
using System.Collections;
using System.Collections.Generic;
using Boo.Lang;
using UnityEngine;

[Serializable]
public class GrenadeScript : MonoBehaviour
{
	[Serializable]
	internal sealed class _0024ThrowGrenade_0024562 : GenericGenerator<WaitForSeconds>
	{
		[Serializable]
		internal sealed class _0024 : GenericGeneratorEnumerator<WaitForSeconds>, IEnumerator
		{
			internal Rigidbody _0024instantGrenade_0024563;

			internal Vector3 _0024fwd_0024564;

			internal float _0024power_0024565;

			internal GrenadeScript _0024self__0024566;

			public _0024(float power, GrenadeScript self_)
			{
				_0024power_0024565 = power;
				_0024self__0024566 = self_;
			}

			public override bool MoveNext()
			{
				int num;
				switch (_state)
				{
				default:
					if (_0024self__0024566.item.weapon5 != 1 && (_0024self__0024566.throwingGrenade || (_0024self__0024566.item.a6 <= 0 && !_0024self__0024566.NoLimits)))
					{
						goto case 1;
					}
					_0024self__0024566.throwingGrenade = true;
					_0024self__0024566.weaponAnim.GetComponent<Animation>()[_0024self__0024566.grenadeThrow].speed = _0024self__0024566.weaponAnim.GetComponent<Animation>()[_0024self__0024566.grenadeThrow].clip.length / 0.4f;
					_0024self__0024566.weaponAnim.GetComponent<Animation>().Play(_0024self__0024566.grenadeThrow);
					num = (Yield(2, new WaitForSeconds(0.2f)) ? 1 : 0);
					break;
				case 2:
					_0024self__0024566.grenadeRenderer.enabled = false;
					_0024instantGrenade_0024563 = UnityEngine.Object.Instantiate(_0024self__0024566.grenade, _0024self__0024566.spawnPos.position, _0024self__0024566.spawnPos.rotation);
					_0024fwd_0024564 = _0024self__0024566.spawnPos.forward;
					_0024instantGrenade_0024563.AddForce(_0024fwd_0024564 * _0024power_0024565 * _0024self__0024566.throwForce);
					Physics.IgnoreCollision(_0024instantGrenade_0024563.GetComponent<Collider>(), _0024self__0024566.transform.root.GetComponent<Collider>());
					Physics.IgnoreCollision(_0024instantGrenade_0024563.GetComponent<Collider>(), GameObject.FindWithTag("Player").transform.root.GetComponent<Collider>());
					if (!_0024self__0024566.NoLimits)
					{
						_0024self__0024566.item.a6 = _0024self__0024566.item.a6 - 1;
					}
					num = (Yield(3, new WaitForSeconds(1f)) ? 1 : 0);
					break;
				case 3:
					_0024self__0024566.grenadeRenderer.enabled = true;
					_0024self__0024566.throwingGrenade = false;
					_0024self__0024566.StartCoroutine(_0024self__0024566.DrawWeapon());
					YieldDefault(1);
					goto case 1;
				case 1:
					num = 0;
					break;
				}
				return (byte)num != 0;
			}
		}

		internal float _0024power_0024567;

		internal GrenadeScript _0024self__0024568;

		public _0024ThrowGrenade_0024562(float power, GrenadeScript self_)
		{
			_0024power_0024567 = power;
			_0024self__0024568 = self_;
		}

		public override IEnumerator<WaitForSeconds> GetEnumerator()
		{
			return new _0024(_0024power_0024567, _0024self__0024568);
		}
	}

	[Serializable]
	internal sealed class _0024DrawWeapon_0024569 : GenericGenerator<WaitForSeconds>
	{
		[Serializable]
		internal sealed class _0024 : GenericGeneratorEnumerator<WaitForSeconds>, IEnumerator
		{
			internal bool _0024draw_0024570;

			internal GrenadeScript _0024self__0024571;

			public _0024(GrenadeScript self_)
			{
				_0024self__0024571 = self_;
			}

			public override bool MoveNext()
			{
				int num;
				switch (_state)
				{
				default:
					_0024self__0024571.thePower = 0f;
					_0024self__0024571.increasing = false;
					_0024draw_0024570 = true;
					if (_0024self__0024571.item.weapon1 != 1)
					{
						if (_0024self__0024571.item.a6 > 0)
						{
							_0024self__0024571.grenadeRenderer.enabled = true;
							if (_0024self__0024571.stScript.soundOn == 0)
							{
								_0024self__0024571.GetComponent<AudioSource>().clip = _0024self__0024571.soundDraw;
								_0024self__0024571.GetComponent<AudioSource>().Play();
							}
							_0024self__0024571.weaponAnim.GetComponent<Animation>()[_0024self__0024571.DrawAnimation].speed = _0024self__0024571.drawSpeed;
							_0024self__0024571.weaponAnim.GetComponent<Animation>().Play(_0024self__0024571.DrawAnimation);
							num = (Yield(2, new WaitForSeconds(0.6f)) ? 1 : 0);
							break;
						}
						goto case 2;
					}
					_0024self__0024571.grenadeRenderer.enabled = true;
					if (_0024self__0024571.stScript.soundOn == 0)
					{
						_0024self__0024571.GetComponent<AudioSource>().clip = _0024self__0024571.soundDraw;
						_0024self__0024571.GetComponent<AudioSource>().Play();
					}
					_0024self__0024571.weaponAnim.GetComponent<Animation>()[_0024self__0024571.DrawAnimation].speed = _0024self__0024571.drawSpeed;
					_0024self__0024571.weaponAnim.GetComponent<Animation>().Play(_0024self__0024571.DrawAnimation);
					num = (Yield(4, new WaitForSeconds(0.6f)) ? 1 : 0);
					break;
				case 2:
					if (_0024self__0024571.item.a6 == 0)
					{
						_0024self__0024571.grenadeRenderer.enabled = false;
						if (_0024self__0024571.stScript.soundOn == 0)
						{
							_0024self__0024571.GetComponent<AudioSource>().clip = _0024self__0024571.soundDraw;
							_0024self__0024571.GetComponent<AudioSource>().Play();
						}
						_0024self__0024571.weaponAnim.GetComponent<Animation>()[_0024self__0024571.DrawAnimation].speed = _0024self__0024571.drawSpeed;
						_0024self__0024571.weaponAnim.GetComponent<Animation>().Play(_0024self__0024571.DrawAnimation);
						num = (Yield(3, new WaitForSeconds(0.6f)) ? 1 : 0);
						break;
					}
					goto case 3;
				case 3:
				case 4:
					_0024self__0024571.selected = true;
					YieldDefault(1);
					goto case 1;
				case 1:
					num = 0;
					break;
				}
				return (byte)num != 0;
			}
		}

		internal GrenadeScript _0024self__0024572;

		public _0024DrawWeapon_0024569(GrenadeScript self_)
		{
			_0024self__0024572 = self_;
		}

		public override IEnumerator<WaitForSeconds> GetEnumerator()
		{
			return new _0024(_0024self__0024572);
		}
	}

	public float hitSpeed;

	public float drawSpeed;

	public GameObject weaponAnim;

	public string idleAnim;

	public string DrawAnimation;

	public string grenadeThrow;

	public string grenadePull;

	public AudioClip soundDraw;

	public float throwForce;

	public float powerIncreaseSpeed;

	private float powerBarFullWidth;

	private float thePower;

	private bool increasing;

	private bool throwingGrenade;

	public Rigidbody grenade;

	public Transform spawnPos;

	public Renderer grenadeRenderer;

	public Texture2D crosshair;

	public GUISkin mySkin;

	public bool selected;

	public SpriteText txt;

	private SaveTool stScript;

	public itemStatus item;

	public EZButtoncs mbt;

	public bool NoLimits { get { return PreviewLabs.PlayerPrefs.GetInt("w4") == 1; } }

	public GrenadeScript()
	{
		idleAnim = "Idle";
		DrawAnimation = "DrawAXE";
		grenadeThrow = "GrenadeThrow";
		grenadePull = "GrenadePull";
		throwForce = 15f;
		powerIncreaseSpeed = 80f;
		powerBarFullWidth = 100f;
	}

	public virtual void Awake()
	{
		stScript = (SaveTool)GameObject.Find("SaveTool").GetComponent("SaveTool");
		item = (itemStatus)GameObject.Find("02ItemStatus").GetComponent("itemStatus");
		mbt = (EZButtoncs)GameObject.Find("EZButtonController").GetComponent("EZButtoncs");
	}

	public virtual void Start()
	{
		if (weaponAnim != null)
		{
			weaponAnim.GetComponent<Animation>()[grenadePull].wrapMode = WrapMode.ClampForever;
		}
	}

	public virtual void Update()
	{
		if (txt != null)
		{
			txt.Text = string.Empty + (NoLimits ? "inf" : item.a6.ToString());
		}
		if (!selected || mbt == null)
		{
			return;
		}
		if (item.weapon5 != 1)
		{
			if ((item.a6 <= 0 && !NoLimits) || throwingGrenade)
			{
				return;
			}
			if (mbt.btactive && !(thePower >= 5f))
			{
				weaponAnim.GetComponent<Animation>().Stop();
				weaponAnim.GetComponent<Animation>()[grenadePull].speed = 1f;
				weaponAnim.GetComponent<Animation>().CrossFade(grenadePull);
				increasing = true;
			}
			if (!mbt.btactive)
			{
				increasing = false;
				if (!(thePower <= powerBarFullWidth / 2f))
				{
					StartCoroutine(ThrowGrenade(thePower));
				}
				else
				{
					weaponAnim.GetComponent<Animation>()[grenadePull].speed = -1f;
					weaponAnim.GetComponent<Animation>().CrossFade(grenadePull);
				}
			}
			if (!(thePower >= 0f))
			{
				thePower = 0f;
			}
			if (increasing)
			{
				thePower += Time.deltaTime * powerIncreaseSpeed;
				thePower = Mathf.Clamp(thePower, 0f, powerBarFullWidth);
			}
			else if (!(thePower <= 0f))
			{
				thePower -= Time.deltaTime * powerIncreaseSpeed * 2f;
			}
		}
		else
		{
			if (throwingGrenade)
			{
				return;
			}
			if (mbt.btactive && !(thePower >= 5f))
			{
				weaponAnim.GetComponent<Animation>().Stop();
				weaponAnim.GetComponent<Animation>()[grenadePull].speed = 1f;
				weaponAnim.GetComponent<Animation>().CrossFade(grenadePull);
				increasing = true;
			}
			if (!mbt.btactive)
			{
				increasing = false;
				if (!(thePower <= powerBarFullWidth / 2f))
				{
					StartCoroutine(ThrowGrenade(thePower));
				}
				else
				{
					weaponAnim.GetComponent<Animation>()[grenadePull].speed = -1f;
					weaponAnim.GetComponent<Animation>().CrossFade(grenadePull);
				}
			}
			if (!(thePower >= 0f))
			{
				thePower = 0f;
			}
			if (increasing)
			{
				thePower += Time.deltaTime * powerIncreaseSpeed;
				thePower = Mathf.Clamp(thePower, 0f, powerBarFullWidth);
			}
			else if (!(thePower <= 0f))
			{
				thePower -= Time.deltaTime * powerIncreaseSpeed * 2f;
			}
		}
	}

	public virtual IEnumerator ThrowGrenade(float power)
	{
		return new _0024ThrowGrenade_0024562(power, this).GetEnumerator();
	}

	public virtual IEnumerator DrawWeapon()
	{
		return new _0024DrawWeapon_0024569(this).GetEnumerator();
	}

	public virtual void Deselect()
	{
		selected = false;
		increasing = false;
		throwingGrenade = false;
	}

	public virtual void Main()
	{
	}
}
