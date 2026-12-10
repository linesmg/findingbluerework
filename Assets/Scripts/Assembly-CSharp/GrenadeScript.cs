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
						if (_0024self__0024571.NoLimits || _0024self__0024571.item.a6 > 0)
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
    GameObject stObj = GameObject.Find("SaveTool");
    if (stObj != null) stScript = stObj.GetComponent<SaveTool>();
    
    GameObject itemObj = GameObject.Find("02ItemStatus");
    if (itemObj != null) item = itemObj.GetComponent<itemStatus>();
    
    GameObject mbtObj = GameObject.Find("EZButtonController");
    if (mbtObj != null) mbt = mbtObj.GetComponent<EZButtoncs>();
}

	public virtual void Update()
	{
		if (txt != null && item != null) txt.Text = NoLimits ? "inf" : item.a6.ToString();
		if (!selected || Time.timeScale <= 0f) return;

		bool hasAmmo = NoLimits || (item != null && item.a6 > 0);
		if (Input.GetMouseButtonDown(0) && !throwingGrenade && hasAmmo)
		{
			StartCoroutine(ThrowGrenade(5f));
		}
	}


		public virtual IEnumerator ThrowGrenade(float power)
	{
		throwingGrenade = true;

		if (weaponAnim != null)
		{
			var anim = weaponAnim.GetComponent<Animation>();
			if (anim != null && anim[grenadeThrow] != null)
			{
				anim[grenadeThrow].speed = 1.0f;
				anim.Rewind(grenadeThrow);
				anim.Play(grenadeThrow);
			}
		}

		// Выпускаем гранату ровно в верхней точке замаха (0.22 сек)
		yield return new WaitForSeconds(0.22f);

		if (grenadeRenderer != null) grenadeRenderer.enabled = false;

		Camera cam = Camera.main != null ? Camera.main : FindObjectOfType<Camera>();
		Vector3 startPos = cam != null ? cam.transform.position + cam.transform.forward * 0.6f + cam.transform.right * 0.12f : spawnPos.position;
		Quaternion startRot = cam != null ? cam.transform.rotation : spawnPos.rotation;

		Rigidbody instantGrenade = Instantiate(grenade, startPos, startRot);

		// Летит ровно туда, куда наведён прицел (с лёгкой дугой 0.08f)
		Vector3 fwd = cam != null ? (cam.transform.forward + Vector3.up * 0.08f).normalized : (spawnPos.forward + Vector3.up * 0.08f).normalized;
		instantGrenade.AddForce(fwd * 2.0f * throwForce, ForceMode.Impulse);

		Collider myCollider = transform.root.GetComponent<Collider>();
		if (myCollider != null) Physics.IgnoreCollision(instantGrenade.GetComponent<Collider>(), myCollider);

		if (!NoLimits && item != null) item.a6--;

		yield return new WaitForSeconds(0.95f);

		if (grenadeRenderer != null) grenadeRenderer.enabled = true;

		throwingGrenade = false;
		StartCoroutine(DrawWeapon());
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
