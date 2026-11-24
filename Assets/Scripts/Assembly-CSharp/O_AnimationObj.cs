using System;
using System.Collections.Generic;
using UnityEngine;

[Serializable]
public class O_AnimationObj
{
	[Serializable]
	public class AnimationMovementObjs
	{
		public enum PlayModes
		{
			Play = 0,
			CrossFade = 1,
			Blend = 2,
			CrossFadeQueued = 3,
			PlayQueued = 4
		}

		public string name;

		public Vector2 minMaxSpeed;

		public bool speedEffect;

		public Animation animationComp;

		public AnimationClip clip;

		public PlayModes playMode = PlayModes.Blend;

		public float blendSpeed = 0.1f;

		public void Init()
		{
			animationComp.AddClip(clip, clip.name);
		}

		public void Play()
		{
			if (playMode == PlayModes.Play)
			{
				animationComp.Play(clip.name);
			}
			if (playMode == PlayModes.CrossFade)
			{
				animationComp.CrossFade(clip.name, blendSpeed);
			}
			if (playMode == PlayModes.Blend)
			{
				animationComp.Blend(clip.name, blendSpeed);
			}
			if (playMode == PlayModes.CrossFadeQueued)
			{
				animationComp.CrossFadeQueued(clip.name, blendSpeed);
			}
			if (playMode == PlayModes.PlayQueued)
			{
				animationComp.PlayQueued(clip.name);
			}
		}

		public void ChangeSpeed(float speed)
		{
			animationComp[clip.name].speed = speed;
		}
	}

	[Serializable]
	public class AnimationBasedOnName
	{
		public enum PlayModes
		{
			Play = 0,
			CrossFade = 1,
			Blend = 2,
			CrossFadeQueued = 3,
			PlayQueued = 4
		}

		public string name;

		public float speed = 1f;

		public Animation animationComp;

		public AnimationClip clip;

		public PlayModes playMode = PlayModes.Blend;

		public float blendSpeed = 0.1f;

		public void Init()
		{
			animationComp.AddClip(clip, clip.name);
			animationComp[clip.name].speed = speed;
		}

		public void Play()
		{
			if (playMode == PlayModes.Play)
			{
				animationComp.Play(clip.name);
			}
			if (playMode == PlayModes.CrossFade)
			{
				animationComp.CrossFade(clip.name, blendSpeed);
			}
			if (playMode == PlayModes.Blend)
			{
				animationComp.Blend(clip.name, blendSpeed);
			}
			if (playMode == PlayModes.CrossFadeQueued)
			{
				animationComp.CrossFadeQueued(clip.name, blendSpeed);
			}
			if (playMode == PlayModes.PlayQueued)
			{
				animationComp.PlayQueued(clip.name);
			}
		}
	}

	public List<AnimationMovementObjs> animationsBasedOnMovement;

	public List<AnimationBasedOnName> animationsBasedOnName;

	private int i;

	public void Init()
	{
		for (i = 0; i < animationsBasedOnMovement.Count; i++)
		{
			animationsBasedOnMovement[i].Init();
		}
		for (i = 0; i < animationsBasedOnName.Count; i++)
		{
			animationsBasedOnName[i].Init();
		}
	}

	public void InputSpeed(float speed)
	{
		for (i = 0; i < animationsBasedOnMovement.Count; i++)
		{
			if (animationsBasedOnMovement[i].speedEffect)
			{
				animationsBasedOnMovement[i].ChangeSpeed(speed);
			}
			if (animationsBasedOnMovement[i].minMaxSpeed.x < speed && animationsBasedOnMovement[i].minMaxSpeed.y >= speed)
			{
				animationsBasedOnMovement[i].Play();
			}
		}
		if (speed == 0f)
		{
			InputName("Idle");
		}
	}

	public float InputName(string namedEvent)
	{
		for (i = 0; i < animationsBasedOnName.Count; i++)
		{
			if (animationsBasedOnName[i].name == namedEvent)
			{
				animationsBasedOnName[i].Play();
				return animationsBasedOnName[i].clip.length;
			}
		}
		return 0f;
	}

	public void Enable()
	{
		FPS_Events.OnInputSpeed += InputSpeed;
	}

	public void Disable()
	{
		FPS_Events.OnInputSpeed -= InputSpeed;
	}
}
