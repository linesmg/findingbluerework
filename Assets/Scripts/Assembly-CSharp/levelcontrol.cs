using PreviewLabs;
using UnityEngine;

public class levelcontrol : MonoBehaviour
{
	public bool onoffA;

	public int exIndex;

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

	public UIButton shopbutton;

	public UIButton gomainBtn;

	public UIButton buyfullBtn;

	public UIRadioBtn level1;

	public UIRadioBtn level2;

	public UIRadioBtn level3;

	public UIRadioBtn level4;

	public UIRadioBtn level5;

	public UIRadioBtn level6;

	public UIRadioBtn level7;

	public UIRadioBtn level8;

	public UIRadioBtn level9;

	public UIRadioBtn level10;

	public UIButton backbutton1;

	public UIButton backbutton2;

	public UIButton backbutton3;

	public UIButton backbutton4;

	public UIButton backbutton5;

	public UIButton backbutton6;

	public UIButton backbutton7;

	public UIButton backbutton8;

	public UIButton backbutton9;

	public UIButton backbutton10;

	public UIButton stage11;

	public UIButton stage12;

	public UIButton stage13;

	public UIButton stage14;

	public UIButton stage15;

	public UIButton stage16;

	public UIButton stage21;

	public UIButton stage22;

	public UIButton stage23;

	public UIButton stage24;

	public UIButton stage25;

	public UIButton stage26;

	public UIButton stage31;

	public UIButton stage32;

	public UIButton stage33;

	public UIButton stage34;

	public UIButton stage35;

	public UIButton stage36;

	public UIButton stage41;

	public UIButton stage42;

	public UIButton stage43;

	public UIButton stage44;

	public UIButton stage45;

	public UIButton stage46;

	public UIButton stage51;

	public UIButton stage52;

	public UIButton stage53;

	public UIButton stage54;

	public UIButton stage55;

	public UIButton stage56;

	public UIButton stage61;

	public UIButton stage62;

	public UIButton stage63;

	public UIButton stage64;

	public UIButton stage65;

	public UIButton stage66;

	public UIButton stage71;

	public UIButton stage72;

	public UIButton stage73;

	public UIButton stage74;

	public UIButton stage75;

	public UIButton stage76;

	public UIButton stage81;

	public UIButton stage82;

	public UIButton stage83;

	public UIButton stage84;

	public UIButton stage85;

	public UIButton stage86;

	public UIButton stage91;

	public UIButton stage92;

	public UIButton stage93;

	public UIButton stage94;

	public UIButton stage95;

	public UIButton stage96;

	public UIButton stage101;

	public UIButton stage102;

	public UIButton stage103;

	public UIButton stage104;

	public UIButton stage105;

	public UIButton stage106;

	public int stagescore11;

	public int stagescore12;

	public int stagescore13;

	public int stagescore14;

	public int stagescore15;

	public int stagescore16;

	public int stagescore21;

	public int stagescore22;

	public int stagescore23;

	public int stagescore24;

	public int stagescore25;

	public int stagescore26;

	public int stagescore31;

	public int stagescore32;

	public int stagescore33;

	public int stagescore34;

	public int stagescore35;

	public int stagescore36;

	public int stagescore41;

	public int stagescore42;

	public int stagescore43;

	public int stagescore44;

	public int stagescore45;

	public int stagescore46;

	public int stagescore51;

	public int stagescore52;

	public int stagescore53;

	public int stagescore54;

	public int stagescore55;

	public int stagescore56;

	public int stagescore61;

	public int stagescore62;

	public int stagescore63;

	public int stagescore64;

	public int stagescore65;

	public int stagescore66;

	public int stagescore71;

	public int stagescore72;

	public int stagescore73;

	public int stagescore74;

	public int stagescore75;

	public int stagescore76;

	public int stagescore81;

	public int stagescore82;

	public int stagescore83;

	public int stagescore84;

	public int stagescore85;

	public int stagescore86;

	public int stagescore91;

	public int stagescore92;

	public int stagescore93;

	public int stagescore94;

	public int stagescore95;

	public int stagescore96;

	public int stagescore101;

	public int stagescore102;

	public int stagescore103;

	public int stagescore104;

	public int stagescore105;

	public int stagescore106;

	private void Start()
	{
		stage11.AddInputDelegate(ICstage11);
		stage12.AddInputDelegate(ICstage12);
		stage13.AddInputDelegate(ICstage13);
		stage14.AddInputDelegate(ICstage14);
		stage15.AddInputDelegate(ICstage15);
		stage16.AddInputDelegate(ICstage16);
		stage21.AddInputDelegate(ICstage21);
		stage22.AddInputDelegate(ICstage22);
		stage23.AddInputDelegate(ICstage23);
		stage24.AddInputDelegate(ICstage24);
		stage25.AddInputDelegate(ICstage25);
		stage26.AddInputDelegate(ICstage26);
		stage31.AddInputDelegate(ICstage31);
		stage32.AddInputDelegate(ICstage32);
		stage33.AddInputDelegate(ICstage33);
		stage34.AddInputDelegate(ICstage34);
		stage35.AddInputDelegate(ICstage35);
		stage36.AddInputDelegate(ICstage36);
		stage41.AddInputDelegate(ICstage41);
		stage42.AddInputDelegate(ICstage42);
		stage43.AddInputDelegate(ICstage43);
		stage44.AddInputDelegate(ICstage44);
		stage45.AddInputDelegate(ICstage45);
		stage46.AddInputDelegate(ICstage46);
		stage51.AddInputDelegate(ICstage51);
		stage52.AddInputDelegate(ICstage52);
		stage53.AddInputDelegate(ICstage53);
		stage54.AddInputDelegate(ICstage54);
		stage55.AddInputDelegate(ICstage55);
		stage56.AddInputDelegate(ICstage56);
		stage61.AddInputDelegate(ICstage61);
		stage62.AddInputDelegate(ICstage62);
		stage63.AddInputDelegate(ICstage63);
		stage64.AddInputDelegate(ICstage64);
		stage65.AddInputDelegate(ICstage65);
		stage66.AddInputDelegate(ICstage66);
		stage71.AddInputDelegate(ICstage71);
		stage72.AddInputDelegate(ICstage72);
		stage73.AddInputDelegate(ICstage73);
		stage74.AddInputDelegate(ICstage74);
		stage75.AddInputDelegate(ICstage75);
		stage76.AddInputDelegate(ICstage76);
		stage81.AddInputDelegate(ICstage81);
		stage82.AddInputDelegate(ICstage82);
		stage83.AddInputDelegate(ICstage83);
		stage84.AddInputDelegate(ICstage84);
		stage85.AddInputDelegate(ICstage85);
		stage86.AddInputDelegate(ICstage86);
		stage91.AddInputDelegate(ICstage91);
		stage92.AddInputDelegate(ICstage92);
		stage93.AddInputDelegate(ICstage93);
		stage94.AddInputDelegate(ICstage94);
		stage95.AddInputDelegate(ICstage95);
		stage96.AddInputDelegate(ICstage96);
		stage101.AddInputDelegate(ICstage101);
		stage102.AddInputDelegate(ICstage102);
		stage103.AddInputDelegate(ICstage103);
		stage104.AddInputDelegate(ICstage104);
		stage105.AddInputDelegate(ICstage105);
		stage106.AddInputDelegate(ICstage106);
		shopbutton.AddInputDelegate(ICshop);
		gomainBtn.AddInputDelegate(ICgomain);
		buyfullBtn.AddInputDelegate(ICbuyfull);
		level1.AddInputDelegate(ICLevelBtn1);
		level2.AddInputDelegate(ICLevelBtn2);
		level3.AddInputDelegate(ICLevelBtn3);
		level4.AddInputDelegate(ICLevelBtn4);
		level5.AddInputDelegate(ICLevelBtn5);
		level6.AddInputDelegate(ICLevelBtn6);
		level7.AddInputDelegate(ICLevelBtn7);
		level8.AddInputDelegate(ICLevelBtn8);
		level9.AddInputDelegate(ICLevelBtn9);
		level10.AddInputDelegate(ICLevelBtn10);
		backbutton1.AddInputDelegate(ICbbtn1);
		backbutton2.AddInputDelegate(ICbbtn2);
		backbutton3.AddInputDelegate(ICbbtn3);
		backbutton4.AddInputDelegate(ICbbtn4);
		backbutton5.AddInputDelegate(ICbbtn5);
		backbutton6.AddInputDelegate(ICbbtn6);
		backbutton7.AddInputDelegate(ICbbtn7);
		backbutton8.AddInputDelegate(ICbbtn8);
		backbutton9.AddInputDelegate(ICbbtn9);
		backbutton10.AddInputDelegate(ICbbtn10);
		stagescore11 = PreviewLabs.PlayerPrefs.GetInt("hiscore11");
		stagescore12 = PreviewLabs.PlayerPrefs.GetInt("hiscore12");
		stagescore13 = PreviewLabs.PlayerPrefs.GetInt("hiscore13");
		stagescore14 = PreviewLabs.PlayerPrefs.GetInt("hiscore14");
		stagescore15 = PreviewLabs.PlayerPrefs.GetInt("hiscore15");
		stagescore16 = PreviewLabs.PlayerPrefs.GetInt("hiscore16");
		stagescore21 = PreviewLabs.PlayerPrefs.GetInt("hiscore21");
		stagescore22 = PreviewLabs.PlayerPrefs.GetInt("hiscore22");
		stagescore23 = PreviewLabs.PlayerPrefs.GetInt("hiscore23");
		stagescore24 = PreviewLabs.PlayerPrefs.GetInt("hiscore24");
		stagescore25 = PreviewLabs.PlayerPrefs.GetInt("hiscore25");
		stagescore26 = PreviewLabs.PlayerPrefs.GetInt("hiscore26");
		stagescore31 = PreviewLabs.PlayerPrefs.GetInt("hiscore31");
		stagescore32 = PreviewLabs.PlayerPrefs.GetInt("hiscore32");
		stagescore33 = PreviewLabs.PlayerPrefs.GetInt("hiscore33");
		stagescore34 = PreviewLabs.PlayerPrefs.GetInt("hiscore34");
		stagescore35 = PreviewLabs.PlayerPrefs.GetInt("hiscore35");
		stagescore36 = PreviewLabs.PlayerPrefs.GetInt("hiscore36");
		stagescore41 = PreviewLabs.PlayerPrefs.GetInt("hiscore41");
		stagescore42 = PreviewLabs.PlayerPrefs.GetInt("hiscore42");
		stagescore43 = PreviewLabs.PlayerPrefs.GetInt("hiscore43");
		stagescore44 = PreviewLabs.PlayerPrefs.GetInt("hiscore44");
		stagescore45 = PreviewLabs.PlayerPrefs.GetInt("hiscore45");
		stagescore46 = PreviewLabs.PlayerPrefs.GetInt("hiscore46");
		stagescore51 = PreviewLabs.PlayerPrefs.GetInt("hiscore51");
		stagescore52 = PreviewLabs.PlayerPrefs.GetInt("hiscore52");
		stagescore53 = PreviewLabs.PlayerPrefs.GetInt("hiscore53");
		stagescore54 = PreviewLabs.PlayerPrefs.GetInt("hiscore54");
		stagescore55 = PreviewLabs.PlayerPrefs.GetInt("hiscore55");
		stagescore56 = PreviewLabs.PlayerPrefs.GetInt("hiscore56");
		stagescore61 = PreviewLabs.PlayerPrefs.GetInt("hiscore61");
		stagescore62 = PreviewLabs.PlayerPrefs.GetInt("hiscore62");
		stagescore63 = PreviewLabs.PlayerPrefs.GetInt("hiscore63");
		stagescore64 = PreviewLabs.PlayerPrefs.GetInt("hiscore64");
		stagescore65 = PreviewLabs.PlayerPrefs.GetInt("hiscore65");
		stagescore66 = PreviewLabs.PlayerPrefs.GetInt("hiscore66");
		stagescore71 = PreviewLabs.PlayerPrefs.GetInt("hiscore71");
		stagescore72 = PreviewLabs.PlayerPrefs.GetInt("hiscore72");
		stagescore73 = PreviewLabs.PlayerPrefs.GetInt("hiscore73");
		stagescore74 = PreviewLabs.PlayerPrefs.GetInt("hiscore74");
		stagescore75 = PreviewLabs.PlayerPrefs.GetInt("hiscore75");
		stagescore76 = PreviewLabs.PlayerPrefs.GetInt("hiscore76");
		stagescore81 = PreviewLabs.PlayerPrefs.GetInt("hiscore81");
		stagescore82 = PreviewLabs.PlayerPrefs.GetInt("hiscore82");
		stagescore83 = PreviewLabs.PlayerPrefs.GetInt("hiscore83");
		stagescore84 = PreviewLabs.PlayerPrefs.GetInt("hiscore84");
		stagescore85 = PreviewLabs.PlayerPrefs.GetInt("hiscore85");
		stagescore86 = PreviewLabs.PlayerPrefs.GetInt("hiscore86");
		stagescore91 = PreviewLabs.PlayerPrefs.GetInt("hiscore91");
		stagescore92 = PreviewLabs.PlayerPrefs.GetInt("hiscore92");
		stagescore93 = PreviewLabs.PlayerPrefs.GetInt("hiscore93");
		stagescore94 = PreviewLabs.PlayerPrefs.GetInt("hiscore94");
		stagescore95 = PreviewLabs.PlayerPrefs.GetInt("hiscore95");
		stagescore96 = PreviewLabs.PlayerPrefs.GetInt("hiscore96");
		stagescore101 = PreviewLabs.PlayerPrefs.GetInt("hiscore101");
		stagescore102 = PreviewLabs.PlayerPrefs.GetInt("hiscore102");
		stagescore103 = PreviewLabs.PlayerPrefs.GetInt("hiscore103");
		stagescore104 = PreviewLabs.PlayerPrefs.GetInt("hiscore104");
		stagescore105 = PreviewLabs.PlayerPrefs.GetInt("hiscore105");
		stagescore106 = PreviewLabs.PlayerPrefs.GetInt("hiscore106");
	}

	private void ICLevelBtn1(ref POINTER_INFO ptr)
	{
		if (ptr.evt == POINTER_INFO.INPUT_EVENT.TAP && !onoffA)
		{
			onoffA = true;
			table1.transform.position = new Vector3(0f, 1f, -7f);
			onoffA = false;
		}
	}

	private void ICLevelBtn2(ref POINTER_INFO ptr)
	{
		if (ptr.evt == POINTER_INFO.INPUT_EVENT.TAP && !onoffA)
		{
			onoffA = true;
			if (stagescore15 == 0)
			{
				table2.transform.position = new Vector3(0f, 1f, -7f);
			}
			else
			{
				onoffA = false;
			}
		}
	}

	private void ICLevelBtn3(ref POINTER_INFO ptr)
	{
		if (ptr.evt == POINTER_INFO.INPUT_EVENT.TAP && !onoffA)
		{
			onoffA = true;
			if (stagescore25 == 0)
			{
				table3.transform.position = new Vector3(0f, 1f, -7f);
			}
			else
			{
				onoffA = false;
			}
		}
	}

	private void ICLevelBtn4(ref POINTER_INFO ptr)
	{
		if (ptr.evt == POINTER_INFO.INPUT_EVENT.TAP && !onoffA)
		{
			onoffA = true;
			if (stagescore35 == 0)
			{
				table4.transform.position = new Vector3(0f, 1f, -7f);
			}
			else
			{
				onoffA = false;
			}
		}
	}

	private void ICLevelBtn5(ref POINTER_INFO ptr)
	{
		if (ptr.evt == POINTER_INFO.INPUT_EVENT.TAP && !onoffA)
		{
			onoffA = true;
			if (stagescore45 == 0)
			{
				table5.transform.position = new Vector3(0f, 1f, -7f);
			}
			else
			{
				onoffA = false;
			}
		}
	}

	private void ICLevelBtn6(ref POINTER_INFO ptr)
	{
		if (ptr.evt == POINTER_INFO.INPUT_EVENT.TAP && !onoffA)
		{
			onoffA = true;
			if (stagescore55 == 0)
			{
				table6.transform.position = new Vector3(0f, 1f, -7f);
			}
			else
			{
				onoffA = false;
			}
		}
	}

	private void ICLevelBtn7(ref POINTER_INFO ptr)
	{
		if (ptr.evt == POINTER_INFO.INPUT_EVENT.TAP && !onoffA)
		{
			onoffA = true;
			if (stagescore65 == 0)
			{
				table7.transform.position = new Vector3(0f, 1f, -7f);
			}
			else
			{
				onoffA = false;
			}
		}
	}

	private void ICLevelBtn8(ref POINTER_INFO ptr)
	{
		if (ptr.evt == POINTER_INFO.INPUT_EVENT.TAP && !onoffA)
		{
			onoffA = true;
			if (stagescore75 == 0)
			{
				table8.transform.position = new Vector3(0f, 1f, -7f);
			}
			else
			{
				onoffA = false;
			}
		}
	}

	private void ICLevelBtn9(ref POINTER_INFO ptr)
	{
		if (ptr.evt == POINTER_INFO.INPUT_EVENT.TAP && !onoffA)
		{
			onoffA = true;
			if (stagescore85 == 0)
			{
				table9.transform.position = new Vector3(0f, 1f, -7f);
			}
			else
			{
				onoffA = false;
			}
		}
	}

	private void ICLevelBtn10(ref POINTER_INFO ptr)
	{
		if (ptr.evt == POINTER_INFO.INPUT_EVENT.TAP && !onoffA)
		{
			onoffA = true;
			if (stagescore85 == 0)
			{
				table10.transform.position = new Vector3(0f, 1f, -7f);
			}
			else
			{
				onoffA = false;
			}
		}
	}

	private void ICstage11(ref POINTER_INFO ptr)
	{
		if (ptr.evt == POINTER_INFO.INPUT_EVENT.PRESS)
		{
			Debug.Log("stage11");
			Application.LoadLevel(4);
		}
	}

	private void ICstage12(ref POINTER_INFO ptr)
	{
		if (ptr.evt == POINTER_INFO.INPUT_EVENT.PRESS && stagescore11 > 0)
		{
			Debug.Log("stage12");
		}
	}

	private void ICstage13(ref POINTER_INFO ptr)
	{
		if (ptr.evt == POINTER_INFO.INPUT_EVENT.PRESS && stagescore12 > 0)
		{
			Debug.Log("stage13");
		}
	}

	private void ICstage14(ref POINTER_INFO ptr)
	{
		if (ptr.evt == POINTER_INFO.INPUT_EVENT.PRESS && stagescore13 > 0)
		{
			Debug.Log("stage14");
		}
	}

	private void ICstage15(ref POINTER_INFO ptr)
	{
		if (ptr.evt == POINTER_INFO.INPUT_EVENT.PRESS && stagescore14 > 0)
		{
			Debug.Log("stage15");
		}
	}

	private void ICstage16(ref POINTER_INFO ptr)
	{
		if (ptr.evt == POINTER_INFO.INPUT_EVENT.PRESS && stagescore15 == 0)
		{
			Debug.Log("stage16");
		}
	}

	private void ICstage21(ref POINTER_INFO ptr)
	{
		if (ptr.evt == POINTER_INFO.INPUT_EVENT.PRESS)
		{
			Debug.Log("stage21");
		}
	}

	private void ICstage22(ref POINTER_INFO ptr)
	{
		if (ptr.evt == POINTER_INFO.INPUT_EVENT.PRESS && stagescore11 > 0)
		{
			Debug.Log("stage12");
		}
	}

	private void ICstage23(ref POINTER_INFO ptr)
	{
		if (ptr.evt == POINTER_INFO.INPUT_EVENT.PRESS && stagescore12 > 0)
		{
			Debug.Log("stage13");
		}
	}

	private void ICstage24(ref POINTER_INFO ptr)
	{
		if (ptr.evt == POINTER_INFO.INPUT_EVENT.PRESS && stagescore13 > 0)
		{
			Debug.Log("stage14");
		}
	}

	private void ICstage25(ref POINTER_INFO ptr)
	{
		if (ptr.evt == POINTER_INFO.INPUT_EVENT.PRESS && stagescore14 > 0)
		{
			Debug.Log("stage15");
		}
	}

	private void ICstage26(ref POINTER_INFO ptr)
	{
		if (ptr.evt == POINTER_INFO.INPUT_EVENT.PRESS && stagescore15 == 0)
		{
			Debug.Log("stage16");
		}
	}

	private void ICstage31(ref POINTER_INFO ptr)
	{
		if (ptr.evt == POINTER_INFO.INPUT_EVENT.PRESS)
		{
			Debug.Log("stage11");
		}
	}

	private void ICstage32(ref POINTER_INFO ptr)
	{
		if (ptr.evt == POINTER_INFO.INPUT_EVENT.PRESS && stagescore11 > 0)
		{
			Debug.Log("stage12");
		}
	}

	private void ICstage33(ref POINTER_INFO ptr)
	{
		if (ptr.evt == POINTER_INFO.INPUT_EVENT.PRESS && stagescore12 > 0)
		{
			Debug.Log("stage13");
		}
	}

	private void ICstage34(ref POINTER_INFO ptr)
	{
		if (ptr.evt == POINTER_INFO.INPUT_EVENT.PRESS && stagescore13 > 0)
		{
			Debug.Log("stage14");
		}
	}

	private void ICstage35(ref POINTER_INFO ptr)
	{
		if (ptr.evt == POINTER_INFO.INPUT_EVENT.PRESS && stagescore14 > 0)
		{
			Debug.Log("stage15");
		}
	}

	private void ICstage36(ref POINTER_INFO ptr)
	{
		if (ptr.evt == POINTER_INFO.INPUT_EVENT.PRESS && stagescore15 == 0)
		{
			Debug.Log("stage16");
		}
	}

	private void ICstage41(ref POINTER_INFO ptr)
	{
		if (ptr.evt == POINTER_INFO.INPUT_EVENT.PRESS)
		{
			Debug.Log("stage11");
		}
	}

	private void ICstage42(ref POINTER_INFO ptr)
	{
		if (ptr.evt == POINTER_INFO.INPUT_EVENT.PRESS && stagescore11 > 0)
		{
			Debug.Log("stage12");
		}
	}

	private void ICstage43(ref POINTER_INFO ptr)
	{
		if (ptr.evt == POINTER_INFO.INPUT_EVENT.PRESS && stagescore12 > 0)
		{
			Debug.Log("stage13");
		}
	}

	private void ICstage44(ref POINTER_INFO ptr)
	{
		if (ptr.evt == POINTER_INFO.INPUT_EVENT.PRESS && stagescore13 > 0)
		{
			Debug.Log("stage14");
		}
	}

	private void ICstage45(ref POINTER_INFO ptr)
	{
		if (ptr.evt == POINTER_INFO.INPUT_EVENT.PRESS && stagescore14 > 0)
		{
			Debug.Log("stage15");
		}
	}

	private void ICstage46(ref POINTER_INFO ptr)
	{
		if (ptr.evt == POINTER_INFO.INPUT_EVENT.PRESS && stagescore15 == 0)
		{
			Debug.Log("stage16");
		}
	}

	private void ICstage51(ref POINTER_INFO ptr)
	{
		if (ptr.evt == POINTER_INFO.INPUT_EVENT.PRESS)
		{
			Debug.Log("stage11");
		}
	}

	private void ICstage52(ref POINTER_INFO ptr)
	{
		if (ptr.evt == POINTER_INFO.INPUT_EVENT.PRESS && stagescore11 > 0)
		{
			Debug.Log("stage12");
		}
	}

	private void ICstage53(ref POINTER_INFO ptr)
	{
		if (ptr.evt == POINTER_INFO.INPUT_EVENT.PRESS && stagescore12 > 0)
		{
			Debug.Log("stage13");
		}
	}

	private void ICstage54(ref POINTER_INFO ptr)
	{
		if (ptr.evt == POINTER_INFO.INPUT_EVENT.PRESS && stagescore13 > 0)
		{
			Debug.Log("stage14");
		}
	}

	private void ICstage55(ref POINTER_INFO ptr)
	{
		if (ptr.evt == POINTER_INFO.INPUT_EVENT.PRESS && stagescore14 > 0)
		{
			Debug.Log("stage15");
		}
	}

	private void ICstage56(ref POINTER_INFO ptr)
	{
		if (ptr.evt == POINTER_INFO.INPUT_EVENT.PRESS && stagescore15 == 0)
		{
			Debug.Log("stage16");
		}
	}

	private void ICstage61(ref POINTER_INFO ptr)
	{
		if (ptr.evt == POINTER_INFO.INPUT_EVENT.PRESS)
		{
			Debug.Log("stage11");
		}
	}

	private void ICstage62(ref POINTER_INFO ptr)
	{
		if (ptr.evt == POINTER_INFO.INPUT_EVENT.PRESS && stagescore11 > 0)
		{
			Debug.Log("stage12");
		}
	}

	private void ICstage63(ref POINTER_INFO ptr)
	{
		if (ptr.evt == POINTER_INFO.INPUT_EVENT.PRESS && stagescore12 > 0)
		{
			Debug.Log("stage13");
		}
	}

	private void ICstage64(ref POINTER_INFO ptr)
	{
		if (ptr.evt == POINTER_INFO.INPUT_EVENT.PRESS && stagescore13 > 0)
		{
			Debug.Log("stage14");
		}
	}

	private void ICstage65(ref POINTER_INFO ptr)
	{
		if (ptr.evt == POINTER_INFO.INPUT_EVENT.PRESS && stagescore14 > 0)
		{
			Debug.Log("stage15");
		}
	}

	private void ICstage66(ref POINTER_INFO ptr)
	{
		if (ptr.evt == POINTER_INFO.INPUT_EVENT.PRESS && stagescore15 == 0)
		{
			Debug.Log("stage16");
		}
	}

	private void ICstage71(ref POINTER_INFO ptr)
	{
		if (ptr.evt == POINTER_INFO.INPUT_EVENT.PRESS)
		{
			Debug.Log("stage11");
		}
	}

	private void ICstage72(ref POINTER_INFO ptr)
	{
		if (ptr.evt == POINTER_INFO.INPUT_EVENT.PRESS && stagescore11 > 0)
		{
			Debug.Log("stage12");
		}
	}

	private void ICstage73(ref POINTER_INFO ptr)
	{
		if (ptr.evt == POINTER_INFO.INPUT_EVENT.PRESS && stagescore12 > 0)
		{
			Debug.Log("stage13");
		}
	}

	private void ICstage74(ref POINTER_INFO ptr)
	{
		if (ptr.evt == POINTER_INFO.INPUT_EVENT.PRESS && stagescore13 > 0)
		{
			Debug.Log("stage14");
		}
	}

	private void ICstage75(ref POINTER_INFO ptr)
	{
		if (ptr.evt == POINTER_INFO.INPUT_EVENT.PRESS && stagescore14 > 0)
		{
			Debug.Log("stage15");
		}
	}

	private void ICstage76(ref POINTER_INFO ptr)
	{
		if (ptr.evt == POINTER_INFO.INPUT_EVENT.PRESS && stagescore15 == 0)
		{
			Debug.Log("stage16");
		}
	}

	private void ICstage81(ref POINTER_INFO ptr)
	{
		if (ptr.evt == POINTER_INFO.INPUT_EVENT.PRESS)
		{
			Debug.Log("stage11");
		}
	}

	private void ICstage82(ref POINTER_INFO ptr)
	{
		if (ptr.evt == POINTER_INFO.INPUT_EVENT.PRESS && stagescore11 > 0)
		{
			Debug.Log("stage12");
		}
	}

	private void ICstage83(ref POINTER_INFO ptr)
	{
		if (ptr.evt == POINTER_INFO.INPUT_EVENT.PRESS && stagescore12 > 0)
		{
			Debug.Log("stage13");
		}
	}

	private void ICstage84(ref POINTER_INFO ptr)
	{
		if (ptr.evt == POINTER_INFO.INPUT_EVENT.PRESS && stagescore13 > 0)
		{
			Debug.Log("stage14");
		}
	}

	private void ICstage85(ref POINTER_INFO ptr)
	{
		if (ptr.evt == POINTER_INFO.INPUT_EVENT.PRESS && stagescore14 > 0)
		{
			Debug.Log("stage15");
		}
	}

	private void ICstage86(ref POINTER_INFO ptr)
	{
		if (ptr.evt == POINTER_INFO.INPUT_EVENT.PRESS && stagescore15 == 0)
		{
			Debug.Log("stage16");
		}
	}

	private void ICstage91(ref POINTER_INFO ptr)
	{
		if (ptr.evt == POINTER_INFO.INPUT_EVENT.PRESS)
		{
			Debug.Log("stage11");
		}
	}

	private void ICstage92(ref POINTER_INFO ptr)
	{
		if (ptr.evt == POINTER_INFO.INPUT_EVENT.PRESS && stagescore11 > 0)
		{
			Debug.Log("stage12");
		}
	}

	private void ICstage93(ref POINTER_INFO ptr)
	{
		if (ptr.evt == POINTER_INFO.INPUT_EVENT.PRESS && stagescore12 > 0)
		{
			Debug.Log("stage13");
		}
	}

	private void ICstage94(ref POINTER_INFO ptr)
	{
		if (ptr.evt == POINTER_INFO.INPUT_EVENT.PRESS && stagescore13 > 0)
		{
			Debug.Log("stage14");
		}
	}

	private void ICstage95(ref POINTER_INFO ptr)
	{
		if (ptr.evt == POINTER_INFO.INPUT_EVENT.PRESS && stagescore14 > 0)
		{
			Debug.Log("stage15");
		}
	}

	private void ICstage96(ref POINTER_INFO ptr)
	{
		if (ptr.evt == POINTER_INFO.INPUT_EVENT.PRESS && stagescore15 == 0)
		{
			Debug.Log("stage16");
		}
	}

	private void ICstage101(ref POINTER_INFO ptr)
	{
		if (ptr.evt == POINTER_INFO.INPUT_EVENT.PRESS)
		{
			Debug.Log("stage11");
		}
	}

	private void ICstage102(ref POINTER_INFO ptr)
	{
		if (ptr.evt == POINTER_INFO.INPUT_EVENT.PRESS && stagescore11 > 0)
		{
			Debug.Log("stage12");
		}
	}

	private void ICstage103(ref POINTER_INFO ptr)
	{
		if (ptr.evt == POINTER_INFO.INPUT_EVENT.PRESS && stagescore12 > 0)
		{
			Debug.Log("stage13");
		}
	}

	private void ICstage104(ref POINTER_INFO ptr)
	{
		if (ptr.evt == POINTER_INFO.INPUT_EVENT.PRESS && stagescore13 > 0)
		{
			Debug.Log("stage14");
		}
	}

	private void ICstage105(ref POINTER_INFO ptr)
	{
		if (ptr.evt == POINTER_INFO.INPUT_EVENT.PRESS && stagescore14 > 0)
		{
			Debug.Log("stage15");
		}
	}

	private void ICstage106(ref POINTER_INFO ptr)
	{
		if (ptr.evt == POINTER_INFO.INPUT_EVENT.PRESS && stagescore15 == 0)
		{
			Debug.Log("stage16");
		}
	}

	private void ICshop(ref POINTER_INFO ptr)
	{
		if (ptr.evt == POINTER_INFO.INPUT_EVENT.PRESS)
		{
			Application.LoadLevel(3);
		}
	}

	private void ICgomain(ref POINTER_INFO ptr)
	{
		if (ptr.evt == POINTER_INFO.INPUT_EVENT.PRESS)
		{
			Application.LoadLevel(1);
		}
	}

	private void ICbuyfull(ref POINTER_INFO ptr)
	{
		if (ptr.evt == POINTER_INFO.INPUT_EVENT.PRESS)
		{
			Debug.Log("buyFullPressed");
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
}
