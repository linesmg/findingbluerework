using System;
using UnityEngine;
using UnityEngine.Serialization;

[Serializable]
public class waterEffect : MonoBehaviour
{
	[FormerlySerializedAs("waterEffect")]
	public UIButton waterEffectButton;

	public GameObject bottom;

	private Transform myTransform;

	public virtual void Awake()
	{
		myTransform = base.transform;
	}

	public virtual void Start()
	{
	}

	public virtual void Update()
	{
		if (!(myTransform.position.y >= bottom.transform.position.y))
		{
			waterEffectButton.Hide(false);
		}
	}

	public virtual void Main()
	{
	}
}
