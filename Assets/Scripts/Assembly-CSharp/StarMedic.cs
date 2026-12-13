using System;
using UnityEngine;

[Serializable]
public class StarMedic : MonoBehaviour
{
	public AudioClip sound;

	private SaveTool stScript;

	public virtual void Awake()
	{
		stScript = (SaveTool)GameObject.Find("SaveTool").GetComponent("SaveTool");
	}

	public virtual void OnTriggerEnter(Collider other)
	{
		if (other.CompareTag("Player"))
		{
			other.SendMessageUpwards("MaxPower", SendMessageOptions.DontRequireReceiver);
			if (stScript.soundOn != 0)
			{
				AudioSource.PlayClipAtPoint(sound, base.transform.position);
			}
			UnityEngine.Object.Destroy(base.gameObject);
		}
	}

	public virtual void Main()
	{
	}
}
