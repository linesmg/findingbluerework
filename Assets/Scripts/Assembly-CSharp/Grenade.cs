using System;
using Boo.Lang.Runtime;
using UnityEngine;
using UnityScript.Lang;

[Serializable]
public class Grenade : MonoBehaviour
{
	private Transform thisTransform;

	public float minY;

	public GameObject smoke;

	public GameObject explosionEmitter;

	public float explosionTime;

	public float explosionRadius;

	public float power;

	private float timer;

	public AudioClip nearSounds;

	public float farSoundDistance;

	private bool exploded;

	private RaycastHit hit;

	private SaveTool stScript;

	public Grenade()
	{
		minY = -10f;
		power = 3200f;
		farSoundDistance = 25f;
	}

	public virtual void Awake()
	{
		stScript = (SaveTool)GameObject.Find("SaveTool").GetComponent("SaveTool");
	}

	public virtual void Start()
	{
		PlaySound();
		exploded = false;
		timer = 0f;
		thisTransform = base.transform;
	}

	public virtual void Detonate()
	{
		if (exploded)
		{
			return;
		}
		exploded = true;
		if (GetComponent<Renderer>() != null)
		{
			GetComponent<Renderer>().enabled = false;
			if (smoke != null)
			{
				UnityEngine.Object.Destroy(smoke);
			}
		}
		else
		{
			Component[] componentsInChildren = GetComponentsInChildren(typeof(Renderer));
			int i = 0;
			Component[] array = componentsInChildren;
			for (int num = array.Length; i < num; i++)
			{
				((Renderer)array[i]).enabled = false;
			}
		}
		Vector3 position = thisTransform.position;
		Collider[] array2 = Physics.OverlapSphere(position, explosionRadius);
		Rigidbody rigidbody = null;
		if (!RuntimeServices.EqualityOperator(array2, null))
		{
			for (int j = 0; j < Extensions.get_length((System.Array)array2); j++)
			{
				array2[j].gameObject.SendMessage("Destruct", SendMessageOptions.DontRequireReceiver);
				rigidbody = null;
				rigidbody = array2[j].gameObject.GetComponent<Rigidbody>();
				if (rigidbody != null)
				{
					rigidbody.isKinematic = false;
				}
				else if (array2[j].gameObject.transform.parent != null)
				{
					rigidbody = array2[j].gameObject.transform.parent.GetComponent<Rigidbody>();
					if (rigidbody != null)
					{
						rigidbody.isKinematic = false;
					}
				}
				if (rigidbody != null)
				{
					rigidbody.AddExplosionForce(power, position, explosionRadius, 3f);
				}
				if (array2[j].GetComponent<Collider>().tag == "glass")
				{
					array2[j].gameObject.SendMessage("BreakAll", SendMessageOptions.DontRequireReceiver);
				}
			}
		}
		base.gameObject.SendMessage("Explode", SendMessageOptions.DontRequireReceiver);
		if (explosionEmitter != null)
		{
			UnityEngine.Object.Instantiate(explosionEmitter, base.transform.position, Quaternion.identity);
		}
	}

	public virtual void PlaySound()
	{
		if (stScript.soundOn == 0)
		{
			GetComponent<AudioSource>().PlayOneShot(nearSounds);
		}
	}

	public virtual void Update()
	{
		if (!(thisTransform.position.y >= minY))
		{
			UnityEngine.Object.Destroy(base.gameObject);
		}
		if (exploded && !(timer <= 0f))
		{
			timer -= Time.deltaTime;
			if (!(timer > 0f))
			{
				UnityEngine.Object.Destroy(base.gameObject);
			}
		}
	}

	public virtual void OnCollisionEnter(Collision c)
	{
		if (!exploded)
		{
			Detonate();
			UnityEngine.Object.Destroy(base.gameObject);
		}
	}

	public virtual void OnCollisionStay(Collision c)
	{
		if (!exploded)
		{
			Detonate();
			UnityEngine.Object.Destroy(base.gameObject);
		}
	}

	public virtual void OnCollisionExit(Collision c)
	{
		if (!exploded)
		{
			Detonate();
			UnityEngine.Object.Destroy(base.gameObject);
		}
	}
}
