using UnityEngine;

public class O_GeneralInfo
{
	public Transform trans;

	public GameObject obj;

	public Animation anim;

	public AudioSource audioSrc;

	public CharacterController contr;

	public Collider col;

	public M_GenericAgent agent;

	public M_GenericGun genGun;

	public M_GenericCamera genCam;

	public MonoBehaviour thisMono;

	public O_GeneralInfo()
	{
	}

	public O_GeneralInfo(MonoBehaviour mono)
	{
		Init(mono);
	}

	public virtual void Init(MonoBehaviour mono)
	{
		trans = mono.transform;
		obj = mono.gameObject;
		anim = mono.GetComponent<Animation>();
		audioSrc = mono.GetComponent<AudioSource>();
		contr = mono.gameObject.GetComponent<CharacterController>();
		col = mono.GetComponent<Collider>();
		agent = trans.root.GetComponent<M_GenericAgent>();
		genGun = obj.GetComponent<M_GenericGun>();
		genCam = trans.root.GetComponentInChildren<M_GenericCamera>();
		thisMono = mono;
	}
}
