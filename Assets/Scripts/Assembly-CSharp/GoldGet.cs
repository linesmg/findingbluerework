using System;
using UnityEngine;

[Serializable]
public class GoldGet : MonoBehaviour
{
	public AudioClip sound;

	private SaveTool stScript;

	public EZButtoncs ttp;

	public int gold;

	public virtual void Awake()
	{
		ttp = (EZButtoncs)GameObject.Find("EZButtonController").GetComponent("EZButtoncs");
		stScript = (SaveTool)GameObject.Find("SaveTool").GetComponent("SaveTool");
	}

	public virtual void OnTriggerEnter(Collider other)
	{
		if (gold == 10)
		{
			ttp.getTen();
		}
		if (gold == 100)
		{
			ttp.getTenTen();
		}
		if (gold == 1000)
		{
			ttp.getTenTenTen();
		}
		if (gold == 10000)
		{
			ttp.getTenTenTenTen();
		}
		if (stScript.soundOn == 0)
		{
			AudioSource.PlayClipAtPoint(sound, base.transform.position);
		}
		UnityEngine.Object.Destroy(base.gameObject);
	}

	public virtual void Main()
	{
	}
}
