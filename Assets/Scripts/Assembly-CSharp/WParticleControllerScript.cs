using UnityEngine;

public class WParticleControllerScript : MonoBehaviour
{
	private void Start()
	{
		GetComponent<ParticleEmitter>().emit = true;
	}

	private void Update()
	{
	}
}
