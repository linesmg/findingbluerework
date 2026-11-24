using UnityEngine;

public class TimeBombS : MonoBehaviour
{
	public bool bombstart;

	public SpriteText display;

	public Vector2 FontPosOffset = new Vector2(14f, 13f);

	public float FontBackMargin = 8f;

	public float FontBackSizeOffset = -29f;

	public Vector2 DigitalPosition = new Vector2(0f, 0f);

	private Vector2 m_StartPosition = new Vector2(0f, 0f);

	public Color DigitalNumbersColor = Color.red;

	private float m_TimeBombNumberAlpha = 1f;

	private float m_TimeBombFlashAlpha;

	public float BombTime = 11f;

	private int m_LastSecond;

	private vp_Timer.Handle m_Timer = new vp_Timer.Handle();

	private vp_Timer.Handle m_NumberBlinkTimer = new vp_Timer.Handle();

	private vp_Timer.Handle m_ExplosionDelayTimer = new vp_Timer.Handle();

	public Texture ImagePixel;

	public Texture ImageDigitalDisplay;

	public AudioClip m_ExplosionSound;

	public AudioClip m_BlipSound;

	public AudioClip m_RumbleFadeInSound;

	public AudioClip m_SoftTickLoopSound;

	public GUISkin Skin;

	public SaveTool stScript;

	private void Awake()
	{
	}

	private void Start()
	{
		m_StartPosition = DigitalPosition;
	}

	private void Update()
	{
		DrawDigital();
	}

	private void DrawDigital()
	{
		display.Text = vp_TimeUtility.TimeToString(m_Timer.DurationLeft, false, true, true, false, true, false);
		if (!m_Timer.Active)
		{
			return;
		}
		if (!GetComponent<AudioSource>().isPlaying && stScript.soundOn == 0)
		{
			GetComponent<AudioSource>().Play();
		}
		if (m_LastSecond != vp_TimeUtility.TimeToUnits(m_Timer.Duration).seconds)
		{
			if (stScript.soundOn == 0)
			{
				GetComponent<AudioSource>().PlayOneShot(m_BlipSound);
			}
			m_LastSecond = vp_TimeUtility.TimeToUnits(m_Timer.Duration).seconds;
		}
	}

	private void DoTimeBombFlash()
	{
		if (m_TimeBombFlashAlpha > 0f)
		{
			m_TimeBombFlashAlpha -= Time.deltaTime * 0.33f;
			GUI.color = new Color(1f, 1f, 1f, m_TimeBombFlashAlpha);
			GUI.DrawTexture(new Rect(0f, 0f, Screen.width, Screen.height), ImagePixel);
		}
	}

	public void ScheduleBomb(float time)
	{
		vp_Timer.In(time, () =>
		{
			vp_Timer.In(0.33f, () =>
			{
				if (m_TimeBombNumberAlpha == 0f)
				{
					m_TimeBombNumberAlpha = 1f;
				}
				else
				{
					m_TimeBombNumberAlpha = 0f;
				}
			}, 7, m_NumberBlinkTimer);
			vp_Timer.In(2.66f, () =>
			{
				m_TimeBombFlashAlpha = 2.5f;
				m_TimeBombNumberAlpha = 1f;
				DigitalPosition = m_StartPosition;
			}, m_ExplosionDelayTimer);
		}, m_Timer);
	}

	private void CancelBomb()
	{
		if (stScript.soundOn == 0)
		{
			GetComponent<AudioSource>().Stop();
		}
		DigitalPosition = m_StartPosition;
		m_Timer.Cancel();
		m_TimeBombNumberAlpha = 1f;
		m_NumberBlinkTimer.Cancel();
		m_ExplosionDelayTimer.Cancel();
	}
}
