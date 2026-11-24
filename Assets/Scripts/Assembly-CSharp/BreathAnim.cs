using System;
using UnityEngine;

[Serializable]
public class BreathAnim : MonoBehaviour
{
	public string anim;

	public BreathAnim()
	{
		anim = "DrawUnsil";
	}

	public virtual void Update()
	{
		if (!Input.GetButton("Fire2"))
		{
			GetComponent<Animation>().Play(anim);
		}
		else
		{
			GetComponent<Animation>().CrossFade("IdleBreath");
		}
	}

	public virtual void Main()
	{
	}
}
