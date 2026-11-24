using System;
using System.Collections;
using System.Collections.Generic;
using Boo.Lang;
using UnityEngine;
using UnityScript.Lang;

[Serializable]
[RequireComponent(typeof(AudioSource))]
public class Foot_Steps : MonoBehaviour
{
	[Serializable]
	internal sealed class _0024WalkOnConcrete_0024860 : GenericGenerator<WaitForSeconds>
	{
		[Serializable]
		internal sealed class _0024 : GenericGeneratorEnumerator<WaitForSeconds>, IEnumerator
		{
			internal Foot_Steps _0024self__0024861;

			public _0024(Foot_Steps self_)
			{
				_0024self__0024861 = self_;
			}

			public override bool MoveNext()
			{
				int state = _state;
				int num;
				if (state != 2)
				{
					if (state != 1)
					{
						_0024self__0024861.step = false;
						_0024self__0024861.GetComponent<AudioSource>().clip = _0024self__0024861.concrete[UnityEngine.Random.Range(0, Extensions.get_length((System.Array)_0024self__0024861.concrete))];
						_0024self__0024861.GetComponent<AudioSource>().volume = 0.1f;
						_0024self__0024861.GetComponent<AudioSource>().Play();
						num = (Yield(2, new WaitForSeconds(_0024self__0024861.audioStepLengthWalk)) ? 1 : 0);
						goto IL_00c6;
					}
				}
				else
				{
					_0024self__0024861.step = true;
					YieldDefault(1);
				}
				num = 0;
				goto IL_00c6;
				IL_00c6:
				return (byte)num != 0;
			}
		}

		internal Foot_Steps _0024self__0024862;

		public _0024WalkOnConcrete_0024860(Foot_Steps self_)
		{
			_0024self__0024862 = self_;
		}

		public override IEnumerator<WaitForSeconds> GetEnumerator()
		{
			return new _0024(_0024self__0024862);
		}
	}

	[Serializable]
	internal sealed class _0024RunOnConcrete_0024863 : GenericGenerator<WaitForSeconds>
	{
		[Serializable]
		internal sealed class _0024 : GenericGeneratorEnumerator<WaitForSeconds>, IEnumerator
		{
			internal Foot_Steps _0024self__0024864;

			public _0024(Foot_Steps self_)
			{
				_0024self__0024864 = self_;
			}

			public override bool MoveNext()
			{
				int state = _state;
				int num;
				if (state != 2)
				{
					if (state != 1)
					{
						_0024self__0024864.step = false;
						_0024self__0024864.GetComponent<AudioSource>().clip = _0024self__0024864.concrete[UnityEngine.Random.Range(0, Extensions.get_length((System.Array)_0024self__0024864.concrete))];
						_0024self__0024864.GetComponent<AudioSource>().volume = 0.3f;
						_0024self__0024864.GetComponent<AudioSource>().Play();
						num = (Yield(2, new WaitForSeconds(_0024self__0024864.audioStepLengthRun)) ? 1 : 0);
						goto IL_00c6;
					}
				}
				else
				{
					_0024self__0024864.step = true;
					YieldDefault(1);
				}
				num = 0;
				goto IL_00c6;
				IL_00c6:
				return (byte)num != 0;
			}
		}

		internal Foot_Steps _0024self__0024865;

		public _0024RunOnConcrete_0024863(Foot_Steps self_)
		{
			_0024self__0024865 = self_;
		}

		public override IEnumerator<WaitForSeconds> GetEnumerator()
		{
			return new _0024(_0024self__0024865);
		}
	}

	[Serializable]
	internal sealed class _0024WalkOnWood_0024866 : GenericGenerator<WaitForSeconds>
	{
		[Serializable]
		internal sealed class _0024 : GenericGeneratorEnumerator<WaitForSeconds>, IEnumerator
		{
			internal Foot_Steps _0024self__0024867;

			public _0024(Foot_Steps self_)
			{
				_0024self__0024867 = self_;
			}

			public override bool MoveNext()
			{
				int state = _state;
				int num;
				if (state != 2)
				{
					if (state != 1)
					{
						_0024self__0024867.step = false;
						_0024self__0024867.GetComponent<AudioSource>().clip = _0024self__0024867.wood[UnityEngine.Random.Range(0, Extensions.get_length((System.Array)_0024self__0024867.wood))];
						_0024self__0024867.GetComponent<AudioSource>().volume = 0.1f;
						_0024self__0024867.GetComponent<AudioSource>().Play();
						num = (Yield(2, new WaitForSeconds(_0024self__0024867.audioStepLengthWalk)) ? 1 : 0);
						goto IL_00c6;
					}
				}
				else
				{
					_0024self__0024867.step = true;
					YieldDefault(1);
				}
				num = 0;
				goto IL_00c6;
				IL_00c6:
				return (byte)num != 0;
			}
		}

		internal Foot_Steps _0024self__0024868;

		public _0024WalkOnWood_0024866(Foot_Steps self_)
		{
			_0024self__0024868 = self_;
		}

		public override IEnumerator<WaitForSeconds> GetEnumerator()
		{
			return new _0024(_0024self__0024868);
		}
	}

	[Serializable]
	internal sealed class _0024RunOnWood_0024869 : GenericGenerator<WaitForSeconds>
	{
		[Serializable]
		internal sealed class _0024 : GenericGeneratorEnumerator<WaitForSeconds>, IEnumerator
		{
			internal Foot_Steps _0024self__0024870;

			public _0024(Foot_Steps self_)
			{
				_0024self__0024870 = self_;
			}

			public override bool MoveNext()
			{
				int state = _state;
				int num;
				if (state != 2)
				{
					if (state != 1)
					{
						_0024self__0024870.step = false;
						_0024self__0024870.GetComponent<AudioSource>().clip = _0024self__0024870.wood[UnityEngine.Random.Range(0, Extensions.get_length((System.Array)_0024self__0024870.wood))];
						_0024self__0024870.GetComponent<AudioSource>().volume = 0.3f;
						_0024self__0024870.GetComponent<AudioSource>().Play();
						num = (Yield(2, new WaitForSeconds(_0024self__0024870.audioStepLengthRun)) ? 1 : 0);
						goto IL_00c6;
					}
				}
				else
				{
					_0024self__0024870.step = true;
					YieldDefault(1);
				}
				num = 0;
				goto IL_00c6;
				IL_00c6:
				return (byte)num != 0;
			}
		}

		internal Foot_Steps _0024self__0024871;

		public _0024RunOnWood_0024869(Foot_Steps self_)
		{
			_0024self__0024871 = self_;
		}

		public override IEnumerator<WaitForSeconds> GetEnumerator()
		{
			return new _0024(_0024self__0024871);
		}
	}

	[Serializable]
	internal sealed class _0024WalkOnDirt_0024872 : GenericGenerator<WaitForSeconds>
	{
		[Serializable]
		internal sealed class _0024 : GenericGeneratorEnumerator<WaitForSeconds>, IEnumerator
		{
			internal Foot_Steps _0024self__0024873;

			public _0024(Foot_Steps self_)
			{
				_0024self__0024873 = self_;
			}

			public override bool MoveNext()
			{
				int state = _state;
				int num;
				if (state != 2)
				{
					if (state != 1)
					{
						_0024self__0024873.step = false;
						_0024self__0024873.GetComponent<AudioSource>().clip = _0024self__0024873.dirt[UnityEngine.Random.Range(0, Extensions.get_length((System.Array)_0024self__0024873.dirt))];
						_0024self__0024873.GetComponent<AudioSource>().volume = 0.1f;
						_0024self__0024873.GetComponent<AudioSource>().Play();
						num = (Yield(2, new WaitForSeconds(_0024self__0024873.audioStepLengthWalk)) ? 1 : 0);
						goto IL_00c6;
					}
				}
				else
				{
					_0024self__0024873.step = true;
					YieldDefault(1);
				}
				num = 0;
				goto IL_00c6;
				IL_00c6:
				return (byte)num != 0;
			}
		}

		internal Foot_Steps _0024self__0024874;

		public _0024WalkOnDirt_0024872(Foot_Steps self_)
		{
			_0024self__0024874 = self_;
		}

		public override IEnumerator<WaitForSeconds> GetEnumerator()
		{
			return new _0024(_0024self__0024874);
		}
	}

	[Serializable]
	internal sealed class _0024RunOnDirt_0024875 : GenericGenerator<WaitForSeconds>
	{
		[Serializable]
		internal sealed class _0024 : GenericGeneratorEnumerator<WaitForSeconds>, IEnumerator
		{
			internal Foot_Steps _0024self__0024876;

			public _0024(Foot_Steps self_)
			{
				_0024self__0024876 = self_;
			}

			public override bool MoveNext()
			{
				int state = _state;
				int num;
				if (state != 2)
				{
					if (state != 1)
					{
						_0024self__0024876.step = false;
						_0024self__0024876.GetComponent<AudioSource>().clip = _0024self__0024876.dirt[UnityEngine.Random.Range(0, Extensions.get_length((System.Array)_0024self__0024876.dirt))];
						_0024self__0024876.GetComponent<AudioSource>().volume = 0.3f;
						_0024self__0024876.GetComponent<AudioSource>().Play();
						num = (Yield(2, new WaitForSeconds(_0024self__0024876.audioStepLengthRun)) ? 1 : 0);
						goto IL_00c6;
					}
				}
				else
				{
					_0024self__0024876.step = true;
					YieldDefault(1);
				}
				num = 0;
				goto IL_00c6;
				IL_00c6:
				return (byte)num != 0;
			}
		}

		internal Foot_Steps _0024self__0024877;

		public _0024RunOnDirt_0024875(Foot_Steps self_)
		{
			_0024self__0024877 = self_;
		}

		public override IEnumerator<WaitForSeconds> GetEnumerator()
		{
			return new _0024(_0024self__0024877);
		}
	}

	[Serializable]
	internal sealed class _0024WalkOnMetal_0024878 : GenericGenerator<WaitForSeconds>
	{
		[Serializable]
		internal sealed class _0024 : GenericGeneratorEnumerator<WaitForSeconds>, IEnumerator
		{
			internal Foot_Steps _0024self__0024879;

			public _0024(Foot_Steps self_)
			{
				_0024self__0024879 = self_;
			}

			public override bool MoveNext()
			{
				int state = _state;
				int num;
				if (state != 2)
				{
					if (state != 1)
					{
						_0024self__0024879.step = false;
						_0024self__0024879.GetComponent<AudioSource>().clip = _0024self__0024879.metal[UnityEngine.Random.Range(0, Extensions.get_length((System.Array)_0024self__0024879.metal))];
						_0024self__0024879.GetComponent<AudioSource>().volume = 0.1f;
						_0024self__0024879.GetComponent<AudioSource>().Play();
						num = (Yield(2, new WaitForSeconds(_0024self__0024879.audioStepLengthWalk)) ? 1 : 0);
						goto IL_00c6;
					}
				}
				else
				{
					_0024self__0024879.step = true;
					YieldDefault(1);
				}
				num = 0;
				goto IL_00c6;
				IL_00c6:
				return (byte)num != 0;
			}
		}

		internal Foot_Steps _0024self__0024880;

		public _0024WalkOnMetal_0024878(Foot_Steps self_)
		{
			_0024self__0024880 = self_;
		}

		public override IEnumerator<WaitForSeconds> GetEnumerator()
		{
			return new _0024(_0024self__0024880);
		}
	}

	[Serializable]
	internal sealed class _0024RunOnMetal_0024881 : GenericGenerator<WaitForSeconds>
	{
		[Serializable]
		internal sealed class _0024 : GenericGeneratorEnumerator<WaitForSeconds>, IEnumerator
		{
			internal Foot_Steps _0024self__0024882;

			public _0024(Foot_Steps self_)
			{
				_0024self__0024882 = self_;
			}

			public override bool MoveNext()
			{
				int state = _state;
				int num;
				if (state != 2)
				{
					if (state != 1)
					{
						_0024self__0024882.step = false;
						_0024self__0024882.GetComponent<AudioSource>().clip = _0024self__0024882.metal[UnityEngine.Random.Range(0, Extensions.get_length((System.Array)_0024self__0024882.metal))];
						_0024self__0024882.GetComponent<AudioSource>().volume = 0.3f;
						_0024self__0024882.GetComponent<AudioSource>().Play();
						num = (Yield(2, new WaitForSeconds(_0024self__0024882.audioStepLengthRun)) ? 1 : 0);
						goto IL_00c6;
					}
				}
				else
				{
					_0024self__0024882.step = true;
					YieldDefault(1);
				}
				num = 0;
				goto IL_00c6;
				IL_00c6:
				return (byte)num != 0;
			}
		}

		internal Foot_Steps _0024self__0024883;

		public _0024RunOnMetal_0024881(Foot_Steps self_)
		{
			_0024self__0024883 = self_;
		}

		public override IEnumerator<WaitForSeconds> GetEnumerator()
		{
			return new _0024(_0024self__0024883);
		}
	}

	public AudioClip[] concrete;

	public AudioClip[] wood;

	public AudioClip[] dirt;

	public AudioClip[] metal;

	private bool step;

	public float audioStepLengthWalk;

	public float audioStepLengthRun;

	public Foot_Steps()
	{
		step = true;
		audioStepLengthWalk = 0.45f;
		audioStepLengthRun = 0.25f;
	}

	public virtual void OnControllerColliderHit(ControllerColliderHit hit)
	{
		CharacterController characterController = (CharacterController)GetComponent(typeof(CharacterController));
		if ((characterController.isGrounded && !(characterController.velocity.magnitude >= 7f) && !(characterController.velocity.magnitude <= 5f) && hit.gameObject.tag == "Concrete" && step) || (characterController.isGrounded && !(characterController.velocity.magnitude >= 7f) && !(characterController.velocity.magnitude <= 5f) && hit.gameObject.tag == "Untagged" && step))
		{
			StartCoroutine(WalkOnConcrete());
		}
		else if ((characterController.isGrounded && !(characterController.velocity.magnitude <= 8f) && hit.gameObject.tag == "Concrete" && step) || (characterController.isGrounded && !(characterController.velocity.magnitude <= 8f) && hit.gameObject.tag == "Untagged" && step))
		{
			StartCoroutine(RunOnConcrete());
		}
		else if (characterController.isGrounded && !(characterController.velocity.magnitude >= 7f) && !(characterController.velocity.magnitude <= 5f) && hit.gameObject.tag == "Wood" && step)
		{
			StartCoroutine(WalkOnWood());
		}
		else if (characterController.isGrounded && !(characterController.velocity.magnitude <= 8f) && hit.gameObject.tag == "Wood" && step)
		{
			StartCoroutine(RunOnWood());
		}
		else if (characterController.isGrounded && !(characterController.velocity.magnitude >= 7f) && !(characterController.velocity.magnitude <= 5f) && hit.gameObject.tag == "Dirt" && step)
		{
			StartCoroutine(WalkOnDirt());
		}
		else if (characterController.isGrounded && !(characterController.velocity.magnitude <= 8f) && hit.gameObject.tag == "Dirt" && step)
		{
			StartCoroutine(RunOnDirt());
		}
		else if (characterController.isGrounded && !(characterController.velocity.magnitude >= 7f) && !(characterController.velocity.magnitude <= 5f) && hit.gameObject.tag == "Metal" && step)
		{
			StartCoroutine(WalkOnMetal());
		}
		else if (characterController.isGrounded && !(characterController.velocity.magnitude <= 8f) && hit.gameObject.tag == "Metal" && step)
		{
			StartCoroutine(RunOnMetal());
		}
	}

	public virtual IEnumerator WalkOnConcrete()
	{
		return new _0024WalkOnConcrete_0024860(this).GetEnumerator();
	}

	public virtual IEnumerator RunOnConcrete()
	{
		return new _0024RunOnConcrete_0024863(this).GetEnumerator();
	}

	public virtual IEnumerator WalkOnWood()
	{
		return new _0024WalkOnWood_0024866(this).GetEnumerator();
	}

	public virtual IEnumerator RunOnWood()
	{
		return new _0024RunOnWood_0024869(this).GetEnumerator();
	}

	public virtual IEnumerator WalkOnDirt()
	{
		return new _0024WalkOnDirt_0024872(this).GetEnumerator();
	}

	public virtual IEnumerator RunOnDirt()
	{
		return new _0024RunOnDirt_0024875(this).GetEnumerator();
	}

	public virtual IEnumerator WalkOnMetal()
	{
		return new _0024WalkOnMetal_0024878(this).GetEnumerator();
	}

	public virtual IEnumerator RunOnMetal()
	{
		return new _0024RunOnMetal_0024881(this).GetEnumerator();
	}

	public virtual void Main()
	{
	}
}
