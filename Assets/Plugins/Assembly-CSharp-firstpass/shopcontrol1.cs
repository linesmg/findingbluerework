using System.Collections;
using PreviewLabs;
using Prime31;
using UnityEngine;

public class shopcontrol1 : MonoBehaviour
{
	private const string SaveUrl = "file.es?encrypt=true&password=enMoney";

	public levelcontrol1 levelSC;

	public SoundController2 scScript;

	public Transform mainCamera;

	public Transform levelCamPos;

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

	public Transform table13;

	public Transform table14;

	public Transform table15;

	public Transform table16;

	public Transform table17;

	public Transform table18;

	public Transform table19;

	public Transform table20;

	public Transform table21;

	public Transform table22;

	public Transform table23;

	public Transform table24;

	public Transform table25;

	public Transform table26;

	public Transform table27;

	public Transform table28;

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

	public UIButton yesbutton13;

	public UIButton yesbutton14;

	public UIButton yesbutton15;

	public UIButton yesbutton16;

	public UIButton yesbutton17;

	public UIButton yesbutton18;

	public UIButton yesbutton19;

	public UIButton yesbutton20;

	public UIButton yesbutton21;

	public UIButton yesbutton22;

	public UIButton yesbutton23;

	public UIButton yesbutton24;

	public UIButton yesbutton25;

	public UIButton yesbutton26;

	public UIButton yesbutton27;

	public UIButton yesbutton28;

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

	public UIButton nobutton13;

	public UIButton nobutton14;

	public UIButton nobutton15;

	public UIButton nobutton16;

	public UIButton nobutton17;

	public UIButton nobutton18;

	public UIButton nobutton19;

	public UIButton nobutton20;

	public UIButton nobutton21;

	public UIButton nobutton22;

	public UIButton nobutton23;

	public UIButton nobutton24;

	public UIButton nobutton25;

	public UIButton nobutton26;

	public UIButton nobutton27;

	public UIButton nobutton28;

	public int moneyC;

	public int alreadyC;

	public SpriteText txt;

	public SpriteText txt2;

	public UIButton buymoney1;

	public UIButton buymoney2;

	public UIButton buymoney3;

	public UIButton backbutton;

	public int weapon0;

	public int weapon1;

	public int weapon2;

	public int weapon3;

	public int weapon4;

	public int weapon5;

	public int weapon6;

	public int weapon7;

	public int weapon8;

	public int weapon9;

	public int playerE;

	public int stageKey;

	public int keyOn;

	public int standBy;

	private void Start()
	{
		string text = "your public key from the Android developer portal here";
		text = "MIIBIjANBgkqhkiG9w0BAQEFAAOCAQ8AMIIBCgKCAQEAhKYzNoeiAzb4kM+G8nWS2w5EwRLk7lGS+cOtM/1CXimwnoz2uwer3iiErtkQ6MdhbK1yC4NZQSVFFPLMS9tp0jmpMh7ZxUqJTLaBpYKhVTnoIET+37NL9RvvzaIsqR4ZuqpkAQ59Tz2Dgy2xyzUzN/nGrLQ6q9CwGfSF/PIsecPV/3NojWwVNexvXOSTLJ/GM4JH8UoisPI9KqiaRkHsYSIRvndJ3LxJnrfixZYA6tWizuPlsus7i2eLLV6B923q97SP2vVfV6z4G0imtzS2yNg5SusasdzACKXSNAZ5vxhwwgEA6KRtzd5WQto9zvP2BJTY3neMtGmEt8LQYefS3wIDAQAB";
		GoogleIAB.init(text);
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
		yesbutton13.AddInputDelegate(ICybtn13);
		yesbutton14.AddInputDelegate(ICybtn14);
		yesbutton15.AddInputDelegate(ICybtn15);
		yesbutton16.AddInputDelegate(ICybtn16);
		yesbutton17.AddInputDelegate(ICybtn17);
		yesbutton18.AddInputDelegate(ICybtn18);
		yesbutton19.AddInputDelegate(ICybtn19);
		yesbutton20.AddInputDelegate(ICybtn20);
		yesbutton21.AddInputDelegate(ICybtn21);
		yesbutton22.AddInputDelegate(ICybtn22);
		yesbutton23.AddInputDelegate(ICybtn23);
		yesbutton24.AddInputDelegate(ICybtn24);
		yesbutton25.AddInputDelegate(ICybtn25);
		yesbutton26.AddInputDelegate(ICybtn26);
		yesbutton27.AddInputDelegate(ICybtn27);
		yesbutton28.AddInputDelegate(ICybtn28);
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
		nobutton13.AddInputDelegate(ICbbtn13);
		nobutton14.AddInputDelegate(ICbbtn14);
		nobutton15.AddInputDelegate(ICbbtn15);
		nobutton16.AddInputDelegate(ICbbtn16);
		nobutton17.AddInputDelegate(ICbbtn17);
		nobutton18.AddInputDelegate(ICbbtn18);
		nobutton19.AddInputDelegate(ICbbtn19);
		nobutton20.AddInputDelegate(ICbbtn20);
		nobutton21.AddInputDelegate(ICbbtn21);
		nobutton22.AddInputDelegate(ICbbtn22);
		nobutton23.AddInputDelegate(ICbbtn23);
		nobutton24.AddInputDelegate(ICbbtn24);
		nobutton25.AddInputDelegate(ICbbtn25);
		nobutton26.AddInputDelegate(ICbbtn26);
		nobutton27.AddInputDelegate(ICbbtn27);
		nobutton28.AddInputDelegate(ICbbtn28);
		alreadyC = PreviewLabs.PlayerPrefs.GetInt("already");
		if (alreadyC == 0)
		{
			ES2.Save(100, SaveUrl);
			PreviewLabs.PlayerPrefs.SetInt("already", 1);
			PreviewLabs.PlayerPrefs.Flush();
		}
		if (!ES2.Exists(SaveUrl))
		{
			ES2.Save(100, SaveUrl);
		}
		moneyC = ES2.Load<int>(SaveUrl);
		stageKey = PreviewLabs.PlayerPrefs.GetInt("openall");
		weapon0 = PreviewLabs.PlayerPrefs.GetInt("w0");
		weapon1 = PreviewLabs.PlayerPrefs.GetInt("w1");
		weapon2 = PreviewLabs.PlayerPrefs.GetInt("w2");
		weapon3 = PreviewLabs.PlayerPrefs.GetInt("w3");
		weapon4 = PreviewLabs.PlayerPrefs.GetInt("w4");
		weapon5 = PreviewLabs.PlayerPrefs.GetInt("w5");
		weapon6 = PreviewLabs.PlayerPrefs.GetInt("w6");
		weapon7 = PreviewLabs.PlayerPrefs.GetInt("w7");
		weapon8 = PreviewLabs.PlayerPrefs.GetInt("w8");
		weapon9 = PreviewLabs.PlayerPrefs.GetInt("w9");
		playerE = PreviewLabs.PlayerPrefs.GetInt("energy");
		if (buymoney1 != null) buymoney1.AddInputDelegate(Inputcheck1);
		if (buymoney2 != null) buymoney2.AddInputDelegate(Inputcheck2);
		if (buymoney3 != null) buymoney3.AddInputDelegate(Inputcheck3);
		if (backbutton != null) backbutton.AddInputDelegate(IClevel);
	}

	private void Update()
	{
		moneyC = ES2.Exists(SaveUrl) ? ES2.Load<int>(SaveUrl) : 0;
		txt.Text = string.Empty + moneyC;
		txt2.Text = string.Empty + moneyC;
	}

	private void MyDelegate(IUIObject obj)
	{
		if (obj != list)
		{
			return;
		}
		scScript.s2Source.Play();
		if (onoffA)
		{
			list.SetSelectedItem(exIndex);
		}
		if (!onoffA)
		{
			onoffA = true;
			if (list.SelectedItem.Index == 7)
			{
				table27.transform.position = new Vector3(7000f, 1f, -7f);
				exIndex = 0;
			}
			if (list.SelectedItem.Index == 15)
			{
				table28.transform.position = new Vector3(7000f, 1f, -7f);
				exIndex = 0;
			}
			if (list.SelectedItem.Index == 0)
			{
				table26.transform.position = new Vector3(7000f, 1f, -7f);
				exIndex = 0;
			}
			if (list.SelectedItem.Index == 1)
			{
				table1.transform.position = new Vector3(7000f, 1f, -7f);
				exIndex = 1;
			}
			if (list.SelectedItem.Index == 2)
			{
				table2.transform.position = new Vector3(7000f, 1f, -7f);
				exIndex = 2;
			}
			if (list.SelectedItem.Index == 3)
			{
				table3.transform.position = new Vector3(7000f, 1f, -7f);
				exIndex = 3;
			}
			if (list.SelectedItem.Index == 4)
			{
				table4.transform.position = new Vector3(7000f, 1f, -7f);
				exIndex = 4;
			}
			if (list.SelectedItem.Index == 5)
			{
				table5.transform.position = new Vector3(7000f, 1f, -7f);
				exIndex = 5;
			}
			if (list.SelectedItem.Index == 6)
			{
				table6.transform.position = new Vector3(7000f, 1f, -7f);
				exIndex = 6;
			}
			if (list.SelectedItem.Index == 8)
			{
				table7.transform.position = new Vector3(7000f, 1f, -7f);
				exIndex = 7;
			}
			if (list.SelectedItem.Index == 9)
			{
				table8.transform.position = new Vector3(7000f, 1f, -7f);
				exIndex = 8;
			}
			if (list.SelectedItem.Index == 10)
			{
				table9.transform.position = new Vector3(7000f, 1f, -7f);
				exIndex = 9;
			}
			if (list.SelectedItem.Index == 11)
			{
				table10.transform.position = new Vector3(7000f, 1f, -7f);
				exIndex = 10;
			}
			if (list.SelectedItem.Index == 12)
			{
				table11.transform.position = new Vector3(7000f, 1f, -7f);
				exIndex = 11;
			}
			if (list.SelectedItem.Index == 13)
			{
				table12.transform.position = new Vector3(7000f, 1f, -7f);
				exIndex = 12;
			}
			if (list.SelectedItem.Index == 14)
			{
				table13.transform.position = new Vector3(7000f, 1f, -7f);
				exIndex = 13;
			}
			if (list.SelectedItem.Index == 16)
			{
				table14.transform.position = new Vector3(7000f, 1f, -7f);
				exIndex = 14;
			}
			if (list.SelectedItem.Index == 17)
			{
				table15.transform.position = new Vector3(7000f, 1f, -7f);
				exIndex = 15;
			}
			if (list.SelectedItem.Index == 18)
			{
				table16.transform.position = new Vector3(7000f, 1f, -7f);
				exIndex = 16;
			}
			if (list.SelectedItem.Index == 19)
			{
				table17.transform.position = new Vector3(7000f, 1f, -7f);
				exIndex = 17;
			}
			if (list.SelectedItem.Index == 20)
			{
				table18.transform.position = new Vector3(7000f, 1f, -7f);
				exIndex = 18;
			}
			if (list.SelectedItem.Index == 21)
			{
				table19.transform.position = new Vector3(7000f, 1f, -7f);
				exIndex = 19;
			}
			if (list.SelectedItem.Index == 22)
			{
				table20.transform.position = new Vector3(7000f, 1f, -7f);
				exIndex = 20;
			}
			if (list.SelectedItem.Index == 23)
			{
				table21.transform.position = new Vector3(7000f, 1f, -7f);
				exIndex = 21;
			}
			if (list.SelectedItem.Index == 24)
			{
				table22.transform.position = new Vector3(7000f, 1f, -7f);
				exIndex = 22;
			}
		}
	}

	private void Inputcheck1(ref POINTER_INFO ptr)
	{
		if (ptr.evt == POINTER_INFO.INPUT_EVENT.PRESS)
		{
			scScript.s2Source.Play();
			if (!onoffA)
			{
				onoffA = true;
				table23.transform.position = new Vector3(7000f, 1f, -7f);
			}
		}
	}

	private void Inputcheck2(ref POINTER_INFO ptr)
	{
		if (ptr.evt == POINTER_INFO.INPUT_EVENT.PRESS)
		{
			scScript.s2Source.Play();
			if (!onoffA)
			{
				onoffA = true;
				table24.transform.position = new Vector3(7000f, 1f, -7f);
			}
		}
	}

	private void Inputcheck3(ref POINTER_INFO ptr)
	{
		if (ptr.evt == POINTER_INFO.INPUT_EVENT.PRESS)
		{
			scScript.s2Source.Play();
			if (!onoffA)
			{
				onoffA = true;
				table25.transform.position = new Vector3(7000f, 1f, -7f);
			}
		}
	}

	private void IClevel(ref POINTER_INFO ptr)
	{
		if (ptr.evt == POINTER_INFO.INPUT_EVENT.PRESS)
		{
			scScript.s2Source.Play();
			mainCamera.position = levelCamPos.position;
		}
	}

	private void ICybtn1(ref POINTER_INFO ptr)
	{
		if (ptr.evt == POINTER_INFO.INPUT_EVENT.PRESS)
		{
			scScript.s2Source.Play();
			onoffA = false;
			if (weapon1 != 0)
			{
				StartCoroutine(warnM1());
			}
			else if (moneyC >= 30 && weapon1 == 0)
			{
				moneyC -= 30;
				ES2.Save(moneyC, "file.es?encrypt=true&password=enMoney");
				PreviewLabs.PlayerPrefs.SetInt("w1", 2);
				PreviewLabs.PlayerPrefs.Flush();
				weapon1 = 2;
			}
			else if (moneyC < 30 && weapon1 == 0)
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
			scScript.s2Source.Play();
			onoffA = false;
			if (weapon2 != 0)
			{
				StartCoroutine(warnM1());
			}
			else if (moneyC >= 50 && weapon2 == 0)
			{
				moneyC -= 50;
				ES2.Save(moneyC, "file.es?encrypt=true&password=enMoney");
				PreviewLabs.PlayerPrefs.SetInt("w2", 2);
				PreviewLabs.PlayerPrefs.Flush();
				weapon2 = 2;
			}
			else if (moneyC < 50 && weapon2 == 0)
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
			scScript.s2Source.Play();
			onoffA = false;
			if (weapon3 != 0)
			{
				StartCoroutine(warnM1());
			}
			else if (moneyC >= 100 && weapon3 == 0)
			{
				moneyC -= 100;
				ES2.Save(moneyC, "file.es?encrypt=true&password=enMoney");
				PreviewLabs.PlayerPrefs.SetInt("w3", 2);
				PreviewLabs.PlayerPrefs.Flush();
				weapon3 = 2;
			}
			else if (moneyC < 100 && weapon3 == 0)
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
			scScript.s2Source.Play();
			onoffA = false;
			if (weapon4 != 0)
			{
				StartCoroutine(warnM1());
			}
			else if (moneyC >= 100 && weapon4 == 0)
			{
				moneyC -= 100;
				ES2.Save(moneyC, "file.es?encrypt=true&password=enMoney");
				PreviewLabs.PlayerPrefs.SetInt("w4", 2);
				PreviewLabs.PlayerPrefs.Flush();
				weapon4 = 2;
			}
			else if (moneyC < 100 && weapon4 == 0)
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
			scScript.s2Source.Play();
			onoffA = false;
			if (weapon5 != 0)
			{
				StartCoroutine(warnM1());
			}
			else if (moneyC >= 50 && weapon5 == 0)
			{
				moneyC -= 50;
				ES2.Save(moneyC, "file.es?encrypt=true&password=enMoney");
				PreviewLabs.PlayerPrefs.SetInt("w5", 2);
				PreviewLabs.PlayerPrefs.Flush();
				weapon5 = 2;
			}
			else if (moneyC < 50 && weapon5 == 0)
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
			scScript.s2Source.Play();
			onoffA = false;
			if (playerE != 0)
			{
				StartCoroutine(warnM1());
			}
			else if (moneyC >= 200 && playerE == 0)
			{
				moneyC -= 200;
				ES2.Save(moneyC, "file.es?encrypt=true&password=enMoney");
				PreviewLabs.PlayerPrefs.SetInt("energy", 1);
				PreviewLabs.PlayerPrefs.Flush();
				playerE = 1;
			}
			else if (moneyC < 200 && playerE == 0)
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
			scScript.s2Source.Play();
			onoffA = false;
			if (weapon1 == 1 || weapon1 == 3)
			{
				StartCoroutine(warnM1());
			}
			else if (moneyC >= 500 && (weapon1 == 0 || weapon1 == 2))
			{
				moneyC -= 500;
				ES2.Save(moneyC, "file.es?encrypt=true&password=enMoney");
				PreviewLabs.PlayerPrefs.SetInt("w1", 3);
				PreviewLabs.PlayerPrefs.Flush();
				weapon1 = 3;
			}
			else if (moneyC < 500 && (weapon1 == 0 || weapon1 == 2))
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
			scScript.s2Source.Play();
			onoffA = false;
			if (weapon2 == 1 || weapon2 == 3)
			{
				StartCoroutine(warnM1());
			}
			else if (moneyC >= 500 && (weapon2 == 0 || weapon2 == 2))
			{
				moneyC -= 500;
				ES2.Save(moneyC, "file.es?encrypt=true&password=enMoney");
				PreviewLabs.PlayerPrefs.SetInt("w2", 3);
				PreviewLabs.PlayerPrefs.Flush();
				weapon2 = 3;
			}
			else if (moneyC < 500 && (weapon2 == 0 || weapon2 == 2))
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
			scScript.s2Source.Play();
			onoffA = false;
			if (weapon3 == 1 || weapon3 == 3)
			{
				StartCoroutine(warnM1());
			}
			else if (moneyC >= 700 && (weapon3 == 0 || weapon3 == 2))
			{
				moneyC -= 700;
				ES2.Save(moneyC, "file.es?encrypt=true&password=enMoney");
				PreviewLabs.PlayerPrefs.SetInt("w3", 3);
				PreviewLabs.PlayerPrefs.Flush();
				weapon3 = 3;
			}
			else if (moneyC < 700 && (weapon3 == 0 || weapon3 == 2))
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
			scScript.s2Source.Play();
			onoffA = false;
			if (weapon4 == 1 || weapon4 == 3)
			{
				StartCoroutine(warnM1());
			}
			else if (moneyC >= 700 && (weapon4 == 0 || weapon4 == 2))
			{
				moneyC -= 700;
				ES2.Save(moneyC, "file.es?encrypt=true&password=enMoney");
				PreviewLabs.PlayerPrefs.SetInt("w4", 3);
				PreviewLabs.PlayerPrefs.Flush();
				weapon4 = 3;
			}
			else if (moneyC < 700 && (weapon4 == 0 || weapon4 == 2))
			{
				StartCoroutine(warnM2());
			}
			table10.transform.position = new Vector3(0f, -500f, -7f);
		}
	}

	private void ICybtn11(ref POINTER_INFO ptr)
	{
		if (ptr.evt == POINTER_INFO.INPUT_EVENT.PRESS)
		{
			scScript.s2Source.Play();
			onoffA = false;
			if (weapon5 == 1 || weapon5 == 3)
			{
				StartCoroutine(warnM1());
			}
			else if (moneyC >= 500 && (weapon5 == 0 || weapon5 == 2))
			{
				moneyC -= 500;
				ES2.Save(moneyC, "file.es?encrypt=true&password=enMoney");
				PreviewLabs.PlayerPrefs.SetInt("w5", 3);
				PreviewLabs.PlayerPrefs.Flush();
				weapon5 = 3;
			}
			else if (moneyC < 500 && (weapon5 == 0 || weapon5 == 2))
			{
				StartCoroutine(warnM2());
			}
			table11.transform.position = new Vector3(0f, -500f, -7f);
		}
	}

	private void ICybtn12(ref POINTER_INFO ptr)
	{
		if (ptr.evt == POINTER_INFO.INPUT_EVENT.PRESS)
		{
			scScript.s2Source.Play();
			onoffA = false;
			if (playerE == 2 || playerE == 3)
			{
				StartCoroutine(warnM1());
			}
			else if (moneyC >= 700 && (playerE == 0 || playerE == 1))
			{
				moneyC -= 700;
				ES2.Save(moneyC, "file.es?encrypt=true&password=enMoney");
				PreviewLabs.PlayerPrefs.SetInt("energy", 2);
				PreviewLabs.PlayerPrefs.Flush();
				playerE = 2;
			}
			else if (moneyC < 700 && (playerE == 0 || playerE == 1))
			{
				StartCoroutine(warnM2());
			}
			table12.transform.position = new Vector3(0f, -500f, -7f);
		}
	}

	private void ICybtn13(ref POINTER_INFO ptr)
	{
		if (ptr.evt == POINTER_INFO.INPUT_EVENT.PRESS)
		{
			scScript.s2Source.Play();
			onoffA = false;
			if (playerE == 3)
			{
				StartCoroutine(warnM1());
			}
			else if (moneyC >= 900 && playerE != 3)
			{
				moneyC -= 900;
				ES2.Save(moneyC, "file.es?encrypt=true&password=enMoney");
				PreviewLabs.PlayerPrefs.SetInt("energy", 3);
				PreviewLabs.PlayerPrefs.Flush();
				playerE = 3;
			}
			else if (moneyC < 900 && playerE != 3)
			{
				StartCoroutine(warnM2());
			}
			table13.transform.position = new Vector3(0f, -500f, -7f);
		}
	}

	private void ICybtn14(ref POINTER_INFO ptr)
	{
		if (ptr.evt == POINTER_INFO.INPUT_EVENT.PRESS)
		{
			scScript.s2Source.Play();
			onoffA = false;
			if (weapon1 == 1)
			{
				StartCoroutine(warnM1());
			}
			else if (moneyC >= 1500 && weapon1 != 1)
			{
				moneyC -= 1500;
				ES2.Save(moneyC, "file.es?encrypt=true&password=enMoney");
				PreviewLabs.PlayerPrefs.SetInt("w1", 1);
				PreviewLabs.PlayerPrefs.Flush();
				weapon1 = 1;
			}
			else if (moneyC < 1500 && weapon1 != 1)
			{
				StartCoroutine(warnM2());
			}
			table14.transform.position = new Vector3(0f, -500f, -7f);
		}
	}

	private void ICybtn15(ref POINTER_INFO ptr)
	{
		if (ptr.evt == POINTER_INFO.INPUT_EVENT.PRESS)
		{
			scScript.s2Source.Play();
			onoffA = false;
			if (weapon2 == 1)
			{
				StartCoroutine(warnM1());
			}
			else if (moneyC >= 1500 && weapon2 != 1)
			{
				moneyC -= 1500;
				ES2.Save(moneyC, "file.es?encrypt=true&password=enMoney");
				PreviewLabs.PlayerPrefs.SetInt("w2", 1);
				PreviewLabs.PlayerPrefs.Flush();
				weapon2 = 1;
			}
			else if (moneyC < 1500 && weapon2 != 1)
			{
				StartCoroutine(warnM2());
			}
			table15.transform.position = new Vector3(0f, -500f, -7f);
		}
	}

	private void ICybtn16(ref POINTER_INFO ptr)
	{
		if (ptr.evt == POINTER_INFO.INPUT_EVENT.PRESS)
		{
			scScript.s2Source.Play();
			onoffA = false;
			if (weapon3 == 1)
			{
				StartCoroutine(warnM1());
			}
			else if (moneyC >= 1500 && weapon3 != 1)
			{
				moneyC -= 1500;
				ES2.Save(moneyC, "file.es?encrypt=true&password=enMoney");
				PreviewLabs.PlayerPrefs.SetInt("w3", 1);
				PreviewLabs.PlayerPrefs.Flush();
				weapon3 = 1;
			}
			else if (moneyC < 1500 && weapon3 != 1)
			{
				StartCoroutine(warnM2());
			}
			table16.transform.position = new Vector3(0f, -500f, -7f);
		}
	}

	private void ICybtn17(ref POINTER_INFO ptr)
	{
		if (ptr.evt == POINTER_INFO.INPUT_EVENT.PRESS)
		{
			scScript.s2Source.Play();
			onoffA = false;
			if (weapon4 == 1)
			{
				StartCoroutine(warnM1());
			}
			else if (moneyC >= 1500 && weapon4 != 1)
			{
				moneyC -= 1500;
				ES2.Save(moneyC, "file.es?encrypt=true&password=enMoney");
				PreviewLabs.PlayerPrefs.SetInt("w4", 1);
				PreviewLabs.PlayerPrefs.Flush();
				weapon4 = 1;
			}
			else if (moneyC < 1500 && weapon4 != 1)
			{
				StartCoroutine(warnM2());
			}
			table17.transform.position = new Vector3(0f, -500f, -7f);
		}
	}

	private void ICybtn18(ref POINTER_INFO ptr)
	{
		if (ptr.evt == POINTER_INFO.INPUT_EVENT.PRESS)
		{
			scScript.s2Source.Play();
			onoffA = false;
			if (weapon5 == 1)
			{
				StartCoroutine(warnM1());
			}
			else if (moneyC >= 1500 && weapon5 != 1)
			{
				moneyC -= 1500;
				ES2.Save(moneyC, "file.es?encrypt=true&password=enMoney");
				PreviewLabs.PlayerPrefs.SetInt("w5", 1);
				PreviewLabs.PlayerPrefs.Flush();
				weapon5 = 1;
			}
			else if (moneyC < 1500 && weapon5 != 1)
			{
				StartCoroutine(warnM2());
			}
			table18.transform.position = new Vector3(0f, -500f, -7f);
		}
	}

	private void ICybtn19(ref POINTER_INFO ptr)
	{
		if (ptr.evt == POINTER_INFO.INPUT_EVENT.PRESS)
		{
			scScript.s2Source.Play();
			onoffA = false;
			if (weapon6 == 1)
			{
				StartCoroutine(warnM1());
			}
			else if (moneyC >= 1500 && weapon6 != 1)
			{
				moneyC -= 1500;
				ES2.Save(moneyC, "file.es?encrypt=true&password=enMoney");
				PreviewLabs.PlayerPrefs.SetInt("w6", 1);
				PreviewLabs.PlayerPrefs.Flush();
				weapon6 = 1;
			}
			else if (moneyC < 1500 && weapon6 != 1)
			{
				StartCoroutine(warnM2());
			}
			table19.transform.position = new Vector3(0f, -500f, -7f);
		}
	}

	private void ICybtn20(ref POINTER_INFO ptr)
	{
		if (ptr.evt == POINTER_INFO.INPUT_EVENT.PRESS)
		{
			scScript.s2Source.Play();
			onoffA = false;
			if (weapon7 == 1)
			{
				StartCoroutine(warnM1());
			}
			else if (moneyC >= 1500 && weapon7 != 1)
			{
				moneyC -= 1500;
				ES2.Save(moneyC, "file.es?encrypt=true&password=enMoney");
				PreviewLabs.PlayerPrefs.SetInt("w7", 1);
				PreviewLabs.PlayerPrefs.Flush();
				weapon7 = 1;
			}
			else if (moneyC < 1500 && weapon7 != 1)
			{
				StartCoroutine(warnM2());
			}
			table20.transform.position = new Vector3(0f, -500f, -7f);
		}
	}

	private void ICybtn21(ref POINTER_INFO ptr)
	{
		if (ptr.evt == POINTER_INFO.INPUT_EVENT.PRESS)
		{
			scScript.s2Source.Play();
			onoffA = false;
			if (weapon8 == 1)
			{
				StartCoroutine(warnM1());
			}
			else if (moneyC >= 1500 && weapon8 != 1)
			{
				moneyC -= 1500;
				ES2.Save(moneyC, "file.es?encrypt=true&password=enMoney");
				PreviewLabs.PlayerPrefs.SetInt("w8", 1);
				PreviewLabs.PlayerPrefs.Flush();
				weapon8 = 1;
			}
			else if (moneyC < 1500 && weapon8 != 1)
			{
				StartCoroutine(warnM2());
			}
			table21.transform.position = new Vector3(0f, -500f, -7f);
		}
	}

	private void ICybtn22(ref POINTER_INFO ptr)
	{
		if (ptr.evt == POINTER_INFO.INPUT_EVENT.PRESS)
		{
			scScript.s2Source.Play();
			onoffA = false;
			if (weapon9 == 1)
			{
				StartCoroutine(warnM1());
			}
			else if (moneyC >= 1500 && weapon9 != 1)
			{
				moneyC -= 1500;
				ES2.Save(moneyC, "file.es?encrypt=true&password=enMoney");
				PreviewLabs.PlayerPrefs.SetInt("w9", 1);
				PreviewLabs.PlayerPrefs.Flush();
				weapon9 = 1;
			}
			else if (moneyC < 1500 && weapon9 != 1)
			{
				StartCoroutine(warnM2());
			}
			table22.transform.position = new Vector3(0f, -500f, -7f);
		}
	}

	private void ICybtn23(ref POINTER_INFO ptr)
	{
		if (ptr.evt == POINTER_INFO.INPUT_EVENT.PRESS)
		{
			scScript.s2Source.Play();
			onoffA = false;
			standBy = 1;
			GoogleIAB.purchaseProduct("com.bigair.fbengolden1", "payload that gets stored and returned");
			table23.transform.position = new Vector3(0f, -500f, -7f);
		}
	}

	private void ICybtn24(ref POINTER_INFO ptr)
	{
		if (ptr.evt == POINTER_INFO.INPUT_EVENT.PRESS)
		{
			scScript.s2Source.Play();
			onoffA = false;
			standBy = 2;
			GoogleIAB.purchaseProduct("com.bigair.fbengolden2", "payload that gets stored and returned");
			table24.transform.position = new Vector3(0f, -500f, -7f);
		}
	}

	private void ICybtn25(ref POINTER_INFO ptr)
	{
		if (ptr.evt == POINTER_INFO.INPUT_EVENT.PRESS)
		{
			scScript.s2Source.Play();
			onoffA = false;
			standBy = 3;
			GoogleIAB.purchaseProduct("com.bigair.fbengolden3", "payload that gets stored and returned");
			table25.transform.position = new Vector3(0f, -500f, -7f);
		}
	}

	private void ICybtn26(ref POINTER_INFO ptr)
	{
		if (ptr.evt == POINTER_INFO.INPUT_EVENT.PRESS)
		{
			scScript.s2Source.Play();
			onoffA = false;
			if (stageKey == 1)
			{
				StartCoroutine(warnM1());
			}
			else if (moneyC >= 300 && stageKey != 1)
			{
				moneyC -= 300;
				ES2.Save(moneyC, "file.es?encrypt=true&password=enMoney");
				PreviewLabs.PlayerPrefs.SetInt("openall", 1);
				PreviewLabs.PlayerPrefs.Flush();
				stageKey = 1;
				keyOn = 1;
				levelSC.stageOpen();
			}
			else if (moneyC < 300 && stageKey != 1)
			{
				StartCoroutine(warnM2());
			}
			table26.transform.position = new Vector3(0f, -500f, -7f);
		}
	}

	private void ICybtn27(ref POINTER_INFO ptr)
	{
		if (ptr.evt == POINTER_INFO.INPUT_EVENT.PRESS)
		{
			scScript.s2Source.Play();
			onoffA = false;
			if (weapon0 != 0)
			{
				StartCoroutine(warnM1());
			}
			else if (moneyC >= 300 && weapon0 == 0)
			{
				moneyC -= 300;
				ES2.Save(moneyC, "file.es?encrypt=true&password=enMoney");
				PreviewLabs.PlayerPrefs.SetInt("w0", 2);
				PreviewLabs.PlayerPrefs.Flush();
				weapon0 = 2;
			}
			else if (moneyC < 300 && weapon0 == 0)
			{
				StartCoroutine(warnM2());
			}
			table27.transform.position = new Vector3(0f, -500f, -7f);
		}
	}

	private void ICybtn28(ref POINTER_INFO ptr)
	{
		if (ptr.evt == POINTER_INFO.INPUT_EVENT.PRESS)
		{
			scScript.s2Source.Play();
			onoffA = false;
			if (weapon0 == 1)
			{
				StartCoroutine(warnM1());
			}
			else if (moneyC >= 1000 && weapon0 != 1)
			{
				moneyC -= 1000;
				ES2.Save(moneyC, "file.es?encrypt=true&password=enMoney");
				PreviewLabs.PlayerPrefs.SetInt("w0", 1);
				PreviewLabs.PlayerPrefs.Flush();
				weapon0 = 1;
			}
			else if (moneyC < 1000 && weapon0 != 1)
			{
				StartCoroutine(warnM2());
			}
			table28.transform.position = new Vector3(0f, -500f, -7f);
		}
	}

	private void ICbbtn1(ref POINTER_INFO ptr)
	{
		if (ptr.evt == POINTER_INFO.INPUT_EVENT.PRESS)
		{
			scScript.s2Source.Play();
			table1.transform.position = new Vector3(0f, -500f, -7f);
			onoffA = false;
		}
	}

	private void ICbbtn2(ref POINTER_INFO ptr)
	{
		if (ptr.evt == POINTER_INFO.INPUT_EVENT.PRESS)
		{
			scScript.s2Source.Play();
			table2.transform.position = new Vector3(0f, -500f, -7f);
			onoffA = false;
		}
	}

	private void ICbbtn3(ref POINTER_INFO ptr)
	{
		if (ptr.evt == POINTER_INFO.INPUT_EVENT.PRESS)
		{
			scScript.s2Source.Play();
			table3.transform.position = new Vector3(0f, -500f, -7f);
			onoffA = false;
		}
	}

	private void ICbbtn4(ref POINTER_INFO ptr)
	{
		if (ptr.evt == POINTER_INFO.INPUT_EVENT.PRESS)
		{
			scScript.s2Source.Play();
			table4.transform.position = new Vector3(0f, -500f, -7f);
			onoffA = false;
		}
	}

	private void ICbbtn5(ref POINTER_INFO ptr)
	{
		if (ptr.evt == POINTER_INFO.INPUT_EVENT.PRESS)
		{
			scScript.s2Source.Play();
			table5.transform.position = new Vector3(0f, -500f, -7f);
			onoffA = false;
		}
	}

	private void ICbbtn6(ref POINTER_INFO ptr)
	{
		if (ptr.evt == POINTER_INFO.INPUT_EVENT.PRESS)
		{
			scScript.s2Source.Play();
			table6.transform.position = new Vector3(0f, -500f, -7f);
			onoffA = false;
		}
	}

	private void ICbbtn7(ref POINTER_INFO ptr)
	{
		if (ptr.evt == POINTER_INFO.INPUT_EVENT.PRESS)
		{
			scScript.s2Source.Play();
			table7.transform.position = new Vector3(0f, -500f, -7f);
			onoffA = false;
		}
	}

	private void ICbbtn8(ref POINTER_INFO ptr)
	{
		if (ptr.evt == POINTER_INFO.INPUT_EVENT.PRESS)
		{
			scScript.s2Source.Play();
			table8.transform.position = new Vector3(0f, -500f, -7f);
			onoffA = false;
		}
	}

	private void ICbbtn9(ref POINTER_INFO ptr)
	{
		if (ptr.evt == POINTER_INFO.INPUT_EVENT.PRESS)
		{
			scScript.s2Source.Play();
			table9.transform.position = new Vector3(0f, -500f, -7f);
			onoffA = false;
		}
	}

	private void ICbbtn10(ref POINTER_INFO ptr)
	{
		if (ptr.evt == POINTER_INFO.INPUT_EVENT.PRESS)
		{
			scScript.s2Source.Play();
			table10.transform.position = new Vector3(0f, -500f, -7f);
			onoffA = false;
		}
	}

	private void ICbbtn11(ref POINTER_INFO ptr)
	{
		if (ptr.evt == POINTER_INFO.INPUT_EVENT.PRESS)
		{
			scScript.s2Source.Play();
			table11.transform.position = new Vector3(0f, -500f, -7f);
			onoffA = false;
		}
	}

	private void ICbbtn12(ref POINTER_INFO ptr)
	{
		if (ptr.evt == POINTER_INFO.INPUT_EVENT.PRESS)
		{
			scScript.s2Source.Play();
			table12.transform.position = new Vector3(0f, -500f, -7f);
			onoffA = false;
		}
	}

	private void ICbbtn13(ref POINTER_INFO ptr)
	{
		if (ptr.evt == POINTER_INFO.INPUT_EVENT.PRESS)
		{
			scScript.s2Source.Play();
			table13.transform.position = new Vector3(0f, -500f, -7f);
			onoffA = false;
		}
	}

	private void ICbbtn14(ref POINTER_INFO ptr)
	{
		if (ptr.evt == POINTER_INFO.INPUT_EVENT.PRESS)
		{
			scScript.s2Source.Play();
			table14.transform.position = new Vector3(0f, -500f, -7f);
			onoffA = false;
		}
	}

	private void ICbbtn15(ref POINTER_INFO ptr)
	{
		if (ptr.evt == POINTER_INFO.INPUT_EVENT.PRESS)
		{
			scScript.s2Source.Play();
			table15.transform.position = new Vector3(0f, -500f, -7f);
			onoffA = false;
		}
	}

	private void ICbbtn16(ref POINTER_INFO ptr)
	{
		if (ptr.evt == POINTER_INFO.INPUT_EVENT.PRESS)
		{
			scScript.s2Source.Play();
			table16.transform.position = new Vector3(0f, -500f, -7f);
			onoffA = false;
		}
	}

	private void ICbbtn17(ref POINTER_INFO ptr)
	{
		if (ptr.evt == POINTER_INFO.INPUT_EVENT.PRESS)
		{
			scScript.s2Source.Play();
			table17.transform.position = new Vector3(0f, -500f, -7f);
			onoffA = false;
		}
	}

	private void ICbbtn18(ref POINTER_INFO ptr)
	{
		if (ptr.evt == POINTER_INFO.INPUT_EVENT.PRESS)
		{
			scScript.s2Source.Play();
			table18.transform.position = new Vector3(0f, -500f, -7f);
			onoffA = false;
		}
	}

	private void ICbbtn19(ref POINTER_INFO ptr)
	{
		if (ptr.evt == POINTER_INFO.INPUT_EVENT.PRESS)
		{
			scScript.s2Source.Play();
			table19.transform.position = new Vector3(0f, -500f, -7f);
			onoffA = false;
		}
	}

	private void ICbbtn20(ref POINTER_INFO ptr)
	{
		if (ptr.evt == POINTER_INFO.INPUT_EVENT.PRESS)
		{
			scScript.s2Source.Play();
			table20.transform.position = new Vector3(0f, -500f, -7f);
			onoffA = false;
		}
	}

	private void ICbbtn21(ref POINTER_INFO ptr)
	{
		if (ptr.evt == POINTER_INFO.INPUT_EVENT.PRESS)
		{
			scScript.s2Source.Play();
			table21.transform.position = new Vector3(0f, -500f, -7f);
			onoffA = false;
		}
	}

	private void ICbbtn22(ref POINTER_INFO ptr)
	{
		if (ptr.evt == POINTER_INFO.INPUT_EVENT.PRESS)
		{
			scScript.s2Source.Play();
			table22.transform.position = new Vector3(0f, -500f, -7f);
			onoffA = false;
		}
	}

	private void ICbbtn23(ref POINTER_INFO ptr)
	{
		if (ptr.evt == POINTER_INFO.INPUT_EVENT.PRESS)
		{
			scScript.s2Source.Play();
			table23.transform.position = new Vector3(0f, -500f, -7f);
			onoffA = false;
		}
	}

	private void ICbbtn24(ref POINTER_INFO ptr)
	{
		if (ptr.evt == POINTER_INFO.INPUT_EVENT.PRESS)
		{
			scScript.s2Source.Play();
			table24.transform.position = new Vector3(0f, -500f, -7f);
			onoffA = false;
		}
	}

	private void ICbbtn25(ref POINTER_INFO ptr)
	{
		if (ptr.evt == POINTER_INFO.INPUT_EVENT.PRESS)
		{
			scScript.s2Source.Play();
			table25.transform.position = new Vector3(0f, -500f, -7f);
			onoffA = false;
		}
	}

	private void ICbbtn26(ref POINTER_INFO ptr)
	{
		if (ptr.evt == POINTER_INFO.INPUT_EVENT.PRESS)
		{
			scScript.s2Source.Play();
			table26.transform.position = new Vector3(0f, -500f, -7f);
			onoffA = false;
		}
	}

	private void ICbbtn27(ref POINTER_INFO ptr)
	{
		if (ptr.evt == POINTER_INFO.INPUT_EVENT.PRESS)
		{
			scScript.s2Source.Play();
			table27.transform.position = new Vector3(0f, -500f, -7f);
			onoffA = false;
		}
	}

	private void ICbbtn28(ref POINTER_INFO ptr)
	{
		if (ptr.evt == POINTER_INFO.INPUT_EVENT.PRESS)
		{
			scScript.s2Source.Play();
			table28.transform.position = new Vector3(0f, -500f, -7f);
			onoffA = false;
		}
	}

	private IEnumerator warnM1()
	{
		warning1.transform.position = new Vector3(7000f, 1f, -7f);
		yield return new WaitForSeconds(1f);
		warning1.transform.position = new Vector3(0f, -500f, -7f);
	}

	private IEnumerator warnM2()
	{
		warning2.transform.position = new Vector3(7000f, 1f, -7f);
		yield return new WaitForSeconds(1f);
		warning2.transform.position = new Vector3(0f, -500f, -7f);
	}

	public void resetEqmt()
	{
		PreviewLabs.PlayerPrefs.SetInt("w1", 0);
		PreviewLabs.PlayerPrefs.SetInt("w2", 0);
		PreviewLabs.PlayerPrefs.SetInt("w3", 0);
		PreviewLabs.PlayerPrefs.SetInt("w4", 0);
		PreviewLabs.PlayerPrefs.SetInt("w5", 0);
		PreviewLabs.PlayerPrefs.SetInt("w6", 0);
		PreviewLabs.PlayerPrefs.SetInt("w7", 0);
		PreviewLabs.PlayerPrefs.SetInt("w8", 0);
		PreviewLabs.PlayerPrefs.SetInt("w9", 0);
		PreviewLabs.PlayerPrefs.SetInt("energy", 0);
		PreviewLabs.PlayerPrefs.SetInt("money", 0);
		PreviewLabs.PlayerPrefs.SetInt("openall", 0);
		PreviewLabs.PlayerPrefs.Flush();
	}
}
