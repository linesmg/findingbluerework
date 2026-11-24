using System;
using UnityEngine;

[Serializable]
public class SmoothLookAt : MonoBehaviour
{
	public Transform target;

	public float damping;

	public bool smooth;

	private float alpha;

	public float minDistance;

	private Color color;

	public string property;

	public SmoothLookAt()
	{
		damping = 6f;
		smooth = true;
		alpha = 1f;
		minDistance = 10f;
	}

	public virtual void LateUpdate()
	{
		if (!target)
		{
			return;
		}
		if (smooth)
		{
			Quaternion b = Quaternion.LookRotation(target.position - base.transform.position);
			base.transform.rotation = Quaternion.Slerp(base.transform.rotation, b, Time.deltaTime * damping);
			return;
		}
		base.transform.rotation = Quaternion.FromToRotation(-Vector3.forward, (new Vector3(target.position.x, base.transform.position.y, target.position.z) - base.transform.position).normalized);
		float magnitude = (target.position - base.transform.position).magnitude;
		if (!(magnitude >= minDistance))
		{
			alpha = Mathf.Lerp(alpha, 0f, Time.deltaTime * 2f);
		}
		else
		{
			alpha = Mathf.Lerp(alpha, 1f, Time.deltaTime * 2f);
		}
		if (!string.IsNullOrEmpty(property))
		{
			color.a = Mathf.Clamp(alpha, 0f, 1f);
			GetComponent<Renderer>().material.SetColor(property, color);
		}
	}

	public virtual void Start()
	{
		if (GetComponent<Renderer>().material.HasProperty(property))
		{
			color = GetComponent<Renderer>().material.GetColor(property);
		}
		else
		{
			property = string.Empty;
		}
		if ((bool)GetComponent<Rigidbody>())
		{
			GetComponent<Rigidbody>().freezeRotation = true;
		}
	}

	public virtual void Main()
	{
	}
}
