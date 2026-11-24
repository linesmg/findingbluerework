using System;
using UnityEngine;

[Serializable]
public class ActivateKey : MonoBehaviour
{
	public GameObject GO;

	public itemStatus itemS;

	public int blueCheck;

	public int redCheck;

	public int greenCheck;

	private bool turnOn;

	public virtual void Awake()
	{
		itemS = (itemStatus)GameObject.Find("02ItemStatus").GetComponent("itemStatus");
	}

	public virtual void ApplyDamage()
	{
		Action();
	}

	public virtual void Action()
	{
		if (blueCheck == 1 && itemS.blueKey != 0 && !turnOn)
		{
			turnOn = true;
			itemS.blueKey--;
			GO.SendMessage("Action", SendMessageOptions.DontRequireReceiver);
		}
		if (redCheck == 1 && itemS.redKey != 0 && !turnOn)
		{
			turnOn = true;
			itemS.redKey--;
			GO.SendMessage("Action", SendMessageOptions.DontRequireReceiver);
		}
		if (greenCheck == 1 && itemS.greenKey != 0 && !turnOn)
		{
			turnOn = true;
			itemS.greenKey--;
			GO.SendMessage("Action", SendMessageOptions.DontRequireReceiver);
		}
	}

	public virtual void Main()
	{
	}
}
