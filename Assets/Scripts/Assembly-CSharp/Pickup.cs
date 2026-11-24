using System;
using UnityEngine;

[Serializable]
public class Pickup : MonoBehaviour
{
	public PickupType pickupType;

	public int amount;

	public string AmmoInfo;

	public Pickup()
	{
		pickupType = PickupType.Health;
		amount = 3;
		AmmoInfo = string.Empty;
	}

	public virtual void Main()
	{
	}
}
