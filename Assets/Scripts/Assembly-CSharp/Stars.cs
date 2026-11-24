using System.Collections.Generic;
using PreviewLabs;
using UnityEngine;

public class Stars : MonoBehaviour
{
	public List<Texture2D> starsTxt;

	public string scorename;

	private int stagescore;

	private void Start()
	{
		if (scorename != null)
		{
			stagescore = PreviewLabs.PlayerPrefs.GetInt(scorename);
			if (stagescore >= 2000)
			{
				SetStar(3);
			}
			if (stagescore < 2000 && stagescore >= 1000)
			{
				SetStar(2);
			}
			if (stagescore < 1000 && stagescore > 10)
			{
				SetStar(1);
			}
			if (stagescore == 0)
			{
				SetStar(0);
			}
		}
	}

	public void SetStar(int cuantity)
	{
		if (cuantity == 0)
		{
			GetComponent<Renderer>().enabled = true;
			GetComponent<Renderer>().material.mainTexture = starsTxt[0];
		}
		if (cuantity == 1)
		{
			GetComponent<Renderer>().enabled = true;
			GetComponent<Renderer>().material.mainTexture = starsTxt[1];
		}
		if (cuantity == 2)
		{
			GetComponent<Renderer>().enabled = true;
			GetComponent<Renderer>().material.mainTexture = starsTxt[2];
		}
		if (cuantity == 3)
		{
			GetComponent<Renderer>().enabled = true;
			GetComponent<Renderer>().material.mainTexture = starsTxt[3];
		}
	}
}
