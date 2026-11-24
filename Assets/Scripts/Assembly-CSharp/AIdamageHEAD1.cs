using System;
using UnityEngine;

[Serializable]
public class AIdamageHEAD1 : MonoBehaviour
{
	public virtual void ApplyDamage(float damage)
	{
		SendMessageUpwards("ApplyDamage(damage)");
	}

	public virtual void Main()
	{
	}
}
