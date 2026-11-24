using UnityEngine;

[RequireComponent(typeof(CarController))]
[RequireComponent(typeof(Drivetrain))]
public class SoundController : MonoBehaviour
{
	public AudioClip engine;

	public AudioClip skid;

	public bool playerIn;

	public GameObject go;

	private AudioSource engineSource;

	private AudioSource skidSource;

	private CarController car;

	private Drivetrain drivetrain;

	public SaveTool saveScript;

	private AudioSource CreateAudioSource(AudioClip clip)
	{
		GameObject gameObject = new GameObject("audio");
		gameObject.transform.parent = base.transform;
		gameObject.transform.localPosition = Vector3.zero;
		gameObject.transform.localRotation = Quaternion.identity;
		AudioSource src = gameObject.AddComponent<AudioSource>();
		src.clip = clip;
		src.loop = true;
		src.volume = 0f;
		if (clip != null)
		{
			src.Play();
		}
		return src;
	}

	private void Start()
	{
		if (saveScript == null)
		{
			GameObject stObj = GameObject.Find("SaveTool");
			if (stObj != null)
			{
				saveScript = stObj.GetComponent<SaveTool>();
			}
		}
		engineSource = CreateAudioSource(engine);
		skidSource = CreateAudioSource(skid);
		car = GetComponent<CarController>();
		drivetrain = GetComponent<Drivetrain>();
	}

	private void Update()
	{
		if (engineSource == null || skidSource == null || car == null || drivetrain == null)
		{
			return;
		}
		bool soundAllowed = (saveScript == null) || (saveScript.soundOn == 0);
		if (soundAllowed && playerIn)
		{
			float maxRpm = (drivetrain.maxRPM > 0f) ? drivetrain.maxRPM : 6000f;
			engineSource.pitch = 0.5f + 1.3f * drivetrain.rpm / maxRpm;
			engineSource.volume = 0.4f + 0.6f * drivetrain.throttle;
			skidSource.volume = Mathf.Clamp01(Mathf.Abs(car.slipVelo) * 0.2f - 0.5f);
		}
		else
		{
			engineSource.pitch = 0f;
			engineSource.volume = 0f;
			skidSource.volume = 0f;
		}
	}
}
