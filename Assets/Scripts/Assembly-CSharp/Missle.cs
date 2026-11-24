using UnityEngine;

public class Missle : MonoBehaviour
{
	private string state = "wander";

	private GameObject theTarget;

	private float homingTime = 1f;

	private float theSpeed = 4f;

	private float rotateSpeed = 90f;

	private float life = 10f;

	public GameObject explosion;

	private Quaternion[] RandomRotations = new Quaternion[5];

	private void Start()
	{
		RandomRotations[0] = Quaternion.Euler(-22.7f, 0f, 0f);
		RandomRotations[1] = Quaternion.Euler(-22.7f, 25.5f, -9.55f);
		RandomRotations[2] = Quaternion.Euler(-19.65f, -31.4f, 11.6f);
		RandomRotations[3] = Quaternion.Euler(-4.24f, 0f, 0f);
		RandomRotations[4] = Quaternion.Euler(-12.48f, 20.32f, -4.36f);
		GetComponent<AudioSource>().Play();
	}

	private void Update()
	{
		base.transform.Rotate(0f, 0f, rotateSpeed * Time.deltaTime);
		HomingDevice();
		LifeTime();
	}

	private void OnTriggerEnter(Collider other)
	{
		if (other.tag != "J3" && other.tag != "bullet")
		{
			Object.Instantiate(explosion, base.transform.position, base.transform.rotation);
			Object.Destroy(base.gameObject);
			if (!(other.tag == "eyeBot") && other.tag == "sentryGun")
			{
			}
		}
	}

	private void LifeTime()
	{
		life -= 1f * Time.deltaTime;
		if (life < 1f)
		{
			Object.Destroy(base.gameObject);
		}
	}

	public void SetTarget(GameObject newTarget)
	{
		theTarget = newTarget;
	}

	private void HomingDevice()
	{
		homingTime -= 1f * Time.deltaTime * 2f;
		if (homingTime < 0f)
		{
			if (theTarget != null)
			{
				Quaternion b = Quaternion.LookRotation(theTarget.transform.position - base.transform.position);
				base.transform.rotation = Quaternion.Slerp(base.transform.rotation, b, Time.deltaTime * 4f);
				base.transform.Translate(0f, 0f, theSpeed * Time.deltaTime);
				theSpeed += 1f * (Time.deltaTime * 10f);
			}
			else
			{
				base.transform.Translate(0f, 0f, theSpeed * Time.deltaTime);
			}
		}
		else
		{
			base.transform.Translate(0f, 0f, theSpeed * Time.deltaTime);
		}
	}

	private Quaternion GetRandomStartRotation()
	{
		int num = Random.Range(0, RandomRotations.Length);
		return RandomRotations[num];
	}
}
