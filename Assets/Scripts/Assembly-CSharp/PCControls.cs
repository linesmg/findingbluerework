using UnityEngine;

public class PCControls : MonoBehaviour
{
	private static PCControls instance;

	private EZButtoncs ez;

	private bool paused;

	private bool firePress;

	private bool switchPress;

	private bool usePress;

	private bool jumpPress;

	private bool missilePress;

	private bool pausePress;

	private bool resumePress;

	private bool fireHeld;

	private bool jumpHeld;

	private bool runHeld;

	private bool missileHeld;

	private bool gasHeld;

	private bool brakeHeld;

	private bool aimHeld;

	[RuntimeInitializeOnLoadMethod]
	private static void Spawn()
	{
		if (instance == null)
		{
			new GameObject("PCControls").AddComponent<PCControls>();
		}
	}

	private void Awake()
	{
		if (instance != null && instance != this)
		{
			Object.Destroy(base.gameObject);
			return;
		}
		instance = this;
		Object.DontDestroyOnLoad(base.gameObject);
	}

	private void OnLevelWasLoaded(int level)
	{
		ez = null;
		paused = false;
	}

	private void Update()
	{
		if (ez == null)
		{
			ez = Object.FindObjectOfType<EZButtoncs>();
			if (ez == null)
			{
				SetCursorLocked(false);
				return;
			}
		}
		ClearLastFramePresses();
		if (PortFreeCam.Active)
		{
			Hold(ref ez.btactive, ref fireHeld, false);
			Hold(ref ez.btactive6, ref jumpHeld, false);
			Hold(ref ez.btactive7, ref missileHeld, false);
			Hold(ref ez.btactiveR, ref runHeld, false);
			Hold(ref ez.btactive88, ref gasHeld, false);
			Hold(ref ez.btactive99, ref brakeHeld, false);
			SetCursorLocked(true);
			return;
		}
		bool flag = Input.GetMouseButtonDown(0) || Input.GetKeyDown(KeyCode.LeftControl);
		bool keyHeld = Input.GetMouseButton(0) || Input.GetKey(KeyCode.LeftControl);
		bool flag2 = paused || Input.GetKey(KeyCode.LeftAlt) || Time.timeScale == 0f;
		if (!flag2)
		{
			if (flag)
			{
				ez.btpress = true;
				firePress = true;
			}
			Hold(ref ez.btactive, ref fireHeld, keyHeld);
		}
		else
		{
			Hold(ref ez.btactive, ref fireHeld, false);
		}
		if (Input.GetKeyDown(KeyCode.Q) || Input.GetAxis("Mouse ScrollWheel") != 0f)
		{
			ez.btpress4 = true;
			switchPress = true;
		}
		if (Input.GetKeyDown(KeyCode.E))
		{
			ez.btpress5 = true;
			usePress = true;
		}
		if (Input.GetKeyDown(KeyCode.Space))
		{
			ez.btpress6 = true;
			jumpPress = true;
		}
		Hold(ref ez.btactive6, ref jumpHeld, Input.GetKey(KeyCode.Space));
		if (Input.GetKeyDown(KeyCode.F))
		{
			ez.btpress7 = true;
			missilePress = true;
		}
		Hold(ref ez.btactive7, ref missileHeld, Input.GetKey(KeyCode.F));
		Hold(ref ez.btactiveR, ref runHeld, Input.GetKey(KeyCode.LeftShift));
		if (Input.GetMouseButton(1) && !flag2)
		{
			ez.turnedoff1 = true;
			ez.turnedoff = true;
			aimHeld = true;
		}
		else if (aimHeld)
		{
			ez.turnedoff1 = false;
			ez.turnedoff = false;
			aimHeld = false;
		}
		Hold(ref ez.btactive88, ref gasHeld, Input.GetKey(KeyCode.W) || Input.GetKey(KeyCode.UpArrow));
		Hold(ref ez.btactive99, ref brakeHeld, Input.GetKey(KeyCode.S) || Input.GetKey(KeyCode.DownArrow));
		if (Input.GetKeyDown(KeyCode.Escape) || Input.GetKeyDown(KeyCode.P))
		{
			if (!paused)
			{
				ez.btpress8 = true;
				pausePress = true;
			}
			else
			{
				ez.btpressC = true;
				resumePress = true;
			}
			paused = !paused;
		}
		if (paused && ez.btpressC && !resumePress)
		{
			paused = false;
		}
		SetCursorLocked(!flag2);
	}

	private void ClearLastFramePresses()
	{
		if (firePress)
		{
			ez.btpress = false;
			firePress = false;
		}
		if (switchPress)
		{
			ez.btpress4 = false;
			switchPress = false;
		}
		if (usePress)
		{
			ez.btpress5 = false;
			usePress = false;
		}
		if (jumpPress)
		{
			ez.btpress6 = false;
			jumpPress = false;
		}
		if (missilePress)
		{
			ez.btpress7 = false;
			missilePress = false;
		}
		if (pausePress)
		{
			ez.btpress8 = false;
			pausePress = false;
		}
		if (resumePress)
		{
			ez.btpressC = false;
			resumePress = false;
		}
	}

	private static void Hold(ref bool flag, ref bool ours, bool keyHeld)
	{
		if (keyHeld)
		{
			flag = true;
			ours = true;
		}
		else if (ours)
		{
			flag = false;
			ours = false;
		}
	}

	private static void SetCursorLocked(bool locked)
	{
		Cursor.lockState = (locked ? CursorLockMode.Locked : CursorLockMode.None);
		Cursor.visible = !locked;
	}
}
