using System;
using UnityEngine;

[Serializable]
public class RandomScale : MonoBehaviour
{
	public Vector2 Random_range;

	private float rScale;

	private float cDistance;

	public RandomScale()
	{
		Random_range = new Vector2(1f, 10f);
	}

	public virtual void Start()
	{
		cDistance = Vector3.Distance(base.transform.position, Vector3.zero);
		if (!(cDistance >= 1500f))
		{
			Random_range.y *= cDistance / 1500f * 0.5f;
		}
		rScale = UnityEngine.Random.Range(Random_range.x, Random_range.y);
		base.transform.localScale = new Vector3(rScale, rScale, rScale);
	}

	public virtual void Main()
	{
	}
}
