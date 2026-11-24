using UnityEngine;

public class M_SoundDespawn : MonoBehaviour
{
	private AudioSource aud;

	private GameObject obj;

	private Transform trans;

	private void Awake()
	{
		aud = GetComponent<AudioSource>();
		obj = base.gameObject;
		trans = base.transform;
	}

	private void Update()
	{
		if (!aud.isPlaying)
		{
			trans.parent = null;
			obj.SetActive(false);
		}
	}

	private void OnDisable()
	{
		try
		{
		}
		catch
		{
		}
	}
}
