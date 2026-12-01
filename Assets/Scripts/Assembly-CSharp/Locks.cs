using PreviewLabs;
using UnityEngine;

public class Locks : MonoBehaviour
{
	private int stagescore;
	public string scorename;
	public shopcontrol1 shopSC;

	private void Start()
	{
		GameObject obj = GameObject.Find("02ShopControl");
		if (obj != null) shopSC = obj.GetComponent<shopcontrol1>();
		if (!string.IsNullOrEmpty(scorename))
		{
			stagescore = PreviewLabs.PlayerPrefs.GetInt(scorename);
			if (stagescore > 0)
				base.transform.localPosition = new Vector3(0f, 0f, 5f);
		}
	}

	private void Update()
	{
		if (shopSC != null && shopSC.keyOn == 1)
			base.transform.localPosition = new Vector3(0f, 0f, 5f);
	}
}
