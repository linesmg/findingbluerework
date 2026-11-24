using System;
using UnityEngine;

[Serializable]
public class Activate : MonoBehaviour
{
	public GameObject GO;

	public virtual void ApplyDamage()
	{
		Action();
	}

	public virtual void Action()
	{
		GO.SendMessage("Action", SendMessageOptions.DontRequireReceiver);
	}

	public virtual void Main()
	{
	}
}
