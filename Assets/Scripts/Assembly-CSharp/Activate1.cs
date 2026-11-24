using System;
using UnityEngine;

[Serializable]
public class Activate1 : MonoBehaviour
{
	public GameObject GO;

	public GameObject GO2;

	public virtual void ApplyDamage()
	{
		Action();
	}

	public virtual void Action()
	{
		GO.SendMessage("Action", SendMessageOptions.DontRequireReceiver);
		GO2.SendMessage("Action", SendMessageOptions.DontRequireReceiver);
	}

	public virtual void Main()
	{
	}
}
