using System;
using UnityEngine;

[Serializable]
public class Medic : MonoBehaviour
{
	public float hitPoints;

	public AudioClip sound;

	private SaveTool stScript;

	public Medic()
	{
		hitPoints = 50f;
	}

	public virtual void Awake()
	{
		stScript = (SaveTool)GameObject.Find("SaveTool").GetComponent("SaveTool");
	}

	public virtual void OnTriggerEnter(Collider other)
	{
		if (other.CompareTag("Player"))
		{
			other.SendMessageUpwards("Medic", hitPoints, SendMessageOptions.DontRequireReceiver);
			if (stScript.soundOn == 0)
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
