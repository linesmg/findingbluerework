using System;
using UnityEngine;

[Serializable]
public class BarrelExplosion : MonoBehaviour
{
	public float hitPoints;

	public Transform explosion;

	private bool callFunction;

	public GameObject Replacement;

	public GameObject GOPos;

	public GameObject center;

	public BarrelExplosion()
	{
		hitPoints = 300f;
	}

	public virtual void Start()
	{
	}

	public virtual void ApplyDamage(float damage)
	{
		if (hitPoints > 0f)
		{
			hitPoints -= damage;
			if (!(hitPoints > 0f))
			{
				Explosion();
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

	public virtual void Explosion()
	{
		if (!callFunction)
		{
			callFunction = true;
			UnityEngine.Object.Instantiate(explosion, center.transform.position, center.transform.rotation);
			UnityEngine.Object.Destroy(base.gameObject);
		}
	}

	public virtual void Main()
	{
	}
}
