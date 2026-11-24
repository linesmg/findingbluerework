using System;
using System.Collections;
using System.Collections.Generic;
using Boo.Lang;
using Boo.Lang.Runtime;
using UnityEngine;
using UnityScript.Lang;

[Serializable]
public class BreakableObject : MonoBehaviour
{
	[Serializable]
	internal sealed class _0024breakObject_0024893 : GenericGenerator<WaitForSeconds>
	{
		[Serializable]
		internal sealed class _0024 : GenericGeneratorEnumerator<WaitForSeconds>, IEnumerator
		{
			internal ParticleSystem _0024ps_0024894;

			internal Transform _0024child_0024895;

			internal IEnumerator _0024_0024iterator_002427_0024896;

			internal Transform _0024child_0024897;

			internal IEnumerator _0024_0024iterator_002428_0024898;

			internal BreakableObject _0024self__0024899;

			public _0024(BreakableObject self_)
			{
				_0024self__0024899 = self_;
			}

			public override bool MoveNext()
			{
				int num;
				switch (_state)
				{
				default:
					if (!_0024self__0024899.broken)
					{
						_0024self__0024899.broken = true;
						if (_0024self__0024899.breakParticles != null)
						{
							_0024ps_0024894 = UnityEngine.Object.Instantiate(_0024self__0024899.breakParticles, _0024self__0024899.transform.position, _0024self__0024899.transform.rotation);
							UnityEngine.Object.Destroy(_0024ps_0024894.gameObject, _0024ps_0024894.duration);
						}
						_0024self__0024899.fragmentd = UnityEngine.Object.Instantiate(_0024self__0024899.fragments, _0024self__0024899.transform.position, _0024self__0024899.transform.rotation);
						_0024self__0024899.fragmentd.localScale = _0024self__0024899.transform.localScale;
						_0024_0024iterator_002427_0024896 = UnityRuntimeServices.GetEnumerator(_0024self__0024899.fragmentd.Find("fragments"));
						while (_0024_0024iterator_002427_0024896.MoveNext())
						{
							object obj = _0024_0024iterator_002427_0024896.Current;
							if (!(obj is Transform))
							{
								obj = RuntimeServices.Coerce(obj, typeof(Transform));
							}
							_0024child_0024895 = (Transform)obj;
							if (!_0024child_0024895.gameObject.transform.GetComponent<Collider>())
							{
								_0024child_0024895.gameObject.AddComponent(typeof(MeshCollider));
								UnityRuntimeServices.Update(_0024_0024iterator_002427_0024896, _0024child_0024895);
							}
							if (!_0024child_0024895.gameObject.transform.GetComponent<Rigidbody>())
							{
								_0024child_0024895.gameObject.AddComponent(typeof(Rigidbody));
								UnityRuntimeServices.Update(_0024_0024iterator_002427_0024896, _0024child_0024895);
							}
							if (_0024self__0024899.physicMat != null)
							{
								_0024child_0024895.gameObject.GetComponent<Collider>().material = _0024self__0024899.physicMat;
								UnityRuntimeServices.Update(_0024_0024iterator_002427_0024896, _0024child_0024895);
							}
							_0024child_0024895.GetComponent<Rigidbody>().AddForce(UnityEngine.Random.Range(0f - _0024self__0024899.explosiveForce, _0024self__0024899.explosiveForce), UnityEngine.Random.Range(0f - _0024self__0024899.explosiveForce, _0024self__0024899.explosiveForce), UnityEngine.Random.Range(0f - _0024self__0024899.explosiveForce, _0024self__0024899.explosiveForce));
							UnityRuntimeServices.Update(_0024_0024iterator_002427_0024896, _0024child_0024895);
							_0024child_0024895.GetComponent<Rigidbody>().AddTorque(UnityEngine.Random.Range(0f - _0024self__0024899.explosiveForce, _0024self__0024899.explosiveForce), UnityEngine.Random.Range(0f - _0024self__0024899.explosiveForce, _0024self__0024899.explosiveForce), UnityEngine.Random.Range(0f - _0024self__0024899.explosiveForce, _0024self__0024899.explosiveForce));
							UnityRuntimeServices.Update(_0024_0024iterator_002427_0024896, _0024child_0024895);
						}
						UnityEngine.Object.Destroy(_0024self__0024899.GetComponent<Rigidbody>());
						UnityEngine.Object.Destroy(_0024self__0024899.GetComponent<Collider>());
						_0024_0024iterator_002428_0024898 = UnityRuntimeServices.GetEnumerator(_0024self__0024899.fragmentd.Find("fragments"));
						while (_0024_0024iterator_002428_0024898.MoveNext())
						{
							object obj2 = _0024_0024iterator_002428_0024898.Current;
							if (!(obj2 is Transform))
							{
								obj2 = RuntimeServices.Coerce(obj2, typeof(Transform));
							}
							_0024child_0024897 = (Transform)obj2;
						}
						if (_0024self__0024899.transform.Find("particles") != null)
						{
							_0024self__0024899.transform.Find("particles").GetComponent<ParticleEmitter>().emit = false;
						}
						_0024self__0024899.StartCoroutine(_0024self__0024899.removeColliders());
						_0024self__0024899.StartCoroutine(_0024self__0024899.removeRigids());
						if (!(_0024self__0024899.waitForDestroy <= 0f))
						{
							num = (Yield(2, new WaitForSeconds(_0024self__0024899.waitForDestroy)) ? 1 : 0);
							break;
						}
						if (!(_0024self__0024899.waitForDestroy > 0f))
						{
							num = (Yield(3, new WaitForSeconds(1f)) ? 1 : 0);
							break;
						}
					}
					goto IL_050e;
				case 2:
					UnityEngine.Object.Destroy(_0024self__0024899.fragmentd.gameObject);
					UnityEngine.Object.Destroy(_0024self__0024899.transform.gameObject);
					goto IL_050e;
				case 3:
					UnityEngine.Object.Destroy(_0024self__0024899.transform.gameObject);
					goto IL_050e;
				case 1:
					{
						num = 0;
						break;
					}
					IL_050e:
					YieldDefault(1);
					goto case 1;
				}
				return (byte)num != 0;
			}
		}

		internal BreakableObject _0024self__0024900;

		public _0024breakObject_0024893(BreakableObject self_)
		{
			_0024self__0024900 = self_;
		}

		public override IEnumerator<WaitForSeconds> GetEnumerator()
		{
			return new _0024(_0024self__0024900);
		}
	}

	[Serializable]
	internal sealed class _0024removeRigids_0024901 : GenericGenerator<WaitForSeconds>
	{
		[Serializable]
		internal sealed class _0024 : GenericGeneratorEnumerator<WaitForSeconds>, IEnumerator
		{
			internal Transform _0024child_0024902;

			internal IEnumerator _0024_0024iterator_002430_0024903;

			internal BreakableObject _0024self__0024904;

			public _0024(BreakableObject self_)
			{
				_0024self__0024904 = self_;
			}

			public override bool MoveNext()
			{
				int state = _state;
				int num;
				if (state != 2)
				{
					if (state == 1)
					{
						goto IL_0116;
					}
					if (!(_0024self__0024904.waitForRemoveRigid <= 0f) && _0024self__0024904.waitForRemoveRigid != _0024self__0024904.waitForDestroy)
					{
						num = (Yield(2, new WaitForSeconds(_0024self__0024904.waitForRemoveRigid)) ? 1 : 0);
						goto IL_012a;
					}
				}
				else
				{
					_0024_0024iterator_002430_0024903 = UnityRuntimeServices.GetEnumerator(_0024self__0024904.fragmentd.Find("fragments"));
					while (_0024_0024iterator_002430_0024903.MoveNext())
					{
						object obj = _0024_0024iterator_002430_0024903.Current;
						if (!(obj is Transform))
						{
							obj = RuntimeServices.Coerce(obj, typeof(Transform));
						}
						_0024child_0024902 = (Transform)obj;
						UnityEngine.Object.Destroy((Rigidbody)_0024child_0024902.GetComponent(typeof(Rigidbody)));
						UnityRuntimeServices.Update(_0024_0024iterator_002430_0024903, _0024child_0024902);
					}
				}
				YieldDefault(1);
				goto IL_0116;
				IL_0116:
				num = 0;
				goto IL_012a;
				IL_012a:
				return (byte)num != 0;
			}
		}

		internal BreakableObject _0024self__0024905;

		public _0024removeRigids_0024901(BreakableObject self_)
		{
			_0024self__0024905 = self_;
		}

		public override IEnumerator<WaitForSeconds> GetEnumerator()
		{
			return new _0024(_0024self__0024905);
		}
	}

	[Serializable]
	internal sealed class _0024removeColliders_0024906 : GenericGenerator<WaitForSeconds>
	{
		[Serializable]
		internal sealed class _0024 : GenericGeneratorEnumerator<WaitForSeconds>, IEnumerator
		{
			internal Transform _0024child_0024907;

			internal IEnumerator _0024_0024iterator_002429_0024908;

			internal BreakableObject _0024self__0024909;

			public _0024(BreakableObject self_)
			{
				_0024self__0024909 = self_;
			}

			public override bool MoveNext()
			{
				int state = _state;
				int num;
				if (state != 2)
				{
					if (state == 1)
					{
						goto IL_00fb;
					}
					if (!(_0024self__0024909.waitForRemoveCollider <= 0f))
					{
						num = (Yield(2, new WaitForSeconds(_0024self__0024909.waitForRemoveCollider)) ? 1 : 0);
						goto IL_010f;
					}
				}
				else
				{
					_0024_0024iterator_002429_0024908 = UnityRuntimeServices.GetEnumerator(_0024self__0024909.fragmentd.Find("fragments"));
					while (_0024_0024iterator_002429_0024908.MoveNext())
					{
						object obj = _0024_0024iterator_002429_0024908.Current;
						if (!(obj is Transform))
						{
							obj = RuntimeServices.Coerce(obj, typeof(Transform));
						}
						_0024child_0024907 = (Transform)obj;
						UnityEngine.Object.Destroy((Collider)_0024child_0024907.GetComponent(typeof(Collider)));
						UnityRuntimeServices.Update(_0024_0024iterator_002429_0024908, _0024child_0024907);
					}
				}
				YieldDefault(1);
				goto IL_00fb;
				IL_00fb:
				num = 0;
				goto IL_010f;
				IL_010f:
				return (byte)num != 0;
			}
		}

		internal BreakableObject _0024self__0024910;

		public _0024removeColliders_0024906(BreakableObject self_)
		{
			_0024self__0024910 = self_;
		}

		public override IEnumerator<WaitForSeconds> GetEnumerator()
		{
			return new _0024(_0024self__0024910);
		}
	}

	public Transform fragments;

	public float waitForRemoveCollider;

	public float waitForRemoveRigid;

	public float waitForDestroy;

	public float explosiveForce;

	public PhysicMaterial physicMat;

	public float durability;

	public ParticleSystem breakParticles;

	public bool mouseClickDestroy;

	private Transform fragmentd;

	private bool broken;

	public BreakableObject()
	{
		waitForRemoveCollider = 1f;
		waitForRemoveRigid = 10f;
		waitForDestroy = 2f;
		explosiveForce = 350f;
		durability = 5f;
	}

	public virtual void Start()
	{
		Material material = base.transform.Find("object").GetChild(0).GetComponent<Renderer>()
			.material;
	}

	public virtual void OnCollisionEnter(Collision collision)
	{
		if (!(collision.relativeVelocity.magnitude <= durability))
		{
			triggerBreak();
		}
	}

	public virtual void OnMouseDown()
	{
		if (mouseClickDestroy)
		{
			triggerBreak();
		}
	}

	public virtual void triggerBreak()
	{
		UnityEngine.Object.Destroy(base.transform.GetComponent<Collider>());
		if (base.transform.Find("object") != null)
		{
			UnityEngine.Object.Destroy(base.transform.Find("object").gameObject);
		}
		UnityEngine.Object.Destroy(base.transform.GetComponent<Collider>());
		StartCoroutine(breakObject());
	}

	public virtual IEnumerator breakObject()
	{
		return new _0024breakObject_0024893(this).GetEnumerator();
	}

	public virtual IEnumerator removeRigids()
	{
		return new _0024removeRigids_0024901(this).GetEnumerator();
	}

	public virtual IEnumerator removeColliders()
	{
		return new _0024removeColliders_0024906(this).GetEnumerator();
	}

	public virtual void Main()
	{
	}
}
