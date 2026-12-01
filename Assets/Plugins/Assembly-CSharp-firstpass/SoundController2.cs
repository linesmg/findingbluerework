using UnityEngine;

public class SoundController2 : MonoBehaviour
{
	public AudioClip s1;

	public AudioClip s2;

	public AudioClip s3;

	public float s1speed;

	public float s2speed;

	public float s1volume = 0.5f;

	public float s2volume = 0.5f;

	public bool playIn;

	public bool playIn2;

	public GameObject go;

	private AudioSource s1Source;

	public AudioSource s2Source;

	public AudioSource s3Source;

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
		gameObject.GetComponent<AudioSource>().volume = s2volume * PlayerPrefs.GetFloat("SoundVolume", 1f);
		return gameObject.GetComponent<AudioSource>();
	}

	private void Start()
	{
		s1Source = CreateAudioSource(s1);
		s2Source = CreateAudioSource2(s2);
		s3Source = CreateAudioSource2(s3);
	}

	private void Update()
	{
		if (playIn)
		{
			s1Source.pitch = s1speed;
			s1Source.volume = s1volume * PlayerPrefs.GetFloat("MusicVolume", 1f);
		}
		else
		{
			s1Source.volume = 0f;
		}
		s2Source.volume = s2volume * PlayerPrefs.GetFloat("SoundVolume", 1f);
	}
}
