using PreviewLabs;
using UnityEngine;

public class Locks : MonoBehaviour
{
	private int stagescore;

	public string scorename;

	public shopcontrol1 shopSC;

	private void Start()
	{
		shopSC = GameObject.Find("02ShopControl").GetComponent<shopcontrol1>();
		if (scorename != null)
		{
			stagescore = PreviewLabs.PlayerPrefs.GetInt(scorename);
			if (stagescore > 0)
			{
				base.transform.localPosition = new Vector3(0f, 0f, 5f);
			}
		}
	}

	private void Update()
	{
		if (shopSC.keyOn == 1)
		{
			base.transform.localPosition = new Vector3(0f, 0f, 5f);
		}
	}
}
