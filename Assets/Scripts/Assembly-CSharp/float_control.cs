using System;
using UnityEngine;

[Serializable]
public class float_control : MonoBehaviour
{
	public bool NormalizeFrequency;

	public Vector2 hRange;

	public Vector2 hOffset;

	public Vector2 hFrequencyRange;

	public Vector2 sRange;

	public Transform RotationCentre;

	private float startH;

	private float hRFrequency;

	private float sRandom;

	private float hRRange;

	private Vector3 rCentre;

	private float hROffset;

	private float OrbRadious;

	private float RotationAngle;

	private float phaseShift;

	private int rDirection;

	private Vector3 StartRotation;

	public float_control()
	{
		NormalizeFrequency = true;
		hRange = new Vector2(5f, 50f);
		hOffset = new Vector2(-150f, 300f);
		hFrequencyRange = new Vector2(0.2f, 1f);
		sRange = new Vector2(0.5f, 4f);
		rCentre = Vector3.zero;
	}

	public virtual void Start()
	{
		if (RotationCentre != null)
		{
			rCentre = RotationCentre.position;
		}
		StartRotation = base.transform.eulerAngles;
		startH = base.transform.position.y;
		if (!(sRange.x <= sRange.y))
		{
			sRange.x = sRange.y;
			Debug.Log("sRange - x must be lower than y");
		}
		if (!(hRange.x <= hRange.y))
		{
			hRange.x = hRange.y;
			Debug.Log("hRange - x must be lower than y");
		}
		if (!(hOffset.x <= hOffset.y))
		{
			hOffset.x = hOffset.y;
			Debug.Log("hOffset - x must be lower than y");
		}
		if (!(hFrequencyRange.x <= hFrequencyRange.y))
		{
			hFrequencyRange.x = hFrequencyRange.y;
			Debug.Log("hFrequencyRange - x must be lower than y");
		}
		rekal();
	}

	public virtual void Update()
	{
		base.transform.RotateAround(rCentre, Vector3.up, RotationAngle * Time.deltaTime);
		float y = Mathf.Sin(Time.time * hRFrequency + phaseShift) * hRRange + hROffset;
		Vector3 position = base.transform.position;
		float num = (position.y = y);
		Vector3 vector = position;
		base.transform.position = vector;
		Vector3 vector2 = vector;
		base.transform.eulerAngles = StartRotation;
		if (Input.GetKeyDown("r"))
		{
			rekal();
		}
	}

	public virtual void rekal()
	{
		sRandom = UnityEngine.Random.Range(sRange.x, sRange.y);
		hROffset = startH + UnityEngine.Random.Range(hOffset.x, hOffset.y);
		hRRange = UnityEngine.Random.Range(hRange.x, hRange.y);
		hRFrequency = UnityEngine.Random.Range(hFrequencyRange.x, hFrequencyRange.y);
		base.transform.RotateAround(rCentre, Vector3.up, UnityEngine.Random.Range(0, 359));
		OrbRadious = Vector2.Distance(new Vector2(base.transform.position.x, base.transform.position.z), new Vector2(rCentre.x, rCentre.z));
		RotationAngle = 360f / (OrbRadious / sRandom);
		phaseShift = UnityEngine.Random.value;
		rDirection = myRandomInt();
		RotationAngle *= rDirection;
		if (NormalizeFrequency && !(hRFrequency <= sRandom * 0.5f))
		{
			hRFrequency = sRandom * 0.5f;
		}
	}

	public virtual int myRandomInt()
	{
		int num = 0;
		if (!(UnityEngine.Random.value < 0.5f))
		{
			return 1;
		}
		return -1;
	}

	public virtual void Main()
	{
	}
}
