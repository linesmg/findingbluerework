using System.Collections;
using PreviewLabs;
using UnityEngine;

public class shopcontrol : MonoBehaviour
{
	public bool onoffA;

	public int exIndex;

	public UIScrollList list;

	public Transform table1;

	public Transform table2;

	public Transform table3;

	public Transform table4;

	public Transform table5;

	public Transform table6;

	public Transform table7;

	public Transform table8;

	public Transform table9;

	public Transform table10;

	public Transform table11;

	public Transform table12;

	public Transform warning1;

	public Transform warning2;

	public UIButton yesbutton1;

	public UIButton yesbutton2;

	public UIButton yesbutton3;

	public UIButton yesbutton4;

	public UIButton yesbutton5;

	public UIButton yesbutton6;

	public UIButton yesbutton7;

	public UIButton yesbutton8;

	public UIButton yesbutton9;

	public UIButton yesbutton10;

	public UIButton yesbutton11;

	public UIButton yesbutton12;

	public UIButton nobutton1;

	public UIButton nobutton2;

	public UIButton nobutton3;

	public UIButton nobutton4;

	public UIButton nobutton5;

	public UIButton nobutton6;

	public UIButton nobutton7;

	public UIButton nobutton8;

	public UIButton nobutton9;

	public UIButton nobutton10;

	public UIButton nobutton11;

	public UIButton nobutton12;

	public int moneyC;

	public SpriteText txt;

	public UIButton buymoney1;

	public UIButton buymoney2;

	public UIButton buymoney3;

	public UIButton backbutton;

	public int weapon1;

	public int weapon2;

	public int weapon3;

	public int weapon4;

	public int weapon5;

	public int weapon6;

	public int weapon7;

	public int weapon8;

	public int weapon9;

	private void Start()
	{
		list.AddValueChangedDelegate(MyDelegate);
		yesbutton1.AddInputDelegate(ICybtn1);
		yesbutton2.AddInputDelegate(ICybtn2);
		yesbutton3.AddInputDelegate(ICybtn3);
		yesbutton4.AddInputDelegate(ICybtn4);
		yesbutton5.AddInputDelegate(ICybtn5);
		yesbutton6.AddInputDelegate(ICybtn6);
		yesbutton7.AddInputDelegate(ICybtn7);
		yesbutton8.AddInputDelegate(ICybtn8);
		yesbutton9.AddInputDelegate(ICybtn9);
		yesbutton10.AddInputDelegate(ICybtn10);
		yesbutton11.AddInputDelegate(ICybtn11);
		yesbutton12.AddInputDelegate(ICybtn12);
		nobutton1.AddInputDelegate(ICbbtn1);
		nobutton2.AddInputDelegate(ICbbtn2);
		nobutton3.AddInputDelegate(ICbbtn3);
		nobutton4.AddInputDelegate(ICbbtn4);
		nobutton5.AddInputDelegate(ICbbtn5);
		nobutton6.AddInputDelegate(ICbbtn6);
		nobutton7.AddInputDelegate(ICbbtn7);
		nobutton8.AddInputDelegate(ICbbtn8);
		nobutton9.AddInputDelegate(ICbbtn9);
		nobutton10.AddInputDelegate(ICbbtn10);
		nobutton11.AddInputDelegate(ICbbtn11);
		nobutton12.AddInputDelegate(ICbbtn12);
		moneyC = PreviewLabs.PlayerPrefs.GetInt("money");
		weapon1 = PreviewLabs.PlayerPrefs.GetInt("w1");
		weapon2 = PreviewLabs.PlayerPrefs.GetInt("w2");
		weapon3 = PreviewLabs.PlayerPrefs.GetInt("w3");
		weapon4 = PreviewLabs.PlayerPrefs.GetInt("w4");
		weapon5 = PreviewLabs.PlayerPrefs.GetInt("w5");
		weapon6 = PreviewLabs.PlayerPrefs.GetInt("w6");
		weapon7 = PreviewLabs.PlayerPrefs.GetInt("w7");
		weapon8 = PreviewLabs.PlayerPrefs.GetInt("w8");
		weapon9 = PreviewLabs.PlayerPrefs.GetInt("w9");
		buymoney1.AddInputDelegate(Inputcheck1);
		buymoney2.AddInputDelegate(Inputcheck2);
		buymoney3.AddInputDelegate(Inputcheck3);
		backbutton.AddInputDelegate(IClevel);
	}

	private void Update()
	{
		txt.Text = string.Empty + moneyC;
	}

	private void MyDelegate(IUIObject obj)
	{
		if (obj != list)
		{
			return;
		}
		if (onoffA)
		{
			list.SetSelectedItem(exIndex);
		}
		if (!onoffA)
		{
			onoffA = true;
			if (list.SelectedItem.Index == 0)
			{
				table1.transform.position = new Vector3(0f, 1f, -7f);
				exIndex = 0;
			}
			if (list.SelectedItem.Index == 1)
			{
				table2.transform.position = new Vector3(0f, 1f, -7f);
				exIndex = 1;
			}
			if (list.SelectedItem.Index == 2)
			{
				table3.transform.position = new Vector3(0f, 1f, -7f);
				exIndex = 2;
			}
			if (list.SelectedItem.Index == 3)
			{
				table4.transform.position = new Vector3(0f, 1f, -7f);
				exIndex = 3;
			}
			if (list.SelectedItem.Index == 4)
			{
				table5.transform.position = new Vector3(0f, 1f, -7f);
				exIndex = 4;
			}
			if (list.SelectedItem.Index == 5)
			{
				table6.transform.position = new Vector3(0f, 1f, -7f);
				exIndex = 5;
			}
			if (list.SelectedItem.Index == 6)
			{
				table7.transform.position = new Vector3(0f, 1f, -7f);
				exIndex = 6;
			}
			if (list.SelectedItem.Index == 7)
			{
				table8.transform.position = new Vector3(0f, 1f, -7f);
				exIndex = 7;
			}
			if (list.SelectedItem.Index == 8)
			{
				table9.transform.position = new Vector3(0f, 1f, -7f);
				exIndex = 8;
			}
		}
	}

	private void Inputcheck1(ref POINTER_INFO ptr)
	{
		if (ptr.evt == POINTER_INFO.INPUT_EVENT.PRESS && !onoffA)
		{
			onoffA = true;
			table10.transform.position = new Vector3(0f, 1f, -7f);
		}
	}

	private void Inputcheck2(ref POINTER_INFO ptr)
	{
		if (ptr.evt == POINTER_INFO.INPUT_EVENT.PRESS && !onoffA)
		{
			onoffA = true;
			table11.transform.position = new Vector3(0f, 1f, -7f);
		}
	}

	private void Inputcheck3(ref POINTER_INFO ptr)
	{
		if (ptr.evt == POINTER_INFO.INPUT_EVENT.PRESS && !onoffA)
		{
			onoffA = true;
			table12.transform.position = new Vector3(0f, 1f, -7f);
		}
	}

	private void IClevel(ref POINTER_INFO ptr)
	{
		if (ptr.evt == POINTER_INFO.INPUT_EVENT.PRESS)
		{
			Application.LoadLevel(2);
		}
	}

	private void ICybtn1(ref POINTER_INFO ptr)
	{
		if (ptr.evt == POINTER_INFO.INPUT_EVENT.PRESS)
		{
			onoffA = false;
			if (weapon1 == 1)
			{
				StartCoroutine(warnM1());
			}
			else if (moneyC >= 500 && weapon1 != 1)
			{
				moneyC -= 500;
				PreviewLabs.PlayerPrefs.SetInt("money", moneyC);
				PreviewLabs.PlayerPrefs.SetInt("w1", 1);
				PreviewLabs.PlayerPrefs.Flush();
				weapon1 = 1;
			}
			else if (moneyC < 500 && weapon1 != 1)
			{
				StartCoroutine(warnM2());
			}
			table1.transform.position = new Vector3(0f, -500f, -7f);
		}
	}

	private void ICybtn2(ref POINTER_INFO ptr)
	{
		if (ptr.evt == POINTER_INFO.INPUT_EVENT.PRESS)
		{
			onoffA = false;
			if (weapon2 == 1)
			{
				StartCoroutine(warnM1());
			}
			else if (moneyC >= 500 && weapon2 != 1)
			{
				moneyC -= 500;
				PreviewLabs.PlayerPrefs.SetInt("money", moneyC);
				PreviewLabs.PlayerPrefs.SetInt("w2", 1);
				PreviewLabs.PlayerPrefs.Flush();
				weapon2 = 1;
			}
			else if (moneyC < 500 && weapon2 != 1)
			{
				StartCoroutine(warnM2());
			}
			table2.transform.position = new Vector3(0f, -500f, -7f);
		}
	}

	private void ICybtn3(ref POINTER_INFO ptr)
	{
		if (ptr.evt == POINTER_INFO.INPUT_EVENT.PRESS)
		{
			onoffA = false;
			if (weapon3 == 1)
			{
				StartCoroutine(warnM1());
			}
			else if (moneyC >= 500 && weapon3 != 1)
			{
				moneyC -= 500;
				PreviewLabs.PlayerPrefs.SetInt("money", moneyC);
				PreviewLabs.PlayerPrefs.SetInt("w3", 1);
				PreviewLabs.PlayerPrefs.Flush();
				weapon3 = 1;
			}
			else if (moneyC < 500 && weapon3 != 1)
			{
				StartCoroutine(warnM2());
			}
			table3.transform.position = new Vector3(0f, -500f, -7f);
		}
	}

	private void ICybtn4(ref POINTER_INFO ptr)
	{
		if (ptr.evt == POINTER_INFO.INPUT_EVENT.PRESS)
		{
			onoffA = false;
			if (weapon4 == 1)
			{
				StartCoroutine(warnM1());
			}
			else if (moneyC >= 500 && weapon4 != 1)
			{
				moneyC -= 500;
				PreviewLabs.PlayerPrefs.SetInt("money", moneyC);
				PreviewLabs.PlayerPrefs.SetInt("w4", 1);
				PreviewLabs.PlayerPrefs.Flush();
				weapon4 = 1;
			}
			else if (moneyC < 500 && weapon4 != 1)
			{
				StartCoroutine(warnM2());
			}
			table4.transform.position = new Vector3(0f, -500f, -7f);
		}
	}

	private void ICybtn5(ref POINTER_INFO ptr)
	{
		if (ptr.evt == POINTER_INFO.INPUT_EVENT.PRESS)
		{
			onoffA = false;
			if (weapon5 == 1)
			{
				StartCoroutine(warnM1());
			}
			else if (moneyC >= 500 && weapon5 != 1)
			{
				moneyC -= 500;
				PreviewLabs.PlayerPrefs.SetInt("money", moneyC);
				PreviewLabs.PlayerPrefs.SetInt("w5", 1);
				PreviewLabs.PlayerPrefs.Flush();
				weapon5 = 1;
			}
			else if (moneyC < 500 && weapon5 != 1)
			{
				StartCoroutine(warnM2());
			}
			table5.transform.position = new Vector3(0f, -500f, -7f);
		}
	}

	private void ICybtn6(ref POINTER_INFO ptr)
	{
		if (ptr.evt == POINTER_INFO.INPUT_EVENT.PRESS)
		{
			onoffA = false;
			if (weapon6 == 1)
			{
				StartCoroutine(warnM1());
			}
			else if (moneyC >= 500 && weapon6 != 1)
			{
				moneyC -= 500;
				PreviewLabs.PlayerPrefs.SetInt("money", moneyC);
				PreviewLabs.PlayerPrefs.SetInt("w6", 1);
				PreviewLabs.PlayerPrefs.Flush();
				weapon6 = 1;
			}
			else if (moneyC < 500 && weapon6 != 1)
			{
				StartCoroutine(warnM2());
			}
			table6.transform.position = new Vector3(0f, -500f, -7f);
		}
	}

	private void ICybtn7(ref POINTER_INFO ptr)
	{
		if (ptr.evt == POINTER_INFO.INPUT_EVENT.PRESS)
		{
			onoffA = false;
			if (weapon7 == 1)
			{
				StartCoroutine(warnM1());
			}
			else if (moneyC >= 500 && weapon7 != 1)
			{
				moneyC -= 500;
				PreviewLabs.PlayerPrefs.SetInt("money", moneyC);
				PreviewLabs.PlayerPrefs.SetInt("w7", 1);
				PreviewLabs.PlayerPrefs.Flush();
				weapon7 = 1;
			}
			else if (moneyC < 500 && weapon7 != 1)
			{
				StartCoroutine(warnM2());
			}
			table7.transform.position = new Vector3(0f, -500f, -7f);
		}
	}

	private void ICybtn8(ref POINTER_INFO ptr)
	{
		if (ptr.evt == POINTER_INFO.INPUT_EVENT.PRESS)
		{
			onoffA = false;
			if (weapon8 == 1)
			{
				StartCoroutine(warnM1());
			}
			else if (moneyC >= 500 && weapon8 != 1)
			{
				moneyC -= 500;
				PreviewLabs.PlayerPrefs.SetInt("money", moneyC);
				PreviewLabs.PlayerPrefs.SetInt("w8", 1);
				PreviewLabs.PlayerPrefs.Flush();
				weapon8 = 1;
			}
			else if (moneyC < 500 && weapon8 != 1)
			{
				StartCoroutine(warnM2());
			}
			table8.transform.position = new Vector3(0f, -500f, -7f);
		}
	}

	private void ICybtn9(ref POINTER_INFO ptr)
	{
		if (ptr.evt == POINTER_INFO.INPUT_EVENT.PRESS)
		{
			onoffA = false;
			if (weapon9 == 1)
			{
				StartCoroutine(warnM1());
			}
			else if (moneyC >= 500 && weapon9 != 1)
			{
				moneyC -= 500;
				PreviewLabs.PlayerPrefs.SetInt("money", moneyC);
				PreviewLabs.PlayerPrefs.SetInt("w9", 1);
				PreviewLabs.PlayerPrefs.Flush();
				weapon9 = 1;
			}
			else if (moneyC < 500 && weapon9 != 1)
			{
				StartCoroutine(warnM2());
			}
			table9.transform.position = new Vector3(0f, -500f, -7f);
		}
	}

	private void ICybtn10(ref POINTER_INFO ptr)
	{
		if (ptr.evt == POINTER_INFO.INPUT_EVENT.PRESS)
		{
			onoffA = false;
			Debug.Log("paid!!");
			moneyC += 1000;
			PreviewLabs.PlayerPrefs.SetInt("money", moneyC);
			moneyC = PreviewLabs.PlayerPrefs.GetInt("money");
			Debug.Log(moneyC);
			table10.transform.position = new Vector3(0f, -500f, -7f);
		}
	}

	private void ICybtn11(ref POINTER_INFO ptr)
	{
		if (ptr.evt == POINTER_INFO.INPUT_EVENT.PRESS)
		{
			onoffA = false;
			Debug.Log("paid!!");
			moneyC += 2000;
			PreviewLabs.PlayerPrefs.SetInt("money", moneyC);
			moneyC = PreviewLabs.PlayerPrefs.GetInt("money");
			Debug.Log(moneyC);
			table11.transform.position = new Vector3(0f, -500f, -7f);
		}
	}

	private void ICybtn12(ref POINTER_INFO ptr)
	{
		if (ptr.evt == POINTER_INFO.INPUT_EVENT.PRESS)
		{
			onoffA = false;
			Debug.Log("paid!!");
			moneyC += 3000;
			PreviewLabs.PlayerPrefs.SetInt("money", moneyC);
			moneyC = PreviewLabs.PlayerPrefs.GetInt("money");
			Debug.Log(moneyC);
			table12.transform.position = new Vector3(0f, -500f, -7f);
		}
	}

	private void ICbbtn1(ref POINTER_INFO ptr)
	{
		if (ptr.evt == POINTER_INFO.INPUT_EVENT.PRESS)
		{
			table1.transform.position = new Vector3(0f, -500f, -7f);
			onoffA = false;
		}
	}

	private void ICbbtn2(ref POINTER_INFO ptr)
	{
		if (ptr.evt == POINTER_INFO.INPUT_EVENT.PRESS)
		{
			table2.transform.position = new Vector3(0f, -500f, -7f);
			onoffA = false;
		}
	}

	private void ICbbtn3(ref POINTER_INFO ptr)
	{
		if (ptr.evt == POINTER_INFO.INPUT_EVENT.PRESS)
		{
			table3.transform.position = new Vector3(0f, -500f, -7f);
			onoffA = false;
		}
	}

	private void ICbbtn4(ref POINTER_INFO ptr)
	{
		if (ptr.evt == POINTER_INFO.INPUT_EVENT.PRESS)
		{
			table4.transform.position = new Vector3(0f, -500f, -7f);
			onoffA = false;
		}
	}

	private void ICbbtn5(ref POINTER_INFO ptr)
	{
		if (ptr.evt == POINTER_INFO.INPUT_EVENT.PRESS)
		{
			table5.transform.position = new Vector3(0f, -500f, -7f);
			onoffA = false;
		}
	}

	private void ICbbtn6(ref POINTER_INFO ptr)
	{
		if (ptr.evt == POINTER_INFO.INPUT_EVENT.PRESS)
		{
			table6.transform.position = new Vector3(0f, -500f, -7f);
			onoffA = false;
		}
	}

	private void ICbbtn7(ref POINTER_INFO ptr)
	{
		if (ptr.evt == POINTER_INFO.INPUT_EVENT.PRESS)
		{
			table7.transform.position = new Vector3(0f, -500f, -7f);
			onoffA = false;
		}
	}

	private void ICbbtn8(ref POINTER_INFO ptr)
	{
		if (ptr.evt == POINTER_INFO.INPUT_EVENT.PRESS)
		{
			table8.transform.position = new Vector3(0f, -500f, -7f);
			onoffA = false;
		}
	}

	private void ICbbtn9(ref POINTER_INFO ptr)
	{
		if (ptr.evt == POINTER_INFO.INPUT_EVENT.PRESS)
		{
			table9.transform.position = new Vector3(0f, -500f, -7f);
			onoffA = false;
		}
	}

	private void ICbbtn10(ref POINTER_INFO ptr)
	{
		if (ptr.evt == POINTER_INFO.INPUT_EVENT.PRESS)
		{
			table10.transform.position = new Vector3(0f, -500f, -7f);
			onoffA = false;
		}
	}

	private void ICbbtn11(ref POINTER_INFO ptr)
	{
		if (ptr.evt == POINTER_INFO.INPUT_EVENT.PRESS)
		{
			table11.transform.position = new Vector3(0f, -500f, -7f);
			onoffA = false;
		}
	}

	private void ICbbtn12(ref POINTER_INFO ptr)
	{
		if (ptr.evt == POINTER_INFO.INPUT_EVENT.PRESS)
		{
			table12.transform.position = new Vector3(0f, -500f, -7f);
			onoffA = false;
		}
	}

	private IEnumerator warnM1()
	{
		warning1.transform.position = new Vector3(0f, 1f, -7f);
		yield return new WaitForSeconds(1f);
		warning1.transform.position = new Vector3(0f, -500f, -7f);
	}

	private IEnumerator warnM2()
	{
		warning2.transform.position = new Vector3(0f, 1f, -7f);
		yield return new WaitForSeconds(1f);
		warning2.transform.position = new Vector3(0f, -500f, -7f);
	}
}
