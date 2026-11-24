using UnityEngine;

public class M_ParticleDamage : MonoBehaviour
{
	public GameObject particle;

	public int count = 3;

	private GameObject[] particles;

	private int counter;

	private void Start()
	{
		particles = new GameObject[count];
		for (int i = 0; i < particles.Length; i++)
		{
			particles[i] = Object.Instantiate(particle);
			particles[i].SetActive(false);
		}
	}

	private void Update()
	{
	}

	public void ParticleDamage(RaycastHit hitInfo)
	{
		if (counter >= count)
		{
			counter = 0;
		}
		if (particles[counter].activeSelf)
		{
			particles[counter].SetActive(false);
		}
		particles[counter].transform.position = hitInfo.point;
		particles[counter].transform.eulerAngles = hitInfo.normal;
		particles[counter].SetActive(true);
		counter++;
	}
}
