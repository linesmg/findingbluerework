using UnityEngine;

public class M_ParticleDespawn : MonoBehaviour
{
	private ParticleSystem partSys;

	private void Awake()
	{
		partSys = GetComponent<ParticleSystem>();
	}

	private void Update()
	{
		if (partSys != null && !partSys.isPlaying)
		{
			base.gameObject.SetActive(false);
		}
	}
}
