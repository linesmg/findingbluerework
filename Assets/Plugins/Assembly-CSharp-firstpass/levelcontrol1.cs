using System.Collections;
using PreviewLabs;
using UnityEngine;

public class levelcontrol1 : MonoBehaviour
{
	public shopcontrol1 shopSc;

	public SimpleSprite loading;

	public SoundController2 scScript;

	public Transform mainCamera;

	public Transform mainCamPos;

	public Transform levelCamPos;

	public Transform shopCamPos;

	public Transform quitPanel;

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

	public UIButton shopbutton;

	public UIButton gomainBtn;

	public UIButton buyfullBtn;

	public UIRadioBtn instruction;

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

	public UIRadioBtn level11;

	public UIRadioBtn level12;

	public UIRadioBtn level13;

	public UIRadioBtn level14;

	public UIRadioBtn level15;

	public UIRadioBtn level16;

	public UIRadioBtn level17;

	public UIRadioBtn level18;

	public UIRadioBtn level19;

	public UIRadioBtn level20;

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

	public UIButton backbutton11;

	public UIButton backbutton12;

	public UIButton backbutton13;

	public UIButton backbutton14;

	public UIButton backbutton15;

	public UIButton backbutton16;

	public UIButton backbutton17;

	public UIButton backbutton18;

	public UIButton backbutton19;

	public UIButton backbutton20;

	public UIButton spendG;

	public UIButton outofG;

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

	public UIButton stage111;

	public UIButton stage112;

	public UIButton stage113;

	public UIButton stage114;

	public UIButton stage115;

	public UIButton stage116;

	public UIButton stage121;

	public UIButton stage122;

	public UIButton stage123;

	public UIButton stage124;

	public UIButton stage125;

	public UIButton stage126;

	public UIButton stage131;

	public UIButton stage132;

	public UIButton stage133;

	public UIButton stage134;

	public UIButton stage135;

	public UIButton stage136;

	public UIButton stage141;

	public UIButton stage142;

	public UIButton stage143;

	public UIButton stage144;

	public UIButton stage145;

	public UIButton stage146;

	public UIButton stage151;

	public UIButton stage152;

	public UIButton stage153;

	public UIButton stage154;

	public UIButton stage155;

	public UIButton stage156;

	public UIButton stage161;

	public UIButton stage162;

	public UIButton stage163;

	public UIButton stage164;

	public UIButton stage165;

	public UIButton stage166;

	public UIButton stage171;

	public UIButton stage172;

	public UIButton stage173;

	public UIButton stage174;

	public UIButton stage175;

	public UIButton stage176;

	public UIButton stage181;

	public UIButton stage182;

	public UIButton stage183;

	public UIButton stage184;

	public UIButton stage185;

	public UIButton stage186;

	public UIButton stage191;

	public UIButton stage192;

	public UIButton stage193;

	public UIButton stage194;

	public UIButton stage195;

	public UIButton stage196;

	public UIButton stage201;

	public UIButton stage202;

	public UIButton stage203;

	public UIButton stage204;

	public UIButton stage205;

	public UIButton stage206;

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

	public int stagescore111;

	public int stagescore112;

	public int stagescore113;

	public int stagescore114;

	public int stagescore115;

	public int stagescore116;

	public int stagescore121;

	public int stagescore122;

	public int stagescore123;

	public int stagescore124;

	public int stagescore125;

	public int stagescore126;

	public int stagescore131;

	public int stagescore132;

	public int stagescore133;

	public int stagescore134;

	public int stagescore135;

	public int stagescore136;

	public int stagescore141;

	public int stagescore142;

	public int stagescore143;

	public int stagescore144;

	public int stagescore145;

	public int stagescore146;

	public int stagescore151;

	public int stagescore152;

	public int stagescore153;

	public int stagescore154;

	public int stagescore155;

	public int stagescore156;

	public int stagescore161;

	public int stagescore162;

	public int stagescore163;

	public int stagescore164;

	public int stagescore165;

	public int stagescore166;

	public int stagescore171;

	public int stagescore172;

	public int stagescore173;

	public int stagescore174;

	public int stagescore175;

	public int stagescore176;

	public int stagescore181;

	public int stagescore182;

	public int stagescore183;

	public int stagescore184;

	public int stagescore185;

	public int stagescore186;

	public int stagescore191;

	public int stagescore192;

	public int stagescore193;

	public int stagescore194;

	public int stagescore195;

	public int stagescore196;

	public int stagescore201;

	public int stagescore202;

	public int stagescore203;

	public int stagescore204;

	public int stagescore205;

	public int stagescore206;

	public LoadingComponent loadTool;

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
		stage111.AddInputDelegate(ICstage111);
		stage112.AddInputDelegate(ICstage112);
		stage113.AddInputDelegate(ICstage113);
		stage114.AddInputDelegate(ICstage114);
		stage115.AddInputDelegate(ICstage115);
		stage116.AddInputDelegate(ICstage116);
		stage121.AddInputDelegate(ICstage121);
		stage122.AddInputDelegate(ICstage122);
		stage123.AddInputDelegate(ICstage123);
		stage124.AddInputDelegate(ICstage124);
		stage125.AddInputDelegate(ICstage125);
		stage126.AddInputDelegate(ICstage126);
		stage131.AddInputDelegate(ICstage131);
		stage132.AddInputDelegate(ICstage132);
		stage133.AddInputDelegate(ICstage133);
		stage134.AddInputDelegate(ICstage134);
		stage135.AddInputDelegate(ICstage135);
		stage136.AddInputDelegate(ICstage136);
		stage141.AddInputDelegate(ICstage141);
		stage142.AddInputDelegate(ICstage142);
		stage143.AddInputDelegate(ICstage143);
		stage144.AddInputDelegate(ICstage144);
		stage145.AddInputDelegate(ICstage145);
		stage146.AddInputDelegate(ICstage146);
		stage151.AddInputDelegate(ICstage151);
		stage152.AddInputDelegate(ICstage152);
		stage153.AddInputDelegate(ICstage153);
		stage154.AddInputDelegate(ICstage154);
		stage155.AddInputDelegate(ICstage155);
		stage156.AddInputDelegate(ICstage156);
		stage161.AddInputDelegate(ICstage161);
		stage162.AddInputDelegate(ICstage162);
		stage163.AddInputDelegate(ICstage163);
		stage164.AddInputDelegate(ICstage164);
		stage165.AddInputDelegate(ICstage165);
		stage166.AddInputDelegate(ICstage166);
		stage171.AddInputDelegate(ICstage171);
		stage172.AddInputDelegate(ICstage172);
		stage173.AddInputDelegate(ICstage173);
		stage174.AddInputDelegate(ICstage174);
		stage175.AddInputDelegate(ICstage175);
		stage176.AddInputDelegate(ICstage176);
		stage181.AddInputDelegate(ICstage181);
		stage182.AddInputDelegate(ICstage182);
		stage183.AddInputDelegate(ICstage183);
		stage184.AddInputDelegate(ICstage184);
		stage185.AddInputDelegate(ICstage185);
		stage186.AddInputDelegate(ICstage186);
		stage191.AddInputDelegate(ICstage191);
		stage192.AddInputDelegate(ICstage192);
		stage193.AddInputDelegate(ICstage193);
		stage194.AddInputDelegate(ICstage194);
		stage195.AddInputDelegate(ICstage195);
		stage196.AddInputDelegate(ICstage196);
		stage201.AddInputDelegate(ICstage201);
		stage202.AddInputDelegate(ICstage202);
		stage203.AddInputDelegate(ICstage203);
		stage204.AddInputDelegate(ICstage204);
		stage205.AddInputDelegate(ICstage205);
		stage206.AddInputDelegate(ICstage206);
		shopbutton.AddInputDelegate(ICshop);
		gomainBtn.AddInputDelegate(ICgomain);
		buyfullBtn.AddInputDelegate(ICbuyfull);
		instruction.AddInputDelegate(ICInstBtn1);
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
		level11.AddInputDelegate(ICLevelBtn11);
		level12.AddInputDelegate(ICLevelBtn12);
		level13.AddInputDelegate(ICLevelBtn13);
		level14.AddInputDelegate(ICLevelBtn14);
		level15.AddInputDelegate(ICLevelBtn15);
		level16.AddInputDelegate(ICLevelBtn16);
		level17.AddInputDelegate(ICLevelBtn17);
		level18.AddInputDelegate(ICLevelBtn18);
		level19.AddInputDelegate(ICLevelBtn19);
		level20.AddInputDelegate(ICLevelBtn20);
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
		backbutton11.AddInputDelegate(ICbbtn11);
		backbutton12.AddInputDelegate(ICbbtn12);
		backbutton13.AddInputDelegate(ICbbtn13);
		backbutton14.AddInputDelegate(ICbbtn14);
		backbutton15.AddInputDelegate(ICbbtn15);
		backbutton16.AddInputDelegate(ICbbtn16);
		backbutton17.AddInputDelegate(ICbbtn17);
		backbutton18.AddInputDelegate(ICbbtn18);
		backbutton19.AddInputDelegate(ICbbtn19);
		backbutton20.AddInputDelegate(ICbbtn20);
		checkScore();
	}

	private void Update()
	{
		if (Input.GetKeyDown(KeyCode.Escape))
		{
			if (mainCamera.position == mainCamPos.position && !onoffA)
			{
				quitPanel.transform.position = new Vector3(0f, 18f, -6f);
				scScript.s2Source.Play();
			}
			if (mainCamera.position == levelCamPos.position && !onoffA)
			{
				mainCamera.position = mainCamPos.position;
			}
			if (mainCamera.position == shopCamPos.position && !onoffA)
			{
				mainCamera.position = levelCamPos.position;
			}
			if (table1.transform.position == new Vector3(3500f, 1f, -7f))
			{
				table1.transform.position = new Vector3(0f, -500f, -7f);
				onoffA = false;
			}
			if (table2.transform.position == new Vector3(3500f, 1f, -7f))
			{
				table2.transform.position = new Vector3(0f, -500f, -7f);
				onoffA = false;
			}
			if (table3.transform.position == new Vector3(3500f, 1f, -7f))
			{
				table3.transform.position = new Vector3(0f, -500f, -7f);
				onoffA = false;
			}
			if (table4.transform.position == new Vector3(3500f, 1f, -7f))
			{
				table4.transform.position = new Vector3(0f, -500f, -7f);
				onoffA = false;
			}
			if (table5.transform.position == new Vector3(3500f, 1f, -7f))
			{
				table5.transform.position = new Vector3(0f, -500f, -7f);
				onoffA = false;
			}
			if (table6.transform.position == new Vector3(3500f, 1f, -7f))
			{
				table6.transform.position = new Vector3(0f, -500f, -7f);
				onoffA = false;
			}
			if (table7.transform.position == new Vector3(3500f, 1f, -7f))
			{
				table7.transform.position = new Vector3(0f, -500f, -7f);
				onoffA = false;
			}
			if (table8.transform.position == new Vector3(3500f, 1f, -7f))
			{
				table8.transform.position = new Vector3(0f, -500f, -7f);
				onoffA = false;
			}
			if (table9.transform.position == new Vector3(3500f, 1f, -7f))
			{
				table9.transform.position = new Vector3(0f, -500f, -7f);
				onoffA = false;
			}
			if (table10.transform.position == new Vector3(3500f, 1f, -7f))
			{
				table10.transform.position = new Vector3(0f, -500f, -7f);
				onoffA = false;
			}
		}
	}

	private IEnumerator warnM2()
	{
		shopSc.warning2.transform.position = new Vector3(3500f, 1f, -9.5f);
		yield return new WaitForSeconds(1f);
		shopSc.warning2.transform.position = new Vector3(0f, -500f, -7f);
	}

	private void ICInstBtn1(ref POINTER_INFO ptr)
	{
		if (ptr.evt == POINTER_INFO.INPUT_EVENT.TAP)
		{
			scScript.s2Source.Play();
			if (!onoffA)
			{
				onoffA = true;
				loadTool.levelName = 2;
				loadTool.LoadNextLevel();
				onoffA = false;
			}
		}
	}

	private void ICLevelBtn1(ref POINTER_INFO ptr)
	{
		if (ptr.evt == POINTER_INFO.INPUT_EVENT.TAP)
		{
			scScript.s2Source.Play();
			if (!onoffA)
			{
				onoffA = true;
				table1.transform.position = new Vector3(3500f, 1f, -7f);
			}
		}
	}

	private void ICLevelBtn2(ref POINTER_INFO ptr)
	{
		if (ptr.evt == POINTER_INFO.INPUT_EVENT.TAP && !onoffA)
		{
			onoffA = true;
			if (stagescore15 > 0)
			{
				scScript.s2Source.Play();
				table2.transform.position = new Vector3(3500f, 1f, -7f);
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
			if (stagescore25 > 0)
			{
				scScript.s2Source.Play();
				table3.transform.position = new Vector3(3500f, 1f, -7f);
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
			if (stagescore35 > 0)
			{
				scScript.s2Source.Play();
				table4.transform.position = new Vector3(3500f, 1f, -7f);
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
			if (stagescore45 > 0)
			{
				scScript.s2Source.Play();
				table5.transform.position = new Vector3(3500f, 1f, -7f);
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
			if (stagescore55 > 0)
			{
				scScript.s2Source.Play();
				table6.transform.position = new Vector3(3500f, 1f, -7f);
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
			if (stagescore65 > 0)
			{
				scScript.s2Source.Play();
				table7.transform.position = new Vector3(3500f, 1f, -7f);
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
			if (stagescore75 > 0)
			{
				scScript.s2Source.Play();
				table8.transform.position = new Vector3(3500f, 1f, -7f);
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
			if (stagescore85 > 0)
			{
				scScript.s2Source.Play();
				table9.transform.position = new Vector3(3500f, 1f, -7f);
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
			if (stagescore95 > 0)
			{
				scScript.s2Source.Play();
				table10.transform.position = new Vector3(3500f, 1f, -7f);
			}
			else
			{
				onoffA = false;
			}
		}
	}

	private void ICLevelBtn11(ref POINTER_INFO ptr)
	{
		if (ptr.evt == POINTER_INFO.INPUT_EVENT.TAP && !onoffA)
		{
			onoffA = true;
			if (stagescore105 > 0)
			{
				scScript.s2Source.Play();
				table11.transform.position = new Vector3(3500f, 1f, -7f);
			}
			else
			{
				onoffA = false;
			}
		}
	}

	private void ICLevelBtn12(ref POINTER_INFO ptr)
	{
		if (ptr.evt == POINTER_INFO.INPUT_EVENT.TAP && !onoffA)
		{
			onoffA = true;
			if (stagescore115 > 0)
			{
				scScript.s2Source.Play();
				table12.transform.position = new Vector3(3500f, 1f, -7f);
			}
			else
			{
				onoffA = false;
			}
		}
	}

	private void ICLevelBtn13(ref POINTER_INFO ptr)
	{
		if (ptr.evt == POINTER_INFO.INPUT_EVENT.TAP && !onoffA)
		{
			onoffA = true;
			if (stagescore125 > 0)
			{
				scScript.s2Source.Play();
				table13.transform.position = new Vector3(3500f, 1f, -7f);
			}
			else
			{
				onoffA = false;
			}
		}
	}

	private void ICLevelBtn14(ref POINTER_INFO ptr)
	{
		if (ptr.evt == POINTER_INFO.INPUT_EVENT.TAP && !onoffA)
		{
			onoffA = true;
			if (stagescore135 > 0)
			{
				scScript.s2Source.Play();
				table14.transform.position = new Vector3(3500f, 1f, -7f);
			}
			else
			{
				onoffA = false;
			}
		}
	}

	private void ICLevelBtn15(ref POINTER_INFO ptr)
	{
		if (ptr.evt == POINTER_INFO.INPUT_EVENT.TAP && !onoffA)
		{
			onoffA = true;
			if (stagescore145 > 0)
			{
				scScript.s2Source.Play();
				table15.transform.position = new Vector3(3500f, 1f, -7f);
			}
			else
			{
				onoffA = false;
			}
		}
	}

	private void ICLevelBtn16(ref POINTER_INFO ptr)
	{
		if (ptr.evt == POINTER_INFO.INPUT_EVENT.TAP && !onoffA)
		{
			onoffA = true;
			if (stagescore155 > 0)
			{
				scScript.s2Source.Play();
				table16.transform.position = new Vector3(3500f, 1f, -7f);
			}
			else
			{
				onoffA = false;
			}
		}
	}

	private void ICLevelBtn17(ref POINTER_INFO ptr)
	{
		if (ptr.evt == POINTER_INFO.INPUT_EVENT.TAP && !onoffA)
		{
			onoffA = true;
			if (stagescore165 > 0)
			{
				scScript.s2Source.Play();
				table17.transform.position = new Vector3(3500f, 1f, -7f);
			}
			else
			{
				onoffA = false;
			}
		}
	}

	private void ICLevelBtn18(ref POINTER_INFO ptr)
	{
		if (ptr.evt == POINTER_INFO.INPUT_EVENT.TAP && !onoffA)
		{
			onoffA = true;
			if (stagescore175 > 0)
			{
				scScript.s2Source.Play();
				table18.transform.position = new Vector3(3500f, 1f, -7f);
			}
			else
			{
				onoffA = false;
			}
		}
	}

	private void ICLevelBtn19(ref POINTER_INFO ptr)
	{
		if (ptr.evt == POINTER_INFO.INPUT_EVENT.TAP && !onoffA)
		{
			onoffA = true;
			if (stagescore185 > 0)
			{
				scScript.s2Source.Play();
				table19.transform.position = new Vector3(3500f, 1f, -7f);
			}
			else
			{
				onoffA = false;
			}
		}
	}

	private void ICLevelBtn20(ref POINTER_INFO ptr)
	{
		if (ptr.evt == POINTER_INFO.INPUT_EVENT.TAP && !onoffA)
		{
			onoffA = true;
			if (stagescore195 > 0)
			{
				scScript.s2Source.Play();
				table20.transform.position = new Vector3(3500f, 1f, -7f);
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
			scScript.s2Source.Play();
			loadTool.levelName = 3;
			loadTool.LoadNextLevel();
		}
	}

	private void ICstage12(ref POINTER_INFO ptr)
	{
		if (ptr.evt == POINTER_INFO.INPUT_EVENT.PRESS && stagescore11 > 0)
		{
			scScript.s2Source.Play();
			loadTool.levelName = 4;
			loadTool.LoadNextLevel();
		}
	}

	private void ICstage13(ref POINTER_INFO ptr)
	{
		if (ptr.evt == POINTER_INFO.INPUT_EVENT.PRESS && stagescore12 > 0)
		{
			scScript.s2Source.Play();
			loadTool.levelName = 5;
			loadTool.LoadNextLevel();
		}
	}

	private void ICstage14(ref POINTER_INFO ptr)
	{
		if (ptr.evt == POINTER_INFO.INPUT_EVENT.PRESS && stagescore13 > 0)
		{
			scScript.s2Source.Play();
			loadTool.levelName = 6;
			loadTool.LoadNextLevel();
		}
	}

	private void ICstage15(ref POINTER_INFO ptr)
	{
		if (ptr.evt == POINTER_INFO.INPUT_EVENT.PRESS && stagescore14 > 0)
		{
			scScript.s2Source.Play();
			loadTool.levelName = 7;
			loadTool.LoadNextLevel();
		}
	}

	private void ICstage16(ref POINTER_INFO ptr)
	{
		if (ptr.evt == POINTER_INFO.INPUT_EVENT.PRESS && stagescore15 > 0)
		{
			scScript.s2Source.Play();
			loadTool.levelName = 8;
			loadTool.LoadNextLevel();
		}
	}

	private void ICstage21(ref POINTER_INFO ptr)
	{
		if (ptr.evt == POINTER_INFO.INPUT_EVENT.PRESS)
		{
			scScript.s2Source.Play();
			loadTool.levelName = 9;
			loadTool.LoadNextLevel();
		}
	}

	private void ICstage22(ref POINTER_INFO ptr)
	{
		if (ptr.evt == POINTER_INFO.INPUT_EVENT.PRESS && stagescore21 > 0)
		{
			scScript.s2Source.Play();
			loadTool.levelName = 10;
			loadTool.LoadNextLevel();
		}
	}

	private void ICstage23(ref POINTER_INFO ptr)
	{
		if (ptr.evt == POINTER_INFO.INPUT_EVENT.PRESS && stagescore22 > 0)
		{
			scScript.s2Source.Play();
			loadTool.levelName = 11;
			loadTool.LoadNextLevel();
		}
	}

	private void ICstage24(ref POINTER_INFO ptr)
	{
		if (ptr.evt == POINTER_INFO.INPUT_EVENT.PRESS && stagescore23 > 0)
		{
			scScript.s2Source.Play();
			loadTool.levelName = 12;
			loadTool.LoadNextLevel();
		}
	}

	private void ICstage25(ref POINTER_INFO ptr)
	{
		if (ptr.evt == POINTER_INFO.INPUT_EVENT.PRESS && stagescore24 > 0)
		{
			scScript.s2Source.Play();
			loadTool.levelName = 13;
			loadTool.LoadNextLevel();
		}
	}

	private void ICstage26(ref POINTER_INFO ptr)
	{
		if (ptr.evt == POINTER_INFO.INPUT_EVENT.PRESS && stagescore25 > 0)
		{
			scScript.s2Source.Play();
			loadTool.levelName = 14;
			loadTool.LoadNextLevel();
		}
	}

	private void ICstage31(ref POINTER_INFO ptr)
	{
		if (ptr.evt == POINTER_INFO.INPUT_EVENT.PRESS)
		{
			scScript.s2Source.Play();
			loadTool.levelName = 15;
			loadTool.LoadNextLevel();
		}
	}

	private void ICstage32(ref POINTER_INFO ptr)
	{
		if (ptr.evt == POINTER_INFO.INPUT_EVENT.PRESS && stagescore31 > 0)
		{
			scScript.s2Source.Play();
			loadTool.levelName = 16;
			loadTool.LoadNextLevel();
		}
	}

	private void ICstage33(ref POINTER_INFO ptr)
	{
		if (ptr.evt == POINTER_INFO.INPUT_EVENT.PRESS && stagescore32 > 0)
		{
			scScript.s2Source.Play();
			loadTool.levelName = 17;
			loadTool.LoadNextLevel();
		}
	}

	private void ICstage34(ref POINTER_INFO ptr)
	{
		if (ptr.evt == POINTER_INFO.INPUT_EVENT.PRESS && stagescore33 > 0)
		{
			scScript.s2Source.Play();
			loadTool.levelName = 18;
			loadTool.LoadNextLevel();
		}
	}

	private void ICstage35(ref POINTER_INFO ptr)
	{
		if (ptr.evt == POINTER_INFO.INPUT_EVENT.PRESS && stagescore34 > 0)
		{
			scScript.s2Source.Play();
			loadTool.levelName = 19;
			loadTool.LoadNextLevel();
		}
	}

	private void ICstage36(ref POINTER_INFO ptr)
	{
		if (ptr.evt == POINTER_INFO.INPUT_EVENT.PRESS && stagescore35 > 0)
		{
			scScript.s2Source.Play();
			loadTool.levelName = 20;
			loadTool.LoadNextLevel();
		}
	}

	private void ICstage41(ref POINTER_INFO ptr)
	{
		if (ptr.evt == POINTER_INFO.INPUT_EVENT.PRESS)
		{
			scScript.s2Source.Play();
			loadTool.levelName = 21;
			loadTool.LoadNextLevel();
		}
	}

	private void ICstage42(ref POINTER_INFO ptr)
	{
		if (ptr.evt == POINTER_INFO.INPUT_EVENT.PRESS && stagescore41 > 0)
		{
			scScript.s2Source.Play();
			loadTool.levelName = 22;
			loadTool.LoadNextLevel();
		}
	}

	private void ICstage43(ref POINTER_INFO ptr)
	{
		if (ptr.evt == POINTER_INFO.INPUT_EVENT.PRESS && stagescore42 > 0)
		{
			scScript.s2Source.Play();
			loadTool.levelName = 23;
			loadTool.LoadNextLevel();
		}
	}

	private void ICstage44(ref POINTER_INFO ptr)
	{
		if (ptr.evt == POINTER_INFO.INPUT_EVENT.PRESS && stagescore43 > 0)
		{
			scScript.s2Source.Play();
			loadTool.levelName = 24;
			loadTool.LoadNextLevel();
		}
	}

	private void ICstage45(ref POINTER_INFO ptr)
	{
		if (ptr.evt == POINTER_INFO.INPUT_EVENT.PRESS && stagescore44 > 0)
		{
			scScript.s2Source.Play();
			loadTool.levelName = 25;
			loadTool.LoadNextLevel();
		}
	}

	private void ICstage46(ref POINTER_INFO ptr)
	{
		if (ptr.evt == POINTER_INFO.INPUT_EVENT.PRESS && stagescore45 > 0)
		{
			scScript.s2Source.Play();
			loadTool.levelName = 26;
			loadTool.LoadNextLevel();
		}
	}

	private void ICstage51(ref POINTER_INFO ptr)
	{
		if (ptr.evt == POINTER_INFO.INPUT_EVENT.PRESS)
		{
			scScript.s2Source.Play();
			loadTool.levelName = 27;
			loadTool.LoadNextLevel();
		}
	}

	private void ICstage52(ref POINTER_INFO ptr)
	{
		if (ptr.evt == POINTER_INFO.INPUT_EVENT.PRESS && stagescore51 > 0)
		{
			scScript.s2Source.Play();
			loadTool.levelName = 28;
			loadTool.LoadNextLevel();
		}
	}

	private void ICstage53(ref POINTER_INFO ptr)
	{
		if (ptr.evt == POINTER_INFO.INPUT_EVENT.PRESS && stagescore52 > 0)
		{
			scScript.s2Source.Play();
			loadTool.levelName = 29;
			loadTool.LoadNextLevel();
		}
	}

	private void ICstage54(ref POINTER_INFO ptr)
	{
		if (ptr.evt == POINTER_INFO.INPUT_EVENT.PRESS && stagescore53 > 0)
		{
			scScript.s2Source.Play();
			loadTool.levelName = 30;
			loadTool.LoadNextLevel();
		}
	}

	private void ICstage55(ref POINTER_INFO ptr)
	{
		if (ptr.evt == POINTER_INFO.INPUT_EVENT.PRESS && stagescore54 > 0)
		{
			scScript.s2Source.Play();
			loadTool.levelName = 31;
			loadTool.LoadNextLevel();
		}
	}

	private void ICstage56(ref POINTER_INFO ptr)
	{
		if (ptr.evt == POINTER_INFO.INPUT_EVENT.PRESS && stagescore55 > 0)
		{
			scScript.s2Source.Play();
			loadTool.levelName = 32;
			loadTool.LoadNextLevel();
		}
	}

	private void ICstage61(ref POINTER_INFO ptr)
	{
		if (ptr.evt == POINTER_INFO.INPUT_EVENT.PRESS)
		{
			scScript.s2Source.Play();
			loadTool.levelName = 33;
			loadTool.LoadNextLevel();
		}
	}

	private void ICstage62(ref POINTER_INFO ptr)
	{
		if (ptr.evt == POINTER_INFO.INPUT_EVENT.PRESS && stagescore61 > 0)
		{
			scScript.s2Source.Play();
			loadTool.levelName = 34;
			loadTool.LoadNextLevel();
		}
	}

	private void ICstage63(ref POINTER_INFO ptr)
	{
		if (ptr.evt == POINTER_INFO.INPUT_EVENT.PRESS && stagescore62 > 0)
		{
			scScript.s2Source.Play();
			loadTool.levelName = 35;
			loadTool.LoadNextLevel();
		}
	}

	private void ICstage64(ref POINTER_INFO ptr)
	{
		if (ptr.evt == POINTER_INFO.INPUT_EVENT.PRESS && stagescore63 > 0)
		{
			scScript.s2Source.Play();
			loadTool.levelName = 36;
			loadTool.LoadNextLevel();
		}
	}

	private void ICstage65(ref POINTER_INFO ptr)
	{
		if (ptr.evt == POINTER_INFO.INPUT_EVENT.PRESS && stagescore64 > 0)
		{
			scScript.s2Source.Play();
			loadTool.levelName = 37;
			loadTool.LoadNextLevel();
		}
	}

	private void ICstage66(ref POINTER_INFO ptr)
	{
		if (ptr.evt == POINTER_INFO.INPUT_EVENT.PRESS && stagescore65 > 0)
		{
			loadTool.levelName = 38;
			loadTool.LoadNextLevel();
		}
	}

	private void ICstage71(ref POINTER_INFO ptr)
	{
		if (ptr.evt == POINTER_INFO.INPUT_EVENT.PRESS)
		{
			scScript.s2Source.Play();
			loadTool.levelName = 39;
			loadTool.LoadNextLevel();
		}
	}

	private void ICstage72(ref POINTER_INFO ptr)
	{
		if (ptr.evt == POINTER_INFO.INPUT_EVENT.PRESS && stagescore71 > 0)
		{
			scScript.s2Source.Play();
			loadTool.levelName = 40;
			loadTool.LoadNextLevel();
		}
	}

	private void ICstage73(ref POINTER_INFO ptr)
	{
		if (ptr.evt == POINTER_INFO.INPUT_EVENT.PRESS && stagescore72 > 0)
		{
			scScript.s2Source.Play();
			loadTool.levelName = 41;
			loadTool.LoadNextLevel();
		}
	}

	private void ICstage74(ref POINTER_INFO ptr)
	{
		if (ptr.evt == POINTER_INFO.INPUT_EVENT.PRESS && stagescore73 > 0)
		{
			scScript.s2Source.Play();
			loadTool.levelName = 42;
			loadTool.LoadNextLevel();
		}
	}

	private void ICstage75(ref POINTER_INFO ptr)
	{
		if (ptr.evt == POINTER_INFO.INPUT_EVENT.PRESS && stagescore74 > 0)
		{
			scScript.s2Source.Play();
			loadTool.levelName = 43;
			loadTool.LoadNextLevel();
		}
	}

	private void ICstage76(ref POINTER_INFO ptr)
	{
		if (ptr.evt == POINTER_INFO.INPUT_EVENT.PRESS && stagescore75 > 0)
		{
			scScript.s2Source.Play();
			loadTool.levelName = 44;
			loadTool.LoadNextLevel();
		}
	}

	private void ICstage81(ref POINTER_INFO ptr)
	{
		if (ptr.evt == POINTER_INFO.INPUT_EVENT.PRESS)
		{
			scScript.s2Source.Play();
			loadTool.levelName = 45;
			loadTool.LoadNextLevel();
		}
	}

	private void ICstage82(ref POINTER_INFO ptr)
	{
		if (ptr.evt == POINTER_INFO.INPUT_EVENT.PRESS && stagescore81 > 0)
		{
			scScript.s2Source.Play();
			loadTool.levelName = 46;
			loadTool.LoadNextLevel();
		}
	}

	private void ICstage83(ref POINTER_INFO ptr)
	{
		if (ptr.evt == POINTER_INFO.INPUT_EVENT.PRESS && stagescore82 > 0)
		{
			scScript.s2Source.Play();
			loadTool.levelName = 47;
			loadTool.LoadNextLevel();
		}
	}

	private void ICstage84(ref POINTER_INFO ptr)
	{
		if (ptr.evt == POINTER_INFO.INPUT_EVENT.PRESS && stagescore83 > 0)
		{
			scScript.s2Source.Play();
			loadTool.levelName = 48;
			loadTool.LoadNextLevel();
		}
	}

	private void ICstage85(ref POINTER_INFO ptr)
	{
		if (ptr.evt == POINTER_INFO.INPUT_EVENT.PRESS && stagescore84 > 0)
		{
			scScript.s2Source.Play();
			loadTool.levelName = 49;
			loadTool.LoadNextLevel();
		}
	}

	private void ICstage86(ref POINTER_INFO ptr)
	{
		if (ptr.evt == POINTER_INFO.INPUT_EVENT.PRESS && stagescore85 > 0)
		{
			scScript.s2Source.Play();
			loadTool.levelName = 50;
			loadTool.LoadNextLevel();
		}
	}

	private void ICstage91(ref POINTER_INFO ptr)
	{
		if (ptr.evt == POINTER_INFO.INPUT_EVENT.PRESS)
		{
			scScript.s2Source.Play();
			loadTool.levelName = 51;
			loadTool.LoadNextLevel();
		}
	}

	private void ICstage92(ref POINTER_INFO ptr)
	{
		if (ptr.evt == POINTER_INFO.INPUT_EVENT.PRESS && stagescore91 > 0)
		{
			scScript.s2Source.Play();
			loadTool.levelName = 52;
			loadTool.LoadNextLevel();
		}
	}

	private void ICstage93(ref POINTER_INFO ptr)
	{
		if (ptr.evt == POINTER_INFO.INPUT_EVENT.PRESS && stagescore92 > 0)
		{
			scScript.s2Source.Play();
			loadTool.levelName = 53;
			loadTool.LoadNextLevel();
		}
	}

	private void ICstage94(ref POINTER_INFO ptr)
	{
		if (ptr.evt == POINTER_INFO.INPUT_EVENT.PRESS && stagescore93 > 0)
		{
			scScript.s2Source.Play();
			loadTool.levelName = 54;
			loadTool.LoadNextLevel();
		}
	}

	private void ICstage95(ref POINTER_INFO ptr)
	{
		if (ptr.evt == POINTER_INFO.INPUT_EVENT.PRESS && stagescore94 > 0)
		{
			scScript.s2Source.Play();
			loadTool.levelName = 55;
			loadTool.LoadNextLevel();
		}
	}

	private void ICstage96(ref POINTER_INFO ptr)
	{
		if (ptr.evt == POINTER_INFO.INPUT_EVENT.PRESS && stagescore95 > 0)
		{
			scScript.s2Source.Play();
			loadTool.levelName = 56;
			loadTool.LoadNextLevel();
		}
	}

	private void ICstage101(ref POINTER_INFO ptr)
	{
		if (ptr.evt == POINTER_INFO.INPUT_EVENT.PRESS)
		{
			scScript.s2Source.Play();
			loadTool.levelName = 57;
			loadTool.LoadNextLevel();
		}
	}

	private void ICstage102(ref POINTER_INFO ptr)
	{
		if (ptr.evt == POINTER_INFO.INPUT_EVENT.PRESS && stagescore101 > 0)
		{
			scScript.s2Source.Play();
			loadTool.levelName = 58;
			loadTool.LoadNextLevel();
		}
	}

	private void ICstage103(ref POINTER_INFO ptr)
	{
		if (ptr.evt == POINTER_INFO.INPUT_EVENT.PRESS && stagescore102 > 0)
		{
			scScript.s2Source.Play();
			loadTool.levelName = 59;
			loadTool.LoadNextLevel();
		}
	}

	private void ICstage104(ref POINTER_INFO ptr)
	{
		if (ptr.evt == POINTER_INFO.INPUT_EVENT.PRESS && stagescore103 > 0)
		{
			scScript.s2Source.Play();
			loadTool.levelName = 60;
			loadTool.LoadNextLevel();
		}
	}

	private void ICstage105(ref POINTER_INFO ptr)
	{
		if (ptr.evt == POINTER_INFO.INPUT_EVENT.PRESS && stagescore104 > 0)
		{
			scScript.s2Source.Play();
			loadTool.levelName = 61;
			loadTool.LoadNextLevel();
		}
	}

	private void ICstage106(ref POINTER_INFO ptr)
	{
		if (ptr.evt == POINTER_INFO.INPUT_EVENT.PRESS && stagescore105 > 0)
		{
			scScript.s2Source.Play();
			loadTool.levelName = 62;
			loadTool.LoadNextLevel();
		}
	}

	private void ICstage111(ref POINTER_INFO ptr)
	{
		if (ptr.evt == POINTER_INFO.INPUT_EVENT.PRESS)
		{
			scScript.s2Source.Play();
			loadTool.levelName = 63;
			loadTool.LoadNextLevel();
		}
	}

	private void ICstage112(ref POINTER_INFO ptr)
	{
		if (ptr.evt == POINTER_INFO.INPUT_EVENT.PRESS && stagescore111 > 0)
		{
			scScript.s2Source.Play();
			loadTool.levelName = 64;
			loadTool.LoadNextLevel();
		}
	}

	private void ICstage113(ref POINTER_INFO ptr)
	{
		if (ptr.evt == POINTER_INFO.INPUT_EVENT.PRESS && stagescore112 > 0)
		{
			scScript.s2Source.Play();
			loadTool.levelName = 65;
			loadTool.LoadNextLevel();
		}
	}

	private void ICstage114(ref POINTER_INFO ptr)
	{
		if (ptr.evt == POINTER_INFO.INPUT_EVENT.PRESS && stagescore113 > 0)
		{
			scScript.s2Source.Play();
			loadTool.levelName = 66;
			loadTool.LoadNextLevel();
		}
	}

	private void ICstage115(ref POINTER_INFO ptr)
	{
		if (ptr.evt == POINTER_INFO.INPUT_EVENT.PRESS && stagescore114 > 0)
		{
			scScript.s2Source.Play();
			loadTool.levelName = 67;
			loadTool.LoadNextLevel();
		}
	}

	private void ICstage116(ref POINTER_INFO ptr)
	{
		if (ptr.evt == POINTER_INFO.INPUT_EVENT.PRESS && stagescore115 > 0)
		{
			scScript.s2Source.Play();
			loadTool.levelName = 68;
			loadTool.LoadNextLevel();
		}
	}

	private void ICstage121(ref POINTER_INFO ptr)
	{
		if (ptr.evt == POINTER_INFO.INPUT_EVENT.PRESS)
		{
			scScript.s2Source.Play();
			loadTool.levelName = 69;
			loadTool.LoadNextLevel();
		}
	}

	private void ICstage122(ref POINTER_INFO ptr)
	{
		if (ptr.evt == POINTER_INFO.INPUT_EVENT.PRESS && stagescore121 > 0)
		{
			scScript.s2Source.Play();
			loadTool.levelName = 70;
			loadTool.LoadNextLevel();
		}
	}

	private void ICstage123(ref POINTER_INFO ptr)
	{
		if (ptr.evt == POINTER_INFO.INPUT_EVENT.PRESS && stagescore122 > 0)
		{
			scScript.s2Source.Play();
			loadTool.levelName = 71;
			loadTool.LoadNextLevel();
		}
	}

	private void ICstage124(ref POINTER_INFO ptr)
	{
		if (ptr.evt == POINTER_INFO.INPUT_EVENT.PRESS && stagescore123 > 0)
		{
			scScript.s2Source.Play();
			loadTool.levelName = 72;
			loadTool.LoadNextLevel();
		}
	}

	private void ICstage125(ref POINTER_INFO ptr)
	{
		if (ptr.evt == POINTER_INFO.INPUT_EVENT.PRESS && stagescore124 > 0)
		{
			scScript.s2Source.Play();
			loadTool.levelName = 73;
			loadTool.LoadNextLevel();
		}
	}

	private void ICstage126(ref POINTER_INFO ptr)
	{
		if (ptr.evt == POINTER_INFO.INPUT_EVENT.PRESS && stagescore125 > 0)
		{
			scScript.s2Source.Play();
			loadTool.levelName = 74;
			loadTool.LoadNextLevel();
		}
	}

	private void ICstage131(ref POINTER_INFO ptr)
	{
		if (ptr.evt == POINTER_INFO.INPUT_EVENT.PRESS)
		{
			scScript.s2Source.Play();
			loadTool.levelName = 75;
			loadTool.LoadNextLevel();
		}
	}

	private void ICstage132(ref POINTER_INFO ptr)
	{
		if (ptr.evt == POINTER_INFO.INPUT_EVENT.PRESS && stagescore131 > 0)
		{
			scScript.s2Source.Play();
			loadTool.levelName = 76;
			loadTool.LoadNextLevel();
		}
	}

	private void ICstage133(ref POINTER_INFO ptr)
	{
		if (ptr.evt == POINTER_INFO.INPUT_EVENT.PRESS && stagescore132 > 0)
		{
			scScript.s2Source.Play();
			loadTool.levelName = 77;
			loadTool.LoadNextLevel();
		}
	}

	private void ICstage134(ref POINTER_INFO ptr)
	{
		if (ptr.evt == POINTER_INFO.INPUT_EVENT.PRESS && stagescore133 > 0)
		{
			scScript.s2Source.Play();
			loadTool.levelName = 78;
			loadTool.LoadNextLevel();
		}
	}

	private void ICstage135(ref POINTER_INFO ptr)
	{
		if (ptr.evt == POINTER_INFO.INPUT_EVENT.PRESS && stagescore134 > 0)
		{
			scScript.s2Source.Play();
			loadTool.levelName = 79;
			loadTool.LoadNextLevel();
		}
	}

	private void ICstage136(ref POINTER_INFO ptr)
	{
		if (ptr.evt == POINTER_INFO.INPUT_EVENT.PRESS && stagescore135 > 0)
		{
			scScript.s2Source.Play();
			loadTool.levelName = 80;
			loadTool.LoadNextLevel();
		}
	}

	private void ICstage141(ref POINTER_INFO ptr)
	{
		if (ptr.evt == POINTER_INFO.INPUT_EVENT.PRESS)
		{
			scScript.s2Source.Play();
			loadTool.levelName = 81;
			loadTool.LoadNextLevel();
		}
	}

	private void ICstage142(ref POINTER_INFO ptr)
	{
		if (ptr.evt == POINTER_INFO.INPUT_EVENT.PRESS && stagescore141 > 0)
		{
			scScript.s2Source.Play();
			loadTool.levelName = 82;
			loadTool.LoadNextLevel();
		}
	}

	private void ICstage143(ref POINTER_INFO ptr)
	{
		if (ptr.evt == POINTER_INFO.INPUT_EVENT.PRESS && stagescore142 > 0)
		{
			scScript.s2Source.Play();
			loadTool.levelName = 83;
			loadTool.LoadNextLevel();
		}
	}

	private void ICstage144(ref POINTER_INFO ptr)
	{
		if (ptr.evt == POINTER_INFO.INPUT_EVENT.PRESS && stagescore143 > 0)
		{
			scScript.s2Source.Play();
			loadTool.levelName = 84;
			loadTool.LoadNextLevel();
		}
	}

	private void ICstage145(ref POINTER_INFO ptr)
	{
		if (ptr.evt == POINTER_INFO.INPUT_EVENT.PRESS && stagescore144 > 0)
		{
			scScript.s2Source.Play();
			loadTool.levelName = 85;
			loadTool.LoadNextLevel();
		}
	}

	private void ICstage146(ref POINTER_INFO ptr)
	{
		if (ptr.evt == POINTER_INFO.INPUT_EVENT.PRESS && stagescore145 > 0)
		{
			scScript.s2Source.Play();
			loadTool.levelName = 86;
			loadTool.LoadNextLevel();
		}
	}

	private void ICstage151(ref POINTER_INFO ptr)
	{
		if (ptr.evt == POINTER_INFO.INPUT_EVENT.PRESS)
		{
			scScript.s2Source.Play();
			loadTool.levelName = 87;
			loadTool.LoadNextLevel();
		}
	}

	private void ICstage152(ref POINTER_INFO ptr)
	{
		if (ptr.evt == POINTER_INFO.INPUT_EVENT.PRESS && stagescore151 > 0)
		{
			scScript.s2Source.Play();
			loadTool.levelName = 88;
			loadTool.LoadNextLevel();
		}
	}

	private void ICstage153(ref POINTER_INFO ptr)
	{
		if (ptr.evt == POINTER_INFO.INPUT_EVENT.PRESS && stagescore152 > 0)
		{
			scScript.s2Source.Play();
			loadTool.levelName = 89;
			loadTool.LoadNextLevel();
		}
	}

	private void ICstage154(ref POINTER_INFO ptr)
	{
		if (ptr.evt == POINTER_INFO.INPUT_EVENT.PRESS && stagescore153 > 0)
		{
			scScript.s2Source.Play();
			loadTool.levelName = 90;
			loadTool.LoadNextLevel();
		}
	}

	private void ICstage155(ref POINTER_INFO ptr)
	{
		if (ptr.evt == POINTER_INFO.INPUT_EVENT.PRESS && stagescore154 > 0)
		{
			scScript.s2Source.Play();
			loadTool.levelName = 91;
			loadTool.LoadNextLevel();
		}
	}

	private void ICstage156(ref POINTER_INFO ptr)
	{
		if (ptr.evt == POINTER_INFO.INPUT_EVENT.PRESS && stagescore155 > 0)
		{
			scScript.s2Source.Play();
			loadTool.levelName = 92;
			loadTool.LoadNextLevel();
		}
	}

	private void ICstage161(ref POINTER_INFO ptr)
	{
		if (ptr.evt == POINTER_INFO.INPUT_EVENT.PRESS)
		{
			scScript.s2Source.Play();
			loadTool.levelName = 93;
			loadTool.LoadNextLevel();
		}
	}

	private void ICstage162(ref POINTER_INFO ptr)
	{
		if (ptr.evt == POINTER_INFO.INPUT_EVENT.PRESS && stagescore161 > 0)
		{
			scScript.s2Source.Play();
			loadTool.levelName = 94;
			loadTool.LoadNextLevel();
		}
	}

	private void ICstage163(ref POINTER_INFO ptr)
	{
		if (ptr.evt == POINTER_INFO.INPUT_EVENT.PRESS && stagescore162 > 0)
		{
			scScript.s2Source.Play();
			loadTool.levelName = 95;
			loadTool.LoadNextLevel();
		}
	}

	private void ICstage164(ref POINTER_INFO ptr)
	{
		if (ptr.evt == POINTER_INFO.INPUT_EVENT.PRESS && stagescore163 > 0)
		{
			scScript.s2Source.Play();
			loadTool.levelName = 96;
			loadTool.LoadNextLevel();
		}
	}

	private void ICstage165(ref POINTER_INFO ptr)
	{
		if (ptr.evt == POINTER_INFO.INPUT_EVENT.PRESS && stagescore164 > 0)
		{
			scScript.s2Source.Play();
			loadTool.levelName = 97;
			loadTool.LoadNextLevel();
		}
	}

	private void ICstage166(ref POINTER_INFO ptr)
	{
		if (ptr.evt == POINTER_INFO.INPUT_EVENT.PRESS && stagescore165 > 0)
		{
			loadTool.levelName = 98;
			loadTool.LoadNextLevel();
		}
	}

	private void ICstage171(ref POINTER_INFO ptr)
	{
		if (ptr.evt == POINTER_INFO.INPUT_EVENT.PRESS)
		{
			scScript.s2Source.Play();
			loadTool.levelName = 99;
			loadTool.LoadNextLevel();
		}
	}

	private void ICstage172(ref POINTER_INFO ptr)
	{
		if (ptr.evt == POINTER_INFO.INPUT_EVENT.PRESS && stagescore171 > 0)
		{
			scScript.s2Source.Play();
			loadTool.levelName = 100;
			loadTool.LoadNextLevel();
		}
	}

	private void ICstage173(ref POINTER_INFO ptr)
	{
		if (ptr.evt == POINTER_INFO.INPUT_EVENT.PRESS && stagescore172 > 0)
		{
			scScript.s2Source.Play();
			loadTool.levelName = 101;
			loadTool.LoadNextLevel();
		}
	}

	private void ICstage174(ref POINTER_INFO ptr)
	{
		if (ptr.evt == POINTER_INFO.INPUT_EVENT.PRESS && stagescore173 > 0)
		{
			scScript.s2Source.Play();
			loadTool.levelName = 102;
			loadTool.LoadNextLevel();
		}
	}

	private void ICstage175(ref POINTER_INFO ptr)
	{
		if (ptr.evt == POINTER_INFO.INPUT_EVENT.PRESS && stagescore174 > 0)
		{
			scScript.s2Source.Play();
			loadTool.levelName = 103;
			loadTool.LoadNextLevel();
		}
	}

	private void ICstage176(ref POINTER_INFO ptr)
	{
		if (ptr.evt == POINTER_INFO.INPUT_EVENT.PRESS && stagescore175 > 0)
		{
			scScript.s2Source.Play();
			loadTool.levelName = 104;
			loadTool.LoadNextLevel();
		}
	}

	private void ICstage181(ref POINTER_INFO ptr)
	{
		if (ptr.evt == POINTER_INFO.INPUT_EVENT.PRESS)
		{
			scScript.s2Source.Play();
			loadTool.levelName = 105;
			loadTool.LoadNextLevel();
		}
	}

	private void ICstage182(ref POINTER_INFO ptr)
	{
		if (ptr.evt == POINTER_INFO.INPUT_EVENT.PRESS && stagescore181 > 0)
		{
			scScript.s2Source.Play();
			loadTool.levelName = 106;
			loadTool.LoadNextLevel();
		}
	}

	private void ICstage183(ref POINTER_INFO ptr)
	{
		if (ptr.evt == POINTER_INFO.INPUT_EVENT.PRESS && stagescore182 > 0)
		{
			scScript.s2Source.Play();
			loadTool.levelName = 107;
			loadTool.LoadNextLevel();
		}
	}

	private void ICstage184(ref POINTER_INFO ptr)
	{
		if (ptr.evt == POINTER_INFO.INPUT_EVENT.PRESS && stagescore183 > 0)
		{
			scScript.s2Source.Play();
			loadTool.levelName = 108;
			loadTool.LoadNextLevel();
		}
	}

	private void ICstage185(ref POINTER_INFO ptr)
	{
		if (ptr.evt == POINTER_INFO.INPUT_EVENT.PRESS && stagescore184 > 0)
		{
			scScript.s2Source.Play();
			loadTool.levelName = 109;
			loadTool.LoadNextLevel();
		}
	}

	private void ICstage186(ref POINTER_INFO ptr)
	{
		if (ptr.evt == POINTER_INFO.INPUT_EVENT.PRESS && stagescore185 > 0)
		{
			scScript.s2Source.Play();
			loadTool.levelName = 110;
			loadTool.LoadNextLevel();
		}
	}

	private void ICstage191(ref POINTER_INFO ptr)
	{
		if (ptr.evt == POINTER_INFO.INPUT_EVENT.PRESS)
		{
			scScript.s2Source.Play();
			loadTool.levelName = 111;
			loadTool.LoadNextLevel();
		}
	}

	private void ICstage192(ref POINTER_INFO ptr)
	{
		if (ptr.evt == POINTER_INFO.INPUT_EVENT.PRESS && stagescore191 > 0)
		{
			scScript.s2Source.Play();
			loadTool.levelName = 112;
			loadTool.LoadNextLevel();
		}
	}

	private void ICstage193(ref POINTER_INFO ptr)
	{
		if (ptr.evt == POINTER_INFO.INPUT_EVENT.PRESS && stagescore192 > 0)
		{
			scScript.s2Source.Play();
			loadTool.levelName = 113;
			loadTool.LoadNextLevel();
		}
	}

	private void ICstage194(ref POINTER_INFO ptr)
	{
		if (ptr.evt == POINTER_INFO.INPUT_EVENT.PRESS && stagescore193 > 0)
		{
			scScript.s2Source.Play();
			loadTool.levelName = 114;
			loadTool.LoadNextLevel();
		}
	}

	private void ICstage195(ref POINTER_INFO ptr)
	{
		if (ptr.evt == POINTER_INFO.INPUT_EVENT.PRESS && stagescore194 > 0)
		{
			scScript.s2Source.Play();
			loadTool.levelName = 115;
			loadTool.LoadNextLevel();
		}
	}

	private void ICstage196(ref POINTER_INFO ptr)
	{
		if (ptr.evt == POINTER_INFO.INPUT_EVENT.PRESS && stagescore195 > 0)
		{
			scScript.s2Source.Play();
			loadTool.levelName = 116;
			loadTool.LoadNextLevel();
		}
	}

	private void ICstage201(ref POINTER_INFO ptr)
	{
		if (ptr.evt == POINTER_INFO.INPUT_EVENT.PRESS)
		{
			scScript.s2Source.Play();
			loadTool.levelName = 117;
			loadTool.LoadNextLevel();
		}
	}

	private void ICstage202(ref POINTER_INFO ptr)
	{
		if (ptr.evt == POINTER_INFO.INPUT_EVENT.PRESS && stagescore201 > 0)
		{
			scScript.s2Source.Play();
			loadTool.levelName = 118;
			loadTool.LoadNextLevel();
		}
	}

	private void ICstage203(ref POINTER_INFO ptr)
	{
		if (ptr.evt == POINTER_INFO.INPUT_EVENT.PRESS && stagescore202 > 0)
		{
			scScript.s2Source.Play();
			loadTool.levelName = 119;
			loadTool.LoadNextLevel();
		}
	}

	private void ICstage204(ref POINTER_INFO ptr)
	{
		if (ptr.evt == POINTER_INFO.INPUT_EVENT.PRESS && stagescore203 > 0)
		{
			scScript.s2Source.Play();
			loadTool.levelName = 120;
			loadTool.LoadNextLevel();
		}
	}

	private void ICstage205(ref POINTER_INFO ptr)
	{
		if (ptr.evt == POINTER_INFO.INPUT_EVENT.PRESS && stagescore204 > 0)
		{
			scScript.s2Source.Play();
			loadTool.levelName = 121;
			loadTool.LoadNextLevel();
		}
	}

	private void ICstage206(ref POINTER_INFO ptr)
	{
		if (ptr.evt == POINTER_INFO.INPUT_EVENT.PRESS && stagescore205 > 0)
		{
			scScript.s2Source.Play();
			loadTool.levelName = 122;
			loadTool.LoadNextLevel();
		}
	}

	private void ICshop(ref POINTER_INFO ptr)
	{
		if (ptr.evt == POINTER_INFO.INPUT_EVENT.PRESS)
		{
			scScript.s2Source.Play();
			mainCamera.position = shopCamPos.position;
		}
	}

	private void ICgomain(ref POINTER_INFO ptr)
	{
		if (ptr.evt == POINTER_INFO.INPUT_EVENT.PRESS)
		{
			scScript.s2Source.Play();
			mainCamera.position = mainCamPos.position;
		}
	}

	private void ICbuyfull(ref POINTER_INFO ptr)
	{
		if (ptr.evt == POINTER_INFO.INPUT_EVENT.PRESS)
		{
			scScript.s2Source.Play();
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

	private void checkScore()
	{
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
		stagescore111 = PreviewLabs.PlayerPrefs.GetInt("hiscore111");
		stagescore112 = PreviewLabs.PlayerPrefs.GetInt("hiscore112");
		stagescore113 = PreviewLabs.PlayerPrefs.GetInt("hiscore113");
		stagescore114 = PreviewLabs.PlayerPrefs.GetInt("hiscore114");
		stagescore115 = PreviewLabs.PlayerPrefs.GetInt("hiscore115");
		stagescore116 = PreviewLabs.PlayerPrefs.GetInt("hiscore116");
		stagescore121 = PreviewLabs.PlayerPrefs.GetInt("hiscore121");
		stagescore122 = PreviewLabs.PlayerPrefs.GetInt("hiscore122");
		stagescore123 = PreviewLabs.PlayerPrefs.GetInt("hiscore123");
		stagescore124 = PreviewLabs.PlayerPrefs.GetInt("hiscore124");
		stagescore125 = PreviewLabs.PlayerPrefs.GetInt("hiscore125");
		stagescore126 = PreviewLabs.PlayerPrefs.GetInt("hiscore126");
		stagescore131 = PreviewLabs.PlayerPrefs.GetInt("hiscore131");
		stagescore132 = PreviewLabs.PlayerPrefs.GetInt("hiscore132");
		stagescore133 = PreviewLabs.PlayerPrefs.GetInt("hiscore133");
		stagescore134 = PreviewLabs.PlayerPrefs.GetInt("hiscore134");
		stagescore135 = PreviewLabs.PlayerPrefs.GetInt("hiscore135");
		stagescore136 = PreviewLabs.PlayerPrefs.GetInt("hiscore136");
		stagescore141 = PreviewLabs.PlayerPrefs.GetInt("hiscore141");
		stagescore142 = PreviewLabs.PlayerPrefs.GetInt("hiscore142");
		stagescore143 = PreviewLabs.PlayerPrefs.GetInt("hiscore143");
		stagescore144 = PreviewLabs.PlayerPrefs.GetInt("hiscore144");
		stagescore145 = PreviewLabs.PlayerPrefs.GetInt("hiscore145");
		stagescore146 = PreviewLabs.PlayerPrefs.GetInt("hiscore146");
		stagescore151 = PreviewLabs.PlayerPrefs.GetInt("hiscore151");
		stagescore152 = PreviewLabs.PlayerPrefs.GetInt("hiscore152");
		stagescore153 = PreviewLabs.PlayerPrefs.GetInt("hiscore153");
		stagescore154 = PreviewLabs.PlayerPrefs.GetInt("hiscore154");
		stagescore155 = PreviewLabs.PlayerPrefs.GetInt("hiscore155");
		stagescore156 = PreviewLabs.PlayerPrefs.GetInt("hiscore156");
		stagescore161 = PreviewLabs.PlayerPrefs.GetInt("hiscore161");
		stagescore162 = PreviewLabs.PlayerPrefs.GetInt("hiscore162");
		stagescore163 = PreviewLabs.PlayerPrefs.GetInt("hiscore163");
		stagescore164 = PreviewLabs.PlayerPrefs.GetInt("hiscore164");
		stagescore165 = PreviewLabs.PlayerPrefs.GetInt("hiscore165");
		stagescore166 = PreviewLabs.PlayerPrefs.GetInt("hiscore166");
		stagescore171 = PreviewLabs.PlayerPrefs.GetInt("hiscore171");
		stagescore172 = PreviewLabs.PlayerPrefs.GetInt("hiscore172");
		stagescore173 = PreviewLabs.PlayerPrefs.GetInt("hiscore173");
		stagescore174 = PreviewLabs.PlayerPrefs.GetInt("hiscore174");
		stagescore175 = PreviewLabs.PlayerPrefs.GetInt("hiscore175");
		stagescore176 = PreviewLabs.PlayerPrefs.GetInt("hiscore176");
		stagescore181 = PreviewLabs.PlayerPrefs.GetInt("hiscore181");
		stagescore182 = PreviewLabs.PlayerPrefs.GetInt("hiscore182");
		stagescore183 = PreviewLabs.PlayerPrefs.GetInt("hiscore183");
		stagescore184 = PreviewLabs.PlayerPrefs.GetInt("hiscore184");
		stagescore185 = PreviewLabs.PlayerPrefs.GetInt("hiscore185");
		stagescore186 = PreviewLabs.PlayerPrefs.GetInt("hiscore186");
		stagescore191 = PreviewLabs.PlayerPrefs.GetInt("hiscore191");
		stagescore192 = PreviewLabs.PlayerPrefs.GetInt("hiscore192");
		stagescore193 = PreviewLabs.PlayerPrefs.GetInt("hiscore193");
		stagescore194 = PreviewLabs.PlayerPrefs.GetInt("hiscore194");
		stagescore195 = PreviewLabs.PlayerPrefs.GetInt("hiscore195");
		stagescore196 = PreviewLabs.PlayerPrefs.GetInt("hiscore196");
		stagescore201 = PreviewLabs.PlayerPrefs.GetInt("hiscore201");
		stagescore202 = PreviewLabs.PlayerPrefs.GetInt("hiscore202");
		stagescore203 = PreviewLabs.PlayerPrefs.GetInt("hiscore203");
		stagescore204 = PreviewLabs.PlayerPrefs.GetInt("hiscore204");
		stagescore205 = PreviewLabs.PlayerPrefs.GetInt("hiscore205");
		stagescore206 = PreviewLabs.PlayerPrefs.GetInt("hiscore206");
	}

	private void stageReset()
	{
		PreviewLabs.PlayerPrefs.SetInt("hiscore11", 0);
		PreviewLabs.PlayerPrefs.SetInt("hiscore12", 0);
		PreviewLabs.PlayerPrefs.SetInt("hiscore13", 0);
		PreviewLabs.PlayerPrefs.SetInt("hiscore14", 0);
		PreviewLabs.PlayerPrefs.SetInt("hiscore15", 0);
		PreviewLabs.PlayerPrefs.SetInt("hiscore16", 0);
		PreviewLabs.PlayerPrefs.SetInt("hiscore21", 0);
		PreviewLabs.PlayerPrefs.SetInt("hiscore22", 0);
		PreviewLabs.PlayerPrefs.SetInt("hiscore23", 0);
		PreviewLabs.PlayerPrefs.SetInt("hiscore24", 0);
		PreviewLabs.PlayerPrefs.SetInt("hiscore25", 0);
		PreviewLabs.PlayerPrefs.SetInt("hiscore26", 0);
		PreviewLabs.PlayerPrefs.SetInt("hiscore31", 0);
		PreviewLabs.PlayerPrefs.SetInt("hiscore32", 0);
		PreviewLabs.PlayerPrefs.SetInt("hiscore33", 0);
		PreviewLabs.PlayerPrefs.SetInt("hiscore34", 0);
		PreviewLabs.PlayerPrefs.SetInt("hiscore35", 0);
		PreviewLabs.PlayerPrefs.SetInt("hiscore36", 0);
		PreviewLabs.PlayerPrefs.SetInt("hiscore41", 0);
		PreviewLabs.PlayerPrefs.SetInt("hiscore42", 0);
		PreviewLabs.PlayerPrefs.SetInt("hiscore43", 0);
		PreviewLabs.PlayerPrefs.SetInt("hiscore44", 0);
		PreviewLabs.PlayerPrefs.SetInt("hiscore45", 0);
		PreviewLabs.PlayerPrefs.SetInt("hiscore46", 0);
		PreviewLabs.PlayerPrefs.SetInt("hiscore51", 0);
		PreviewLabs.PlayerPrefs.SetInt("hiscore52", 0);
		PreviewLabs.PlayerPrefs.SetInt("hiscore53", 0);
		PreviewLabs.PlayerPrefs.SetInt("hiscore54", 0);
		PreviewLabs.PlayerPrefs.SetInt("hiscore55", 0);
		PreviewLabs.PlayerPrefs.SetInt("hiscore56", 0);
		PreviewLabs.PlayerPrefs.SetInt("hiscore61", 0);
		PreviewLabs.PlayerPrefs.SetInt("hiscore62", 0);
		PreviewLabs.PlayerPrefs.SetInt("hiscore63", 0);
		PreviewLabs.PlayerPrefs.SetInt("hiscore64", 0);
		PreviewLabs.PlayerPrefs.SetInt("hiscore65", 0);
		PreviewLabs.PlayerPrefs.SetInt("hiscore66", 0);
		PreviewLabs.PlayerPrefs.SetInt("hiscore71", 0);
		PreviewLabs.PlayerPrefs.SetInt("hiscore72", 0);
		PreviewLabs.PlayerPrefs.SetInt("hiscore73", 0);
		PreviewLabs.PlayerPrefs.SetInt("hiscore74", 0);
		PreviewLabs.PlayerPrefs.SetInt("hiscore75", 0);
		PreviewLabs.PlayerPrefs.SetInt("hiscore76", 0);
		PreviewLabs.PlayerPrefs.SetInt("hiscore81", 0);
		PreviewLabs.PlayerPrefs.SetInt("hiscore82", 0);
		PreviewLabs.PlayerPrefs.SetInt("hiscore83", 0);
		PreviewLabs.PlayerPrefs.SetInt("hiscore84", 0);
		PreviewLabs.PlayerPrefs.SetInt("hiscore85", 0);
		PreviewLabs.PlayerPrefs.SetInt("hiscore86", 0);
		PreviewLabs.PlayerPrefs.SetInt("hiscore91", 0);
		PreviewLabs.PlayerPrefs.SetInt("hiscore92", 0);
		PreviewLabs.PlayerPrefs.SetInt("hiscore93", 0);
		PreviewLabs.PlayerPrefs.SetInt("hiscore94", 0);
		PreviewLabs.PlayerPrefs.SetInt("hiscore95", 0);
		PreviewLabs.PlayerPrefs.SetInt("hiscore96", 0);
		PreviewLabs.PlayerPrefs.SetInt("hiscore101", 0);
		PreviewLabs.PlayerPrefs.SetInt("hiscore102", 0);
		PreviewLabs.PlayerPrefs.SetInt("hiscore103", 0);
		PreviewLabs.PlayerPrefs.SetInt("hiscore104", 0);
		PreviewLabs.PlayerPrefs.SetInt("hiscore105", 0);
		PreviewLabs.PlayerPrefs.SetInt("hiscore106", 0);
		PreviewLabs.PlayerPrefs.SetInt("hiscore111", 0);
		PreviewLabs.PlayerPrefs.SetInt("hiscore112", 0);
		PreviewLabs.PlayerPrefs.SetInt("hiscore113", 0);
		PreviewLabs.PlayerPrefs.SetInt("hiscore114", 0);
		PreviewLabs.PlayerPrefs.SetInt("hiscore115", 0);
		PreviewLabs.PlayerPrefs.SetInt("hiscore116", 0);
		PreviewLabs.PlayerPrefs.SetInt("hiscore121", 0);
		PreviewLabs.PlayerPrefs.SetInt("hiscore122", 0);
		PreviewLabs.PlayerPrefs.SetInt("hiscore123", 0);
		PreviewLabs.PlayerPrefs.SetInt("hiscore124", 0);
		PreviewLabs.PlayerPrefs.SetInt("hiscore125", 0);
		PreviewLabs.PlayerPrefs.SetInt("hiscore126", 0);
		PreviewLabs.PlayerPrefs.SetInt("hiscore131", 0);
		PreviewLabs.PlayerPrefs.SetInt("hiscore132", 0);
		PreviewLabs.PlayerPrefs.SetInt("hiscore133", 0);
		PreviewLabs.PlayerPrefs.SetInt("hiscore134", 0);
		PreviewLabs.PlayerPrefs.SetInt("hiscore135", 0);
		PreviewLabs.PlayerPrefs.SetInt("hiscore136", 0);
		PreviewLabs.PlayerPrefs.SetInt("hiscore141", 0);
		PreviewLabs.PlayerPrefs.SetInt("hiscore142", 0);
		PreviewLabs.PlayerPrefs.SetInt("hiscore143", 0);
		PreviewLabs.PlayerPrefs.SetInt("hiscore144", 0);
		PreviewLabs.PlayerPrefs.SetInt("hiscore145", 0);
		PreviewLabs.PlayerPrefs.SetInt("hiscore146", 0);
		PreviewLabs.PlayerPrefs.SetInt("hiscore151", 0);
		PreviewLabs.PlayerPrefs.SetInt("hiscore152", 0);
		PreviewLabs.PlayerPrefs.SetInt("hiscore153", 0);
		PreviewLabs.PlayerPrefs.SetInt("hiscore154", 0);
		PreviewLabs.PlayerPrefs.SetInt("hiscore155", 0);
		PreviewLabs.PlayerPrefs.SetInt("hiscore156", 0);
		PreviewLabs.PlayerPrefs.SetInt("hiscore161", 0);
		PreviewLabs.PlayerPrefs.SetInt("hiscore162", 0);
		PreviewLabs.PlayerPrefs.SetInt("hiscore163", 0);
		PreviewLabs.PlayerPrefs.SetInt("hiscore164", 0);
		PreviewLabs.PlayerPrefs.SetInt("hiscore165", 0);
		PreviewLabs.PlayerPrefs.SetInt("hiscore166", 0);
		PreviewLabs.PlayerPrefs.SetInt("hiscore171", 0);
		PreviewLabs.PlayerPrefs.SetInt("hiscore172", 0);
		PreviewLabs.PlayerPrefs.SetInt("hiscore173", 0);
		PreviewLabs.PlayerPrefs.SetInt("hiscore174", 0);
		PreviewLabs.PlayerPrefs.SetInt("hiscore175", 0);
		PreviewLabs.PlayerPrefs.SetInt("hiscore176", 0);
		PreviewLabs.PlayerPrefs.SetInt("hiscore181", 0);
		PreviewLabs.PlayerPrefs.SetInt("hiscore182", 0);
		PreviewLabs.PlayerPrefs.SetInt("hiscore183", 0);
		PreviewLabs.PlayerPrefs.SetInt("hiscore184", 0);
		PreviewLabs.PlayerPrefs.SetInt("hiscore185", 0);
		PreviewLabs.PlayerPrefs.SetInt("hiscore186", 0);
		PreviewLabs.PlayerPrefs.SetInt("hiscore191", 0);
		PreviewLabs.PlayerPrefs.SetInt("hiscore192", 0);
		PreviewLabs.PlayerPrefs.SetInt("hiscore193", 0);
		PreviewLabs.PlayerPrefs.SetInt("hiscore194", 0);
		PreviewLabs.PlayerPrefs.SetInt("hiscore195", 0);
		PreviewLabs.PlayerPrefs.SetInt("hiscore196", 0);
		PreviewLabs.PlayerPrefs.SetInt("hiscore201", 0);
		PreviewLabs.PlayerPrefs.SetInt("hiscore202", 0);
		PreviewLabs.PlayerPrefs.SetInt("hiscore203", 0);
		PreviewLabs.PlayerPrefs.SetInt("hiscore204", 0);
		PreviewLabs.PlayerPrefs.SetInt("hiscore205", 0);
		PreviewLabs.PlayerPrefs.SetInt("hiscore206", 0);
		PreviewLabs.PlayerPrefs.Flush();
	}

	public void stageOpen()
	{
		if (stagescore11 == 0)
		{
			PreviewLabs.PlayerPrefs.SetInt("hiscore11", 1);
		}
		if (stagescore12 == 0)
		{
			PreviewLabs.PlayerPrefs.SetInt("hiscore12", 1);
		}
		if (stagescore13 == 0)
		{
			PreviewLabs.PlayerPrefs.SetInt("hiscore13", 1);
		}
		if (stagescore14 == 0)
		{
			PreviewLabs.PlayerPrefs.SetInt("hiscore14", 1);
		}
		if (stagescore15 == 0)
		{
			PreviewLabs.PlayerPrefs.SetInt("hiscore15", 1);
		}
		if (stagescore16 == 0)
		{
			PreviewLabs.PlayerPrefs.SetInt("hiscore16", 1);
		}
		if (stagescore21 == 0)
		{
			PreviewLabs.PlayerPrefs.SetInt("hiscore21", 1);
		}
		if (stagescore22 == 0)
		{
			PreviewLabs.PlayerPrefs.SetInt("hiscore22", 1);
		}
		if (stagescore23 == 0)
		{
			PreviewLabs.PlayerPrefs.SetInt("hiscore23", 1);
		}
		if (stagescore24 == 0)
		{
			PreviewLabs.PlayerPrefs.SetInt("hiscore24", 1);
		}
		if (stagescore25 == 0)
		{
			PreviewLabs.PlayerPrefs.SetInt("hiscore25", 1);
		}
		if (stagescore26 == 0)
		{
			PreviewLabs.PlayerPrefs.SetInt("hiscore26", 1);
		}
		if (stagescore31 == 0)
		{
			PreviewLabs.PlayerPrefs.SetInt("hiscore31", 1);
		}
		if (stagescore32 == 0)
		{
			PreviewLabs.PlayerPrefs.SetInt("hiscore32", 1);
		}
		if (stagescore33 == 0)
		{
			PreviewLabs.PlayerPrefs.SetInt("hiscore33", 1);
		}
		if (stagescore34 == 0)
		{
			PreviewLabs.PlayerPrefs.SetInt("hiscore34", 1);
		}
		if (stagescore35 == 0)
		{
			PreviewLabs.PlayerPrefs.SetInt("hiscore35", 1);
		}
		if (stagescore36 == 0)
		{
			PreviewLabs.PlayerPrefs.SetInt("hiscore36", 1);
		}
		if (stagescore41 == 0)
		{
			PreviewLabs.PlayerPrefs.SetInt("hiscore41", 1);
		}
		if (stagescore42 == 0)
		{
			PreviewLabs.PlayerPrefs.SetInt("hiscore42", 1);
		}
		if (stagescore43 == 0)
		{
			PreviewLabs.PlayerPrefs.SetInt("hiscore43", 1);
		}
		if (stagescore44 == 0)
		{
			PreviewLabs.PlayerPrefs.SetInt("hiscore44", 1);
		}
		if (stagescore45 == 0)
		{
			PreviewLabs.PlayerPrefs.SetInt("hiscore45", 1);
		}
		if (stagescore46 == 0)
		{
			PreviewLabs.PlayerPrefs.SetInt("hiscore46", 1);
		}
		if (stagescore51 == 0)
		{
			PreviewLabs.PlayerPrefs.SetInt("hiscore51", 1);
		}
		if (stagescore52 == 0)
		{
			PreviewLabs.PlayerPrefs.SetInt("hiscore52", 1);
		}
		if (stagescore53 == 0)
		{
			PreviewLabs.PlayerPrefs.SetInt("hiscore53", 1);
		}
		if (stagescore54 == 0)
		{
			PreviewLabs.PlayerPrefs.SetInt("hiscore54", 1);
		}
		if (stagescore55 == 0)
		{
			PreviewLabs.PlayerPrefs.SetInt("hiscore55", 1);
		}
		if (stagescore56 == 0)
		{
			PreviewLabs.PlayerPrefs.SetInt("hiscore56", 1);
		}
		if (stagescore61 == 0)
		{
			PreviewLabs.PlayerPrefs.SetInt("hiscore61", 1);
		}
		if (stagescore62 == 0)
		{
			PreviewLabs.PlayerPrefs.SetInt("hiscore62", 1);
		}
		if (stagescore63 == 0)
		{
			PreviewLabs.PlayerPrefs.SetInt("hiscore63", 1);
		}
		if (stagescore64 == 0)
		{
			PreviewLabs.PlayerPrefs.SetInt("hiscore64", 1);
		}
		if (stagescore65 == 0)
		{
			PreviewLabs.PlayerPrefs.SetInt("hiscore65", 1);
		}
		if (stagescore66 == 0)
		{
			PreviewLabs.PlayerPrefs.SetInt("hiscore66", 1);
		}
		if (stagescore71 == 0)
		{
			PreviewLabs.PlayerPrefs.SetInt("hiscore71", 1);
		}
		if (stagescore72 == 0)
		{
			PreviewLabs.PlayerPrefs.SetInt("hiscore72", 1);
		}
		if (stagescore73 == 0)
		{
			PreviewLabs.PlayerPrefs.SetInt("hiscore73", 1);
		}
		if (stagescore74 == 0)
		{
			PreviewLabs.PlayerPrefs.SetInt("hiscore74", 1);
		}
		if (stagescore75 == 0)
		{
			PreviewLabs.PlayerPrefs.SetInt("hiscore75", 1);
		}
		if (stagescore76 == 0)
		{
			PreviewLabs.PlayerPrefs.SetInt("hiscore76", 1);
		}
		if (stagescore81 == 0)
		{
			PreviewLabs.PlayerPrefs.SetInt("hiscore81", 1);
		}
		if (stagescore82 == 0)
		{
			PreviewLabs.PlayerPrefs.SetInt("hiscore82", 1);
		}
		if (stagescore83 == 0)
		{
			PreviewLabs.PlayerPrefs.SetInt("hiscore83", 1);
		}
		if (stagescore84 == 0)
		{
			PreviewLabs.PlayerPrefs.SetInt("hiscore84", 1);
		}
		if (stagescore85 == 0)
		{
			PreviewLabs.PlayerPrefs.SetInt("hiscore85", 1);
		}
		if (stagescore86 == 0)
		{
			PreviewLabs.PlayerPrefs.SetInt("hiscore86", 1);
		}
		if (stagescore91 == 0)
		{
			PreviewLabs.PlayerPrefs.SetInt("hiscore91", 1);
		}
		if (stagescore92 == 0)
		{
			PreviewLabs.PlayerPrefs.SetInt("hiscore92", 1);
		}
		if (stagescore93 == 0)
		{
			PreviewLabs.PlayerPrefs.SetInt("hiscore93", 1);
		}
		if (stagescore94 == 0)
		{
			PreviewLabs.PlayerPrefs.SetInt("hiscore94", 1);
		}
		if (stagescore95 == 0)
		{
			PreviewLabs.PlayerPrefs.SetInt("hiscore95", 1);
		}
		if (stagescore96 == 0)
		{
			PreviewLabs.PlayerPrefs.SetInt("hiscore96", 1);
		}
		if (stagescore101 == 0)
		{
			PreviewLabs.PlayerPrefs.SetInt("hiscore101", 1);
		}
		if (stagescore102 == 0)
		{
			PreviewLabs.PlayerPrefs.SetInt("hiscore102", 1);
		}
		if (stagescore103 == 0)
		{
			PreviewLabs.PlayerPrefs.SetInt("hiscore103", 1);
		}
		if (stagescore104 == 0)
		{
			PreviewLabs.PlayerPrefs.SetInt("hiscore104", 1);
		}
		if (stagescore105 == 0)
		{
			PreviewLabs.PlayerPrefs.SetInt("hiscore105", 1);
		}
		if (stagescore106 == 0)
		{
			PreviewLabs.PlayerPrefs.SetInt("hiscore106", 1);
		}
		if (stagescore111 == 0)
		{
			PreviewLabs.PlayerPrefs.SetInt("hiscore111", 1);
		}
		if (stagescore112 == 0)
		{
			PreviewLabs.PlayerPrefs.SetInt("hiscore112", 1);
		}
		if (stagescore113 == 0)
		{
			PreviewLabs.PlayerPrefs.SetInt("hiscore113", 1);
		}
		if (stagescore114 == 0)
		{
			PreviewLabs.PlayerPrefs.SetInt("hiscore114", 1);
		}
		if (stagescore115 == 0)
		{
			PreviewLabs.PlayerPrefs.SetInt("hiscore115", 1);
		}
		if (stagescore116 == 0)
		{
			PreviewLabs.PlayerPrefs.SetInt("hiscore116", 1);
		}
		if (stagescore121 == 0)
		{
			PreviewLabs.PlayerPrefs.SetInt("hiscore121", 1);
		}
		if (stagescore122 == 0)
		{
			PreviewLabs.PlayerPrefs.SetInt("hiscore122", 1);
		}
		if (stagescore123 == 0)
		{
			PreviewLabs.PlayerPrefs.SetInt("hiscore123", 1);
		}
		if (stagescore124 == 0)
		{
			PreviewLabs.PlayerPrefs.SetInt("hiscore124", 1);
		}
		if (stagescore125 == 0)
		{
			PreviewLabs.PlayerPrefs.SetInt("hiscore125", 1);
		}
		if (stagescore126 == 0)
		{
			PreviewLabs.PlayerPrefs.SetInt("hiscore126", 1);
		}
		if (stagescore131 == 0)
		{
			PreviewLabs.PlayerPrefs.SetInt("hiscore131", 1);
		}
		if (stagescore132 == 0)
		{
			PreviewLabs.PlayerPrefs.SetInt("hiscore132", 1);
		}
		if (stagescore133 == 0)
		{
			PreviewLabs.PlayerPrefs.SetInt("hiscore133", 1);
		}
		if (stagescore134 == 0)
		{
			PreviewLabs.PlayerPrefs.SetInt("hiscore134", 1);
		}
		if (stagescore135 == 0)
		{
			PreviewLabs.PlayerPrefs.SetInt("hiscore135", 1);
		}
		if (stagescore136 == 0)
		{
			PreviewLabs.PlayerPrefs.SetInt("hiscore136", 1);
		}
		if (stagescore141 == 0)
		{
			PreviewLabs.PlayerPrefs.SetInt("hiscore141", 1);
		}
		if (stagescore142 == 0)
		{
			PreviewLabs.PlayerPrefs.SetInt("hiscore142", 1);
		}
		if (stagescore143 == 0)
		{
			PreviewLabs.PlayerPrefs.SetInt("hiscore143", 1);
		}
		if (stagescore144 == 0)
		{
			PreviewLabs.PlayerPrefs.SetInt("hiscore144", 1);
		}
		if (stagescore145 == 0)
		{
			PreviewLabs.PlayerPrefs.SetInt("hiscore145", 1);
		}
		if (stagescore146 == 0)
		{
			PreviewLabs.PlayerPrefs.SetInt("hiscore146", 1);
		}
		if (stagescore151 == 0)
		{
			PreviewLabs.PlayerPrefs.SetInt("hiscore151", 1);
		}
		if (stagescore152 == 0)
		{
			PreviewLabs.PlayerPrefs.SetInt("hiscore152", 1);
		}
		if (stagescore153 == 0)
		{
			PreviewLabs.PlayerPrefs.SetInt("hiscore153", 1);
		}
		if (stagescore154 == 0)
		{
			PreviewLabs.PlayerPrefs.SetInt("hiscore154", 1);
		}
		if (stagescore155 == 0)
		{
			PreviewLabs.PlayerPrefs.SetInt("hiscore155", 1);
		}
		if (stagescore156 == 0)
		{
			PreviewLabs.PlayerPrefs.SetInt("hiscore156", 1);
		}
		if (stagescore161 == 0)
		{
			PreviewLabs.PlayerPrefs.SetInt("hiscore161", 1);
		}
		if (stagescore162 == 0)
		{
			PreviewLabs.PlayerPrefs.SetInt("hiscore162", 1);
		}
		if (stagescore163 == 0)
		{
			PreviewLabs.PlayerPrefs.SetInt("hiscore163", 1);
		}
		if (stagescore164 == 0)
		{
			PreviewLabs.PlayerPrefs.SetInt("hiscore164", 1);
		}
		if (stagescore165 == 0)
		{
			PreviewLabs.PlayerPrefs.SetInt("hiscore165", 1);
		}
		if (stagescore166 == 0)
		{
			PreviewLabs.PlayerPrefs.SetInt("hiscore166", 1);
		}
		if (stagescore171 == 0)
		{
			PreviewLabs.PlayerPrefs.SetInt("hiscore171", 1);
		}
		if (stagescore172 == 0)
		{
			PreviewLabs.PlayerPrefs.SetInt("hiscore172", 1);
		}
		if (stagescore173 == 0)
		{
			PreviewLabs.PlayerPrefs.SetInt("hiscore173", 1);
		}
		if (stagescore174 == 0)
		{
			PreviewLabs.PlayerPrefs.SetInt("hiscore174", 1);
		}
		if (stagescore175 == 0)
		{
			PreviewLabs.PlayerPrefs.SetInt("hiscore175", 1);
		}
		if (stagescore176 == 0)
		{
			PreviewLabs.PlayerPrefs.SetInt("hiscore176", 1);
		}
		if (stagescore181 == 0)
		{
			PreviewLabs.PlayerPrefs.SetInt("hiscore181", 1);
		}
		if (stagescore182 == 0)
		{
			PreviewLabs.PlayerPrefs.SetInt("hiscore182", 1);
		}
		if (stagescore183 == 0)
		{
			PreviewLabs.PlayerPrefs.SetInt("hiscore183", 1);
		}
		if (stagescore184 == 0)
		{
			PreviewLabs.PlayerPrefs.SetInt("hiscore184", 1);
		}
		if (stagescore185 == 0)
		{
			PreviewLabs.PlayerPrefs.SetInt("hiscore185", 1);
		}
		if (stagescore186 == 0)
		{
			PreviewLabs.PlayerPrefs.SetInt("hiscore186", 1);
		}
		if (stagescore191 == 0)
		{
			PreviewLabs.PlayerPrefs.SetInt("hiscore191", 1);
		}
		if (stagescore192 == 0)
		{
			PreviewLabs.PlayerPrefs.SetInt("hiscore192", 1);
		}
		if (stagescore193 == 0)
		{
			PreviewLabs.PlayerPrefs.SetInt("hiscore193", 1);
		}
		if (stagescore194 == 0)
		{
			PreviewLabs.PlayerPrefs.SetInt("hiscore194", 1);
		}
		if (stagescore195 == 0)
		{
			PreviewLabs.PlayerPrefs.SetInt("hiscore195", 1);
		}
		if (stagescore196 == 0)
		{
			PreviewLabs.PlayerPrefs.SetInt("hiscore196", 1);
		}
		if (stagescore201 == 0)
		{
			PreviewLabs.PlayerPrefs.SetInt("hiscore201", 1);
		}
		if (stagescore202 == 0)
		{
			PreviewLabs.PlayerPrefs.SetInt("hiscore202", 1);
		}
		if (stagescore203 == 0)
		{
			PreviewLabs.PlayerPrefs.SetInt("hiscore203", 1);
		}
		if (stagescore204 == 0)
		{
			PreviewLabs.PlayerPrefs.SetInt("hiscore204", 1);
		}
		if (stagescore205 == 0)
		{
			PreviewLabs.PlayerPrefs.SetInt("hiscore205", 1);
		}
		if (stagescore206 == 0)
		{
			PreviewLabs.PlayerPrefs.SetInt("hiscore206", 1);
		}
		PreviewLabs.PlayerPrefs.Flush();
		checkScore();
	}
}
