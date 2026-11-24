using EleckTek;
using PreviewLabs;
using UnityEngine;

public class EZButtoncs : MonoBehaviour
{
	public int rsC;

	public UIButton conti;

	public UIButton rsensor;

	public UIButton confirm;

	public UIRadioBtn rbn1;

	public UIRadioBtn rbn2;

	public UIRadioBtn rbn3;

	public UIRadioBtn rbn4;

	public UIRadioBtn rbn5;

	public int moneyC;

	public SpriteText gold;

	public SimpleSprite loading;

	public UIStateToggleBtn toggleBtn1;

	public UIStateToggleBtn toggleBtn;

	public UIButton button3;

	public UIButton button4;

	public UIButton button5;

	public UIButton button6;

	public UIButton button7;

	public UIButton pausebtn;

	public UIButton runBtn;

	public UIButton quitbtn;

	public UIButton retry;

	public UIButton level;

	public UIButton retry2;

	public UIButton level2;

	public UIButton next;

	public UIButton retry3;

	public UIButton level3;

	public UIButton button8;

	public UIButton button9;

	public bool turnedoff1;

	public bool turnedoff;

	public bool btpress;

	public bool btactive;

	public bool btpress4;

	public bool btactive4;

	public bool btpress5;

	public bool btactive5;

	public bool btpress6;

	public bool btactive6;

	public bool btpress7;

	public bool btactive7;

	public bool btpress8;

	public bool btactive8;

	public bool btpressR;

	public bool btactiveR;

	public bool btpress88;

	public bool btactive88;

	public bool btpress99;

	public bool btactive99;

	public bool btpressC;

	public PauseController pauseControllers;

	private int loaded;

	public LoadingComponent loadTool;

	private void Awake()
	{
		pauseControllers = GameObject.Find("Pause Controller").GetComponent<PauseController>();
		rsC = PreviewLabs.PlayerPrefs.GetInt("rs");
		if (rsC == 0)
		{
			rsC = 4;
		}
	}

	private void Start()
	{
		if (rsC == 1)
		{
			rbn1.SetState(0);
		}
		if (rsC == 2)
		{
			rbn2.SetState(0);
		}
		if (rsC == 3)
		{
			rbn3.SetState(0);
		}
		if (rsC == 4)
		{
			rbn4.SetState(0);
		}
		if (rsC == 5)
		{
			rbn5.SetState(0);
		}
		conti.AddInputDelegate(ICconti);
		rsensor.AddInputDelegate(ICrsensor);
		confirm.AddInputDelegate(ICconfirm);
		rbn1.AddInputDelegate(ICrbn1);
		rbn2.AddInputDelegate(ICrbn2);
		rbn3.AddInputDelegate(ICrbn3);
		rbn4.AddInputDelegate(ICrbn4);
		rbn5.AddInputDelegate(ICrbn5);
		moneyC = ES2.Load<int>("file.es?encrypt=true&password=enMoney");
		gold.Text = string.Empty + moneyC;
		loaded = Application.loadedLevel;
		button3.AddInputDelegate(Inputcheck3);
		button4.AddInputDelegate(Inputcheck4);
		button5.AddInputDelegate(Inputcheck52);
		button6.AddInputDelegate(Inputcheck62);
		button7.AddInputDelegate(Inputcheck72);
		button8.AddInputDelegate(Inputcheck12);
		button9.AddInputDelegate(Inputcheck13);
		pausebtn.AddInputDelegate(ICpause);
		runBtn.AddInputDelegate(ICrunBtn);
		quitbtn.AddInputDelegate(ICquit);
		retry.AddInputDelegate(Inputcheck5);
		level.AddInputDelegate(Inputcheck7);
		retry2.AddInputDelegate(Inputcheck8);
		level2.AddInputDelegate(Inputcheck9);
		next.AddInputDelegate(Inputcheck14);
		retry3.AddInputDelegate(Inputcheck10);
		level3.AddInputDelegate(Inputcheck11);
		toggleBtn1.AddValueChangedDelegate(MyValueChangedDelegate1);
		toggleBtn.AddValueChangedDelegate(MyValueChangedDelegate);
	}

	private void ICconti(ref POINTER_INFO ptr)
	{
		if (ptr.evt == POINTER_INFO.INPUT_EVENT.PRESS)
		{
			btpressC = true;
		}
		else
		{
			btpressC = false;
		}
	}

	private void ICrsensor(ref POINTER_INFO ptr)
	{
		if (ptr.evt == POINTER_INFO.INPUT_EVENT.PRESS)
		{
			conti.Hide(true);
			level.Hide(true);
			retry.Hide(true);
			rsensor.Hide(true);
			quitbtn.Hide(true);
			confirm.Hide(false);
			rbn1.Hide(false);
			rbn2.Hide(false);
			rbn3.Hide(false);
			rbn4.Hide(false);
			rbn5.Hide(false);
		}
	}

	private void ICconfirm(ref POINTER_INFO ptr)
	{
		if (ptr.evt == POINTER_INFO.INPUT_EVENT.PRESS)
		{
			confirm.Hide(true);
			rbn1.Hide(true);
			rbn2.Hide(true);
			rbn3.Hide(true);
			rbn4.Hide(true);
			rbn5.Hide(true);
			conti.Hide(false);
			level.Hide(false);
			retry.Hide(false);
			rsensor.Hide(false);
			quitbtn.Hide(false);
		}
	}

	private void ICrbn1(ref POINTER_INFO ptr)
	{
		if (ptr.evt == POINTER_INFO.INPUT_EVENT.PRESS)
		{
			rsC = 1;
			PreviewLabs.PlayerPrefs.SetInt("rs", 1);
			PreviewLabs.PlayerPrefs.Flush();
		}
	}

	private void ICrbn2(ref POINTER_INFO ptr)
	{
		if (ptr.evt == POINTER_INFO.INPUT_EVENT.PRESS)
		{
			rsC = 2;
			PreviewLabs.PlayerPrefs.SetInt("rs", 2);
			PreviewLabs.PlayerPrefs.Flush();
		}
	}

	private void ICrbn3(ref POINTER_INFO ptr)
	{
		if (ptr.evt == POINTER_INFO.INPUT_EVENT.PRESS)
		{
			rsC = 3;
			PreviewLabs.PlayerPrefs.SetInt("rs", 3);
			PreviewLabs.PlayerPrefs.Flush();
		}
	}

	private void ICrbn4(ref POINTER_INFO ptr)
	{
		if (ptr.evt == POINTER_INFO.INPUT_EVENT.PRESS)
		{
			rsC = 4;
			PreviewLabs.PlayerPrefs.SetInt("rs", 4);
			PreviewLabs.PlayerPrefs.Flush();
		}
	}

	private void ICrbn5(ref POINTER_INFO ptr)
	{
		if (ptr.evt == POINTER_INFO.INPUT_EVENT.PRESS)
		{
			rsC = 5;
			PreviewLabs.PlayerPrefs.SetInt("rs", 5);
			PreviewLabs.PlayerPrefs.Flush();
		}
	}

	public void getTen()
	{
		moneyC += 10;
		ES2.Save(moneyC, "file.es?encrypt=true&password=enMoney");
		gold.Text = string.Empty + moneyC;
	}

	public void getTenTen()
	{
		moneyC += 100;
		PreviewLabs.PlayerPrefs.SetInt("money", moneyC);
		PreviewLabs.PlayerPrefs.Flush();
		gold.Text = string.Empty + moneyC;
	}

	public void getTenTenTen()
	{
		moneyC += 1000;
		PreviewLabs.PlayerPrefs.SetInt("money", moneyC);
		PreviewLabs.PlayerPrefs.Flush();
		gold.Text = string.Empty + moneyC;
	}

	public void getTenTenTenTen()
	{
		moneyC += 10000;
		PreviewLabs.PlayerPrefs.SetInt("money", moneyC);
		PreviewLabs.PlayerPrefs.Flush();
		gold.Text = string.Empty + moneyC;
	}

	private void MyValueChangedDelegate1(IUIObject obj)
	{
		if (toggleBtn1 == obj)
		{
			if (toggleBtn1.StateNum != 0)
			{
				turnedoff1 = true;
				turnedoff = true;
				toggleBtn.Hide(true);
			}
			else
			{
				turnedoff1 = false;
				turnedoff = false;
				toggleBtn.SetToggleState(0);
				toggleBtn.Hide(false);
			}
		}
	}

	private void MyValueChangedDelegate(IUIObject obj)
	{
		if (toggleBtn == obj)
		{
			if (toggleBtn.StateNum != 0)
			{
				turnedoff = true;
			}
			else
			{
				turnedoff = false;
			}
		}
	}

	private void Inputcheck3(ref POINTER_INFO ptr)
	{
		if (ptr.evt == POINTER_INFO.INPUT_EVENT.PRESS)
		{
			btpress = true;
			btactive = true;
		}
		else
		{
			btpress = false;
		}
		if (ptr.evt == POINTER_INFO.INPUT_EVENT.RELEASE || ptr.evt == POINTER_INFO.INPUT_EVENT.TAP || ptr.evt == POINTER_INFO.INPUT_EVENT.RELEASE_OFF)
		{
			btactive = false;
		}
	}

	private void Inputcheck4(ref POINTER_INFO ptr)
	{
		if (ptr.evt == POINTER_INFO.INPUT_EVENT.PRESS)
		{
			btpress4 = true;
			btactive4 = true;
			if (turnedoff1)
			{
				turnedoff1 = false;
				toggleBtn1.SetToggleState(0);
			}
		}
		else
		{
			btpress4 = false;
		}
		if (ptr.evt == POINTER_INFO.INPUT_EVENT.RELEASE || ptr.evt == POINTER_INFO.INPUT_EVENT.TAP || ptr.evt == POINTER_INFO.INPUT_EVENT.RELEASE_OFF)
		{
			btactive4 = false;
		}
	}

	private void Inputcheck52(ref POINTER_INFO ptr)
	{
		if (ptr.evt == POINTER_INFO.INPUT_EVENT.PRESS)
		{
			btpress5 = true;
			btactive5 = true;
		}
		else
		{
			btpress5 = false;
		}
		if (ptr.evt == POINTER_INFO.INPUT_EVENT.RELEASE || ptr.evt == POINTER_INFO.INPUT_EVENT.TAP || ptr.evt == POINTER_INFO.INPUT_EVENT.RELEASE_OFF)
		{
			btactive5 = false;
		}
	}

	private void Inputcheck62(ref POINTER_INFO ptr)
	{
		if (ptr.evt == POINTER_INFO.INPUT_EVENT.PRESS)
		{
			btpress6 = true;
			btactive6 = true;
		}
		else
		{
			btpress6 = false;
		}
		if (ptr.evt == POINTER_INFO.INPUT_EVENT.RELEASE || ptr.evt == POINTER_INFO.INPUT_EVENT.TAP || ptr.evt == POINTER_INFO.INPUT_EVENT.RELEASE_OFF)
		{
			btactive6 = false;
		}
	}

	private void Inputcheck72(ref POINTER_INFO ptr)
	{
		if (ptr.evt == POINTER_INFO.INPUT_EVENT.PRESS)
		{
			btpress7 = true;
			btactive7 = true;
		}
		else
		{
			btpress7 = false;
		}
		if (ptr.evt == POINTER_INFO.INPUT_EVENT.RELEASE || ptr.evt == POINTER_INFO.INPUT_EVENT.TAP || ptr.evt == POINTER_INFO.INPUT_EVENT.RELEASE_OFF)
		{
			btactive7 = false;
		}
	}

	private void ICpause(ref POINTER_INFO ptr)
	{
		if (ptr.evt == POINTER_INFO.INPUT_EVENT.PRESS)
		{
			btpress8 = true;
			btactive8 = true;
		}
		else
		{
			btpress8 = false;
		}
		if (ptr.evt == POINTER_INFO.INPUT_EVENT.RELEASE || ptr.evt == POINTER_INFO.INPUT_EVENT.TAP || ptr.evt == POINTER_INFO.INPUT_EVENT.RELEASE_OFF)
		{
			btactive8 = false;
		}
	}

	private void ICrunBtn(ref POINTER_INFO ptr)
	{
		if (ptr.evt == POINTER_INFO.INPUT_EVENT.PRESS)
		{
			btpressR = true;
			btactiveR = true;
		}
		else
		{
			btpressR = false;
		}
		if (ptr.evt == POINTER_INFO.INPUT_EVENT.RELEASE || ptr.evt == POINTER_INFO.INPUT_EVENT.TAP || ptr.evt == POINTER_INFO.INPUT_EVENT.RELEASE_OFF)
		{
			btactiveR = false;
		}
	}

	private void ICquit(ref POINTER_INFO ptr)
	{
		if (ptr.evt == POINTER_INFO.INPUT_EVENT.PRESS)
		{
			Debug.Log("quitpressed");
			Application.Quit();
		}
	}

	private void Inputcheck5(ref POINTER_INFO ptr)
	{
		if (ptr.evt == POINTER_INFO.INPUT_EVENT.PRESS)
		{
			loading.Hide(false);
			loadTool.levelName = loaded;
			loadTool.LoadNextLevel();
		}
	}

	private void Inputcheck6(ref POINTER_INFO ptr)
	{
		if (ptr.evt == POINTER_INFO.INPUT_EVENT.PRESS)
		{
			loading.Hide(false);
		}
	}

	private void Inputcheck7(ref POINTER_INFO ptr)
	{
		if (ptr.evt == POINTER_INFO.INPUT_EVENT.PRESS)
		{
			loading.Hide(false);
			loadTool.levelName = 1;
			loadTool.LoadNextLevel();
			Debug.Log("press");
		}
	}

	private void Inputcheck8(ref POINTER_INFO ptr)
	{
		if (ptr.evt == POINTER_INFO.INPUT_EVENT.PRESS)
		{
			loading.Hide(false);
			loadTool.levelName = loaded;
			loadTool.LoadNextLevel();
		}
	}

	private void Inputcheck9(ref POINTER_INFO ptr)
	{
		if (ptr.evt == POINTER_INFO.INPUT_EVENT.PRESS)
		{
			loading.Hide(false);
			loadTool.levelName = 1;
			loadTool.LoadNextLevel();
		}
	}

	private void Inputcheck10(ref POINTER_INFO ptr)
	{
		if (ptr.evt == POINTER_INFO.INPUT_EVENT.PRESS)
		{
			loading.Hide(false);
			loadTool.levelName = loaded;
			loadTool.LoadNextLevel();
		}
	}

	private void Inputcheck11(ref POINTER_INFO ptr)
	{
		if (ptr.evt == POINTER_INFO.INPUT_EVENT.PRESS)
		{
			loading.Hide(false);
			loadTool.levelName = 1;
			loadTool.LoadNextLevel();
		}
	}

	private void Inputcheck12(ref POINTER_INFO ptr)
	{
		if (ptr.evt == POINTER_INFO.INPUT_EVENT.PRESS)
		{
			btpress88 = true;
			btactive88 = true;
		}
		else
		{
			btpress88 = false;
		}
		if (ptr.evt == POINTER_INFO.INPUT_EVENT.RELEASE || ptr.evt == POINTER_INFO.INPUT_EVENT.TAP || ptr.evt == POINTER_INFO.INPUT_EVENT.RELEASE_OFF)
		{
			btactive88 = false;
		}
	}

	private void Inputcheck13(ref POINTER_INFO ptr)
	{
		if (ptr.evt == POINTER_INFO.INPUT_EVENT.PRESS)
		{
			btpress99 = true;
			btactive99 = true;
		}
		else
		{
			btpress99 = false;
		}
		if (ptr.evt == POINTER_INFO.INPUT_EVENT.RELEASE || ptr.evt == POINTER_INFO.INPUT_EVENT.TAP || ptr.evt == POINTER_INFO.INPUT_EVENT.RELEASE_OFF)
		{
			btactive99 = false;
		}
	}

	private void Inputcheck14(ref POINTER_INFO ptr)
	{
		if (ptr.evt == POINTER_INFO.INPUT_EVENT.PRESS)
		{
			loading.Hide(false);
			loadTool.levelName = loaded + 1;
			loadTool.LoadNextLevel();
		}
	}
}
