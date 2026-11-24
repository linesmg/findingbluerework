using System;
using System.Collections;
using System.Collections.Generic;
using Boo.Lang;
using UnityEngine;
using UnityScript.Lang;

[Serializable]
[RequireComponent(typeof(AudioSource))]
public class FootStepsRigidbody : MonoBehaviour
{
	[Serializable]
	internal sealed class _0024WalkOnConcrete_0024393 : GenericGenerator<WaitForSeconds>
	{
		[Serializable]
		internal sealed class _0024 : GenericGeneratorEnumerator<WaitForSeconds>, IEnumerator
		{
			internal FootStepsRigidbody _0024self__0024394;

			public _0024(FootStepsRigidbody self_)
			{
				_0024self__0024394 = self_;
			}

			public override bool MoveNext()
			{
				int state = _state;
				int num;
				if (state != 2)
				{
					if (state == 1)
					{
						goto IL_00d1;
					}
					if (_0024self__0024394.stScript.soundOn == 0)
					{
						_0024self__0024394.step = false;
						_0024self__0024394.GetComponent<AudioSource>().clip = _0024self__0024394.concrete[UnityEngine.Random.Range(0, Extensions.get_length((System.Array)_0024self__0024394.concrete))];
						_0024self__0024394.GetComponent<AudioSource>().volume = 0.1f;
						_0024self__0024394.GetComponent<AudioSource>().Play();
						num = (Yield(2, new WaitForSeconds(_0024self__0024394.audioStepLengthWalk)) ? 1 : 0);
						goto IL_00e5;
					}
				}
				else
				{
					_0024self__0024394.step = true;
				}
				YieldDefault(1);
				goto IL_00d1;
				IL_00d1:
				num = 0;
				goto IL_00e5;
				IL_00e5:
				return (byte)num != 0;
			}
		}

		internal FootStepsRigidbody _0024self__0024395;

		public _0024WalkOnConcrete_0024393(FootStepsRigidbody self_)
		{
			_0024self__0024395 = self_;
		}

		public override IEnumerator<WaitForSeconds> GetEnumerator()
		{
			return new _0024(_0024self__0024395);
		}
	}

	[Serializable]
	internal sealed class _0024RunOnConcrete_0024396 : GenericGenerator<WaitForSeconds>
	{
		[Serializable]
		internal sealed class _0024 : GenericGeneratorEnumerator<WaitForSeconds>, IEnumerator
		{
			internal FootStepsRigidbody _0024self__0024397;

			public _0024(FootStepsRigidbody self_)
			{
				_0024self__0024397 = self_;
			}

			public override bool MoveNext()
			{
				int state = _state;
				int num;
				if (state != 2)
				{
					if (state == 1)
					{
						goto IL_00d1;
					}
					if (_0024self__0024397.stScript.soundOn == 0)
					{
						_0024self__0024397.step = false;
						_0024self__0024397.GetComponent<AudioSource>().clip = _0024self__0024397.concrete[UnityEngine.Random.Range(0, Extensions.get_length((System.Array)_0024self__0024397.concrete))];
						_0024self__0024397.GetComponent<AudioSource>().volume = 0.3f;
						_0024self__0024397.GetComponent<AudioSource>().Play();
						num = (Yield(2, new WaitForSeconds(_0024self__0024397.audioStepLengthRun)) ? 1 : 0);
						goto IL_00e5;
					}
				}
				else
				{
					_0024self__0024397.step = true;
				}
				YieldDefault(1);
				goto IL_00d1;
				IL_00d1:
				num = 0;
				goto IL_00e5;
				IL_00e5:
				return (byte)num != 0;
			}
		}

		internal FootStepsRigidbody _0024self__0024398;

		public _0024RunOnConcrete_0024396(FootStepsRigidbody self_)
		{
			_0024self__0024398 = self_;
		}

		public override IEnumerator<WaitForSeconds> GetEnumerator()
		{
			return new _0024(_0024self__0024398);
		}
	}

	[Serializable]
	internal sealed class _0024WalkOnWood_0024399 : GenericGenerator<WaitForSeconds>
	{
		[Serializable]
		internal sealed class _0024 : GenericGeneratorEnumerator<WaitForSeconds>, IEnumerator
		{
			internal FootStepsRigidbody _0024self__0024400;

			public _0024(FootStepsRigidbody self_)
			{
				_0024self__0024400 = self_;
			}

			public override bool MoveNext()
			{
				int state = _state;
				int num;
				if (state != 2)
				{
					if (state == 1)
					{
						goto IL_00d1;
					}
					if (_0024self__0024400.stScript.soundOn == 0)
					{
						_0024self__0024400.step = false;
						_0024self__0024400.GetComponent<AudioSource>().clip = _0024self__0024400.wood[UnityEngine.Random.Range(0, Extensions.get_length((System.Array)_0024self__0024400.wood))];
						_0024self__0024400.GetComponent<AudioSource>().volume = 0.1f;
						_0024self__0024400.GetComponent<AudioSource>().Play();
						num = (Yield(2, new WaitForSeconds(_0024self__0024400.audioStepLengthWalk)) ? 1 : 0);
						goto IL_00e5;
					}
				}
				else
				{
					_0024self__0024400.step = true;
				}
				YieldDefault(1);
				goto IL_00d1;
				IL_00d1:
				num = 0;
				goto IL_00e5;
				IL_00e5:
				return (byte)num != 0;
			}
		}

		internal FootStepsRigidbody _0024self__0024401;

		public _0024WalkOnWood_0024399(FootStepsRigidbody self_)
		{
			_0024self__0024401 = self_;
		}

		public override IEnumerator<WaitForSeconds> GetEnumerator()
		{
			return new _0024(_0024self__0024401);
		}
	}

	[Serializable]
	internal sealed class _0024RunOnWood_0024402 : GenericGenerator<WaitForSeconds>
	{
		[Serializable]
		internal sealed class _0024 : GenericGeneratorEnumerator<WaitForSeconds>, IEnumerator
		{
			internal FootStepsRigidbody _0024self__0024403;

			public _0024(FootStepsRigidbody self_)
			{
				_0024self__0024403 = self_;
			}

			public override bool MoveNext()
			{
				int state = _state;
				int num;
				if (state != 2)
				{
					if (state == 1)
					{
						goto IL_00d1;
					}
					if (_0024self__0024403.stScript.soundOn == 0)
					{
						_0024self__0024403.step = false;
						_0024self__0024403.GetComponent<AudioSource>().clip = _0024self__0024403.wood[UnityEngine.Random.Range(0, Extensions.get_length((System.Array)_0024self__0024403.wood))];
						_0024self__0024403.GetComponent<AudioSource>().volume = 0.3f;
						_0024self__0024403.GetComponent<AudioSource>().Play();
						num = (Yield(2, new WaitForSeconds(_0024self__0024403.audioStepLengthRun)) ? 1 : 0);
						goto IL_00e5;
					}
				}
				else
				{
					_0024self__0024403.step = true;
				}
				YieldDefault(1);
				goto IL_00d1;
				IL_00d1:
				num = 0;
				goto IL_00e5;
				IL_00e5:
				return (byte)num != 0;
			}
		}

		internal FootStepsRigidbody _0024self__0024404;

		public _0024RunOnWood_0024402(FootStepsRigidbody self_)
		{
			_0024self__0024404 = self_;
		}

		public override IEnumerator<WaitForSeconds> GetEnumerator()
		{
			return new _0024(_0024self__0024404);
		}
	}

	[Serializable]
	internal sealed class _0024WalkOnDirt_0024405 : GenericGenerator<WaitForSeconds>
	{
		[Serializable]
		internal sealed class _0024 : GenericGeneratorEnumerator<WaitForSeconds>, IEnumerator
		{
			internal FootStepsRigidbody _0024self__0024406;

			public _0024(FootStepsRigidbody self_)
			{
				_0024self__0024406 = self_;
			}

			public override bool MoveNext()
			{
				int state = _state;
				int num;
				if (state != 2)
				{
					if (state == 1)
					{
						goto IL_00d1;
					}
					if (_0024self__0024406.stScript.soundOn == 0)
					{
						_0024self__0024406.step = false;
						_0024self__0024406.GetComponent<AudioSource>().clip = _0024self__0024406.dirt[UnityEngine.Random.Range(0, Extensions.get_length((System.Array)_0024self__0024406.dirt))];
						_0024self__0024406.GetComponent<AudioSource>().volume = 0.1f;
						_0024self__0024406.GetComponent<AudioSource>().Play();
						num = (Yield(2, new WaitForSeconds(_0024self__0024406.audioStepLengthWalk)) ? 1 : 0);
						goto IL_00e5;
					}
				}
				else
				{
					_0024self__0024406.step = true;
				}
				YieldDefault(1);
				goto IL_00d1;
				IL_00d1:
				num = 0;
				goto IL_00e5;
				IL_00e5:
				return (byte)num != 0;
			}
		}

		internal FootStepsRigidbody _0024self__0024407;

		public _0024WalkOnDirt_0024405(FootStepsRigidbody self_)
		{
			_0024self__0024407 = self_;
		}

		public override IEnumerator<WaitForSeconds> GetEnumerator()
		{
			return new _0024(_0024self__0024407);
		}
	}

	[Serializable]
	internal sealed class _0024RunOnDirt_0024408 : GenericGenerator<WaitForSeconds>
	{
		[Serializable]
		internal sealed class _0024 : GenericGeneratorEnumerator<WaitForSeconds>, IEnumerator
		{
			internal FootStepsRigidbody _0024self__0024409;

			public _0024(FootStepsRigidbody self_)
			{
				_0024self__0024409 = self_;
			}

			public override bool MoveNext()
			{
				int state = _state;
				int num;
				if (state != 2)
				{
					if (state == 1)
					{
						goto IL_00d1;
					}
					if (_0024self__0024409.stScript.soundOn == 0)
					{
						_0024self__0024409.step = false;
						_0024self__0024409.GetComponent<AudioSource>().clip = _0024self__0024409.dirt[UnityEngine.Random.Range(0, Extensions.get_length((System.Array)_0024self__0024409.dirt))];
						_0024self__0024409.GetComponent<AudioSource>().volume = 0.3f;
						_0024self__0024409.GetComponent<AudioSource>().Play();
						num = (Yield(2, new WaitForSeconds(_0024self__0024409.audioStepLengthRun)) ? 1 : 0);
						goto IL_00e5;
					}
				}
				else
				{
					_0024self__0024409.step = true;
				}
				YieldDefault(1);
				goto IL_00d1;
				IL_00d1:
				num = 0;
				goto IL_00e5;
				IL_00e5:
				return (byte)num != 0;
			}
		}

		internal FootStepsRigidbody _0024self__0024410;

		public _0024RunOnDirt_0024408(FootStepsRigidbody self_)
		{
			_0024self__0024410 = self_;
		}

		public override IEnumerator<WaitForSeconds> GetEnumerator()
		{
			return new _0024(_0024self__0024410);
		}
	}

	[Serializable]
	internal sealed class _0024WalkOnMetal_0024411 : GenericGenerator<WaitForSeconds>
	{
		[Serializable]
		internal sealed class _0024 : GenericGeneratorEnumerator<WaitForSeconds>, IEnumerator
		{
			internal FootStepsRigidbody _0024self__0024412;

			public _0024(FootStepsRigidbody self_)
			{
				_0024self__0024412 = self_;
			}

			public override bool MoveNext()
			{
				int state = _state;
				int num;
				if (state != 2)
				{
					if (state == 1)
					{
						goto IL_00d1;
					}
					if (_0024self__0024412.stScript.soundOn == 0)
					{
						_0024self__0024412.step = false;
						_0024self__0024412.GetComponent<AudioSource>().clip = _0024self__0024412.metal[UnityEngine.Random.Range(0, Extensions.get_length((System.Array)_0024self__0024412.metal))];
						_0024self__0024412.GetComponent<AudioSource>().volume = 0.1f;
						_0024self__0024412.GetComponent<AudioSource>().Play();
						num = (Yield(2, new WaitForSeconds(_0024self__0024412.audioStepLengthWalk)) ? 1 : 0);
						goto IL_00e5;
					}
				}
				else
				{
					_0024self__0024412.step = true;
				}
				YieldDefault(1);
				goto IL_00d1;
				IL_00d1:
				num = 0;
				goto IL_00e5;
				IL_00e5:
				return (byte)num != 0;
			}
		}

		internal FootStepsRigidbody _0024self__0024413;

		public _0024WalkOnMetal_0024411(FootStepsRigidbody self_)
		{
			_0024self__0024413 = self_;
		}

		public override IEnumerator<WaitForSeconds> GetEnumerator()
		{
			return new _0024(_0024self__0024413);
		}
	}

	[Serializable]
	internal sealed class _0024RunOnMetal_0024414 : GenericGenerator<WaitForSeconds>
	{
		[Serializable]
		internal sealed class _0024 : GenericGeneratorEnumerator<WaitForSeconds>, IEnumerator
		{
			internal FootStepsRigidbody _0024self__0024415;

			public _0024(FootStepsRigidbody self_)
			{
				_0024self__0024415 = self_;
			}

			public override bool MoveNext()
			{
				int state = _state;
				int num;
				if (state != 2)
				{
					if (state == 1)
					{
						goto IL_00d1;
					}
					if (_0024self__0024415.stScript.soundOn == 0)
					{
						_0024self__0024415.step = false;
						_0024self__0024415.GetComponent<AudioSource>().clip = _0024self__0024415.metal[UnityEngine.Random.Range(0, Extensions.get_length((System.Array)_0024self__0024415.metal))];
						_0024self__0024415.GetComponent<AudioSource>().volume = 0.3f;
						_0024self__0024415.GetComponent<AudioSource>().Play();
						num = (Yield(2, new WaitForSeconds(_0024self__0024415.audioStepLengthRun)) ? 1 : 0);
						goto IL_00e5;
					}
				}
				else
				{
					_0024self__0024415.step = true;
				}
				YieldDefault(1);
				goto IL_00d1;
				IL_00d1:
				num = 0;
				goto IL_00e5;
				IL_00e5:
				return (byte)num != 0;
			}
		}

		internal FootStepsRigidbody _0024self__0024416;

		public _0024RunOnMetal_0024414(FootStepsRigidbody self_)
		{
			_0024self__0024416 = self_;
		}

		public override IEnumerator<WaitForSeconds> GetEnumerator()
		{
			return new _0024(_0024self__0024416);
		}
	}

	public AudioClip[] concrete;

	public AudioClip[] wood;

	public AudioClip[] dirt;

	public AudioClip[] metal;

	private bool step;

	public float audioStepLengthWalk;

	public float audioStepLengthRun;

	public float walkSpeed;

	public float runSpeed;

	public SaveTool stScript;

	public FootStepsRigidbody()
	{
		step = true;
		audioStepLengthWalk = 0.45f;
		audioStepLengthRun = 0.25f;
		walkSpeed = 8f;
		runSpeed = 12f;
	}

	public virtual void Awake()
	{
		stScript = (SaveTool)GameObject.Find("SaveTool").GetComponent("SaveTool");
	}

	public virtual void OnCollisionStay(Collision col)
	{
		if (!step)
		{
			return;
		}
		bool flag = false;
		ContactPoint[] contacts = col.contacts;
		foreach (ContactPoint contactPoint in contacts)
		{
			if (contactPoint.normal.y > 0.5f)
			{
				flag = true;
				break;
			}
		}
		Vector3 velocity = GetComponent<Rigidbody>().velocity;
		velocity.y = 0f;
		if (flag && IsMoveInputHeld() && !(velocity.magnitude < 1f))
		{
			RigidController rigidController = (RigidController)GetComponent(typeof(RigidController));
			bool flag2 = rigidController != null && rigidController.ttp != null && rigidController.ttp.btactiveR;
			switch (col.gameObject.tag)
			{
			case "Concrete":
			case "Untagged":
				StartCoroutine((!flag2) ? WalkOnConcrete() : RunOnConcrete());
				break;
			case "Wood":
				StartCoroutine((!flag2) ? WalkOnWood() : RunOnWood());
				break;
			case "Dirt":
				StartCoroutine((!flag2) ? WalkOnDirt() : RunOnDirt());
				break;
			case "Metal":
				StartCoroutine((!flag2) ? WalkOnMetal() : RunOnMetal());
				break;
			}
		}
	}

	private static bool IsMoveInputHeld()
	{
		VCAnalogJoystickBase instance = VCAnalogJoystickBase.GetInstance("ezstick");
		if (instance != null && (instance.AxisX != 0f || instance.AxisY != 0f))
		{
			return true;
		}
		return Mathf.Abs(Input.GetAxisRaw("Horizontal")) > 0.1f || Mathf.Abs(Input.GetAxisRaw("Vertical")) > 0.1f;
	}

	public virtual IEnumerator WalkOnConcrete()
	{
		return new _0024WalkOnConcrete_0024393(this).GetEnumerator();
	}

	public virtual IEnumerator RunOnConcrete()
	{
		return new _0024RunOnConcrete_0024396(this).GetEnumerator();
	}

	public virtual IEnumerator WalkOnWood()
	{
		return new _0024WalkOnWood_0024399(this).GetEnumerator();
	}

	public virtual IEnumerator RunOnWood()
	{
		return new _0024RunOnWood_0024402(this).GetEnumerator();
	}

	public virtual IEnumerator WalkOnDirt()
	{
		return new _0024WalkOnDirt_0024405(this).GetEnumerator();
	}

	public virtual IEnumerator RunOnDirt()
	{
		return new _0024RunOnDirt_0024408(this).GetEnumerator();
	}

	public virtual IEnumerator WalkOnMetal()
	{
		return new _0024WalkOnMetal_0024411(this).GetEnumerator();
	}

	public virtual IEnumerator RunOnMetal()
	{
		return new _0024RunOnMetal_0024414(this).GetEnumerator();
	}

	public virtual void Main()
	{
	}
}
