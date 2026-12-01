using UnityEngine;

public class SoundController1 : MonoBehaviour
{
	public AudioClip s1;

	public AudioClip s2;

	public AudioClip s3;

	public float s1speed = 1f;

	public float s2speed = 1f;

	public float s1volume = 0.5f;

	public float s2volume = 0.5f;

	public bool playIn;

	public GameObject go;

	private AudioSource s1Source;

	public AudioSource s2Source;

	public AudioSource s3Source;

	public GameObject stObject;

	private SaveTool stScript;

	private Vector3 lastPos;

	private AudioSource CreateAudioSource(AudioClip clip)
	{
		GameObject gameObject = new GameObject("audio");
		gameObject.tag = "Pause";
		gameObject.transform.parent = base.transform;
		gameObject.transform.localPosition = Vector3.zero;
		gameObject.transform.localRotation = Quaternion.identity;
		AudioSource src = gameObject.AddComponent<AudioSource>();
		src.clip = clip;
		src.loop = true;
		src.volume = 0f;
		src.rolloffMode = AudioRolloffMode.Linear;
		src.maxDistance = 15f;
		if (clip != null)
		{
			src.Play();
		}
		PortAudio.MakePositional(src);
		return src;
	}

	private AudioSource CreateAudioSource2(AudioClip clip)
	{
		GameObject gameObject = new GameObject("audio");
		gameObject.transform.parent = base.transform;
		gameObject.transform.localPosition = Vector3.zero;
		gameObject.transform.localRotation = Quaternion.identity;
		AudioSource src = gameObject.AddComponent<AudioSource>();
		src.clip = clip;
		src.loop = false;
		src.volume = s2volume * PlayerPrefs.GetFloat("SoundVolume", 1f);
		src.rolloffMode = AudioRolloffMode.Linear;
		src.maxDistance = 20f;
		PortAudio.MakePositional(src);
		return src;
	}

	private void Awake()
	{
		if (stObject == null)
		{
			stObject = GameObject.Find("SaveTool");
		}
	}

	private void Start()
	{
		if (stObject != null)
		{
			stScript = stObject.GetComponent<SaveTool>();
		}
		lastPos = base.transform.position;
		s1Source = CreateAudioSource(s1);
		s2Source = CreateAudioSource2(s2);
		s3Source = CreateAudioSource2(s3);
	}

	private void Update()
	{
		if (s1Source == null)
		{
			return;
		}
		float movedSpeed = (Time.deltaTime > 0f) ? (Vector3.Distance(base.transform.position, lastPos) / Time.deltaTime) : 0f;
		lastPos = base.transform.position;

		bool soundAllowed = (stScript == null) || (stScript.soundOn == 0 && !stScript.eventOn);
		if (playIn && soundAllowed && s1 != null && movedSpeed > 0.3f)
		{
			s1Source.pitch = (s1speed > 0f) ? s1speed : 1f;
			s1Source.volume = s1volume * PlayerPrefs.GetFloat("SoundVolume", 1f);
		}
		else
		{
			s1Source.volume = 0f;
		}
	}
}
