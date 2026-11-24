using UnityEngine;

public class SoundController3 : MonoBehaviour
{
	public AudioClip s1;

	public AudioClip s2;

	public AudioClip s3;

	public float s1speed;

	public float s2speed;

	public float s1volume = 0.5f;

	public float s2volume = 0.5f;

	public bool playIn;

	public GameObject go;

	private AudioSource s1Source;

	public AudioSource s2Source;

	public AudioSource s3Source;

	public GameObject stObject;

	private SaveTool stScript;

	private AudioSource CreateAudioSource(AudioClip clip)
	{
		GameObject gameObject = new GameObject("audio");
		gameObject.transform.parent = base.transform;
		gameObject.transform.localPosition = Vector3.zero;
		gameObject.transform.localRotation = Quaternion.identity;
		gameObject.AddComponent(typeof(AudioSource));
		gameObject.GetComponent<AudioSource>().clip = clip;
		gameObject.GetComponent<AudioSource>().loop = true;
		gameObject.GetComponent<AudioSource>().volume = 0f;
		gameObject.GetComponent<AudioSource>().Play();
		PortAudio.MakePositional(gameObject.GetComponent<AudioSource>());
		return gameObject.GetComponent<AudioSource>();
	}

	private AudioSource CreateAudioSource2(AudioClip clip)
	{
		GameObject gameObject = new GameObject("audio");
		gameObject.transform.parent = base.transform;
		gameObject.transform.localPosition = Vector3.zero;
		gameObject.transform.localRotation = Quaternion.identity;
		gameObject.AddComponent(typeof(AudioSource));
		gameObject.GetComponent<AudioSource>().clip = clip;
		gameObject.GetComponent<AudioSource>().loop = false;
		gameObject.GetComponent<AudioSource>().volume = s2volume;
		PortAudio.MakePositional(gameObject.GetComponent<AudioSource>());
		return gameObject.GetComponent<AudioSource>();
	}

	private void Start()
	{
		stScript = stObject.GetComponent<SaveTool>();
		s1Source = CreateAudioSource(s1);
		s2Source = CreateAudioSource2(s2);
		s3Source = CreateAudioSource2(s3);
	}

	private void Update()
	{
		if (playIn && stScript.soundOn == 0 && !stScript.eventOn)
		{
			s1Source.pitch = s1speed;
			s1Source.volume = s1volume;
		}
		else
		{
			s1Source.volume = 0f;
		}
	}
}
