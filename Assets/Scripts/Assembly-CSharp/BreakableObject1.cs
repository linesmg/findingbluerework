using System;
using System.Collections;
using System.Collections.Generic;
using Boo.Lang;
using Boo.Lang.Runtime;
using UnityEngine;
using UnityScript.Lang;

[Serializable]
public class BreakableObject1 : MonoBehaviour
{
	[Serializable]
	internal sealed class _0024breakObject_0024911 : GenericGenerator<WaitForSeconds>
	{
		[Serializable]
		internal sealed class _0024 : GenericGeneratorEnumerator<WaitForSeconds>, IEnumerator
		{
			internal ParticleSystem _0024ps_0024912;

			internal Transform _0024child_0024913;

			internal IEnumerator _0024_0024iterator_002431_0024914;

			internal Transform _0024child_0024915;

			internal IEnumerator _0024_0024iterator_002432_0024916;

			internal BreakableObject1 _0024self__0024917;

			public _0024(BreakableObject1 self_)
			{
				_0024self__0024917 = self_;
			}

			public override bool MoveNext()
			{
				int num;
				switch (_state)
				{
				default:
					if (!_0024self__0024917.broken)
					{
						_0024self__0024917.broken = true;
						if (_0024self__0024917.breakParticles != null)
						{
							_0024ps_0024912 = UnityEngine.Object.Instantiate(_0024self__0024917.breakParticles, _0024self__0024917.transform.position, _0024self__0024917.transform.rotation);
							UnityEngine.Object.Destroy(_0024ps_0024912.gameObject, _0024ps_0024912.duration);
						}
						_0024self__0024917.fragmentd = UnityEngine.Object.Instantiate(_0024self__0024917.fragments, _0024self__0024917.transform.position, _0024self__0024917.transform.rotation);
						_0024self__0024917.fragmentd.localScale = _0024self__0024917.transform.localScale;
						_0024_0024iterator_002431_0024914 = UnityRuntimeServices.GetEnumerator(_0024self__0024917.fragmentd.Find("fragments"));
						while (_0024_0024iterator_002431_0024914.MoveNext())
						{
							object obj = _0024_0024iterator_002431_0024914.Current;
							if (!(obj is Transform))
							{
								obj = RuntimeServices.Coerce(obj, typeof(Transform));
							}
							_0024child_0024913 = (Transform)obj;
							if (!_0024child_0024913.gameObject.transform.GetComponent<Rigidbody>())
							{
								_0024child_0024913.gameObject.AddComponent(typeof(Rigidbody));
								UnityRuntimeServices.Update(_0024_0024iterator_002431_0024914, _0024child_0024913);
							}
							if (_0024self__0024917.physicMat != null)
							{
								_0024child_0024913.gameObject.GetComponent<Collider>().material = _0024self__0024917.physicMat;
								UnityRuntimeServices.Update(_0024_0024iterator_002431_0024914, _0024child_0024913);
							}
							_0024child_0024913.GetComponent<Rigidbody>().AddForce(UnityEngine.Random.Range(0f - _0024self__0024917.explosiveForce, _0024self__0024917.explosiveForce), UnityEngine.Random.Range(0f - _0024self__0024917.explosiveForce, _0024self__0024917.explosiveForce), UnityEngine.Random.Range(0f - _0024self__0024917.explosiveForce, _0024self__0024917.explosiveForce));
							UnityRuntimeServices.Update(_0024_0024iterator_002431_0024914, _0024child_0024913);
							_0024child_0024913.GetComponent<Rigidbody>().AddTorque(UnityEngine.Random.Range(0f - _0024self__0024917.explosiveForce, _0024self__0024917.explosiveForce), UnityEngine.Random.Range(0f - _0024self__0024917.explosiveForce, _0024self__0024917.explosiveForce), UnityEngine.Random.Range(0f - _0024self__0024917.explosiveForce, _0024self__0024917.explosiveForce));
							UnityRuntimeServices.Update(_0024_0024iterator_002431_0024914, _0024child_0024913);
						}
						UnityEngine.Object.Destroy(_0024self__0024917.GetComponent<Rigidbody>());
						UnityEngine.Object.Destroy(_0024self__0024917.GetComponent<Collider>());
						_0024_0024iterator_002432_0024916 = UnityRuntimeServices.GetEnumerator(_0024self__0024917.fragmentd.Find("fragments"));
						while (_0024_0024iterator_002432_0024916.MoveNext())
						{
							object obj2 = _0024_0024iterator_002432_0024916.Current;
							if (!(obj2 is Transform))
							{
								obj2 = RuntimeServices.Coerce(obj2, typeof(Transform));
							}
							_0024child_0024915 = (Transform)obj2;
						}
						if (_0024self__0024917.transform.Find("particles") != null)
						{
							_0024self__0024917.transform.Find("particles").GetComponent<ParticleEmitter>().emit = false;
						}
						_0024self__0024917.StartCoroutine(_0024self__0024917.removeColliders());
						_0024self__0024917.StartCoroutine(_0024self__0024917.removeRigids());
						if (!(_0024self__0024917.waitForDestroy <= 0f))
						{
							num = (Yield(2, new WaitForSeconds(_0024self__0024917.waitForDestroy)) ? 1 : 0);
							break;
						}
						if (!(_0024self__0024917.waitForDestroy > 0f))
						{
							num = (Yield(3, new WaitForSeconds(1f)) ? 1 : 0);
							break;
						}
					}
					goto IL_04c3;
				case 2:
					UnityEngine.Object.Destroy(_0024self__0024917.fragmentd.gameObject);
					UnityEngine.Object.Destroy(_0024self__0024917.transform.gameObject);
					goto IL_04c3;
				case 3:
					UnityEngine.Object.Destroy(_0024self__0024917.transform.gameObject);
					goto IL_04c3;
				case 1:
					{
						num = 0;
						break;
					}
					IL_04c3:
					YieldDefault(1);
					goto case 1;
				}
				return (byte)num != 0;
			}
		}

		internal BreakableObject1 _0024self__0024918;

		public _0024breakObject_0024911(BreakableObject1 self_)
		{
			_0024self__0024918 = self_;
		}

		public override IEnumerator<WaitForSeconds> GetEnumerator()
		{
			return new _0024(_0024self__0024918);
		}
	}

	[Serializable]
	internal sealed class _0024removeRigids_0024919 : GenericGenerator<WaitForSeconds>
	{
		[Serializable]
		internal sealed class _0024 : GenericGeneratorEnumerator<WaitForSeconds>, IEnumerator
		{
			internal Transform _0024child_0024920;

			internal IEnumerator _0024_0024iterator_002434_0024921;

			internal BreakableObject1 _0024self__0024922;

			public _0024(BreakableObject1 self_)
			{
				_0024self__0024922 = self_;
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
					if (!(_0024self__0024922.waitForRemoveRigid <= 0f) && _0024self__0024922.waitForRemoveRigid != _0024self__0024922.waitForDestroy)
					{
						num = (Yield(2, new WaitForSeconds(_0024self__0024922.waitForRemoveRigid)) ? 1 : 0);
						goto IL_012a;
					}
				}
				else
				{
					_0024_0024iterator_002434_0024921 = UnityRuntimeServices.GetEnumerator(_0024self__0024922.fragmentd.Find("fragments"));
					while (_0024_0024iterator_002434_0024921.MoveNext())
					{
						object obj = _0024_0024iterator_002434_0024921.Current;
						if (!(obj is Transform))
						{
							obj = RuntimeServices.Coerce(obj, typeof(Transform));
						}
						_0024child_0024920 = (Transform)obj;
						UnityEngine.Object.Destroy((Rigidbody)_0024child_0024920.GetComponent(typeof(Rigidbody)));
						UnityRuntimeServices.Update(_0024_0024iterator_002434_0024921, _0024child_0024920);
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

		internal BreakableObject1 _0024self__0024923;

		public _0024removeRigids_0024919(BreakableObject1 self_)
		{
			_0024self__0024923 = self_;
		}

		public override IEnumerator<WaitForSeconds> GetEnumerator()
		{
			return new _0024(_0024self__0024923);
		}
	}

	[Serializable]
	internal sealed class _0024removeColliders_0024924 : GenericGenerator<WaitForSeconds>
	{
		[Serializable]
		internal sealed class _0024 : GenericGeneratorEnumerator<WaitForSeconds>, IEnumerator
		{
			internal Transform _0024child_0024925;

			internal IEnumerator _0024_0024iterator_002433_0024926;

			internal BreakableObject1 _0024self__0024927;

			public _0024(BreakableObject1 self_)
			{
				_0024self__0024927 = self_;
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
					if (!(_0024self__0024927.waitForRemoveCollider <= 0f))
					{
						num = (Yield(2, new WaitForSeconds(_0024self__0024927.waitForRemoveCollider)) ? 1 : 0);
						goto IL_010f;
					}
				}
				else
				{
					_0024_0024iterator_002433_0024926 = UnityRuntimeServices.GetEnumerator(_0024self__0024927.fragmentd.Find("fragments"));
					while (_0024_0024iterator_002433_0024926.MoveNext())
					{
						object obj = _0024_0024iterator_002433_0024926.Current;
						if (!(obj is Transform))
						{
							obj = RuntimeServices.Coerce(obj, typeof(Transform));
						}
						_0024child_0024925 = (Transform)obj;
						UnityEngine.Object.Destroy((Collider)_0024child_0024925.GetComponent(typeof(Collider)));
						UnityRuntimeServices.Update(_0024_0024iterator_002433_0024926, _0024child_0024925);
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

		internal BreakableObject1 _0024self__0024928;

		public _0024removeColliders_0024924(BreakableObject1 self_)
		{
			_0024self__0024928 = self_;
		}

		public override IEnumerator<WaitForSeconds> GetEnumerator()
		{
			return new _0024(_0024self__0024928);
		}
	}

	public float hitPoints;

	public GameObject Replacement;

	public GameObject GOPos;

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

	public BreakableObject1()
	{
		hitPoints = 300f;
		waitForRemoveCollider = 1f;
		waitForRemoveRigid = 10f;
		waitForDestroy = 2f;
		explosiveForce = 350f;
		durability = 5f;
	}

		public virtual void Start()
	{
		Transform obj = base.transform.Find("object");
		if (obj != null && obj.childCount > 0)
		{
			Renderer r = obj.GetChild(0).GetComponent<Renderer>();
			if (r != null) { Material material = r.material; }
		}
	}



	public virtual void ApplyDamage(float damage)
	{
		if (hitPoints > 0f)
		{
			hitPoints -= damage;
			if (!(hitPoints > 0f))
			{
				triggerBreak();
				Replace();
			}
		}
	}

	public virtual void Replace()
	{
		if ((bool)Replacement)
		{
			GameObject gameObject = UnityEngine.Object.Instantiate(Replacement, GOPos.transform.position, Quaternion.identity);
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
		return new _0024breakObject_0024911(this).GetEnumerator();
	}

	public virtual IEnumerator removeRigids()
	{
		return new _0024removeRigids_0024919(this).GetEnumerator();
	}

	public virtual IEnumerator removeColliders()
	{
		return new _0024removeColliders_0024924(this).GetEnumerator();
	}

	public virtual void Main()
	{
	}
}
