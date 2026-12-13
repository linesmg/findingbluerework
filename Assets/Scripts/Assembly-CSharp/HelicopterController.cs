using System;
using UnityEngine;

[Serializable]
public class HelicopterController : MonoBehaviour
{
	public GameObject main_Rotor_GameObject;

	public GameObject tail_Rotor_GameObject;

	public float max_Rotor_Force;

	[NonSerialized]
	public static float max_Rotor_Velocity = 7200f;

	public float rotor_Velocity;

	private float rotor_Rotation;

	public float max_tail_Rotor_Force;

	public float max_Tail_Rotor_Velocity;

	private float tail_Rotor_Velocity;

	private float tail_Rotor_Rotation;

	public float forward_Rotor_Torque_Multiplier;

	public float sideways_Rotor_Torque_Multiplier;

	[NonSerialized]
	public static bool main_Rotor_Active = true;

	[NonSerialized]
	public static bool tail_Rotor_Active = true;

	public float fuel;

	public GameObject noFuelSoundGO;

	public AudioClip rotatorSound;

	public GameObject rotatorTextureGO1;

	public GameObject rotatorTextureGO2;

	public GameObject bladesTextureGO;

	public float alpha;

	public GUISkin mySkin;

	public bool grounded;

	[HideInInspector]
	public bool damaged;

	[HideInInspector]
	public bool controlsEnabled;

	public RaycastHit hit;

	public float rayDistance;

	public Transform myTransform;

	public GameObject wall1;

	public GameObject wall2;

	public GameObject wall3;

	public GameObject wall4;

	public GameObject wall5;

	public GameObject wall6;

	private SaveTool stScript;

	public HelicopterController()
	{
		max_Rotor_Force = 22241.107f;
		max_tail_Rotor_Force = 15000f;
		max_Tail_Rotor_Velocity = 2200f;
		forward_Rotor_Torque_Multiplier = 0.5f;
		sideways_Rotor_Torque_Multiplier = 0.5f;
		fuel = 100f;
		rayDistance = 3f;
	}

	public virtual void Awake()
	{
		stScript = (SaveTool)GameObject.Find("SaveTool").GetComponent("SaveTool");
		rotatorTextureGO1.GetComponent<Renderer>().enabled = false;
		rotatorTextureGO2.GetComponent<Renderer>().enabled = false;
		myTransform = base.transform;
	}

	public virtual void Start()
	{
		if (stScript.soundOn != 0)
		{
			GetComponent<AudioSource>().clip = rotatorSound;
			GetComponent<AudioSource>().loop = true;
			GetComponent<AudioSource>().Play();
		}
	}

	public virtual void FixedUpdate()
	{
		VCAnalogJoystickBase vCAnalogJoystickBase = null;
		vCAnalogJoystickBase = VCAnalogJoystickBase.GetInstance("ezstick");
		EZButtoncs eZButtoncs = null;
		eZButtoncs = (EZButtoncs)GameObject.Find("EZButtonController").GetComponent("EZButtoncs");
		Vector3 torque = default(Vector3);
		Vector3 vector = default(Vector3);
		if (controlsEnabled)
		{
			if (eZButtoncs.btactive88)
			{
				GetComponent<Rigidbody>().AddRelativeForce(new Vector3(0f, 20000f, 0f));
			}
			if (eZButtoncs.btactive99)
			{
				GetComponent<Rigidbody>().AddRelativeForce(new Vector3(0f, -20000f, 0f));
			}
			if (!(vCAnalogJoystickBase.AxisY <= 0f))
			{
				GetComponent<Rigidbody>().AddRelativeForce(new Vector3(0f, 5000f, 20000f));
			}
			if (!(vCAnalogJoystickBase.AxisY >= 0f))
			{
				GetComponent<Rigidbody>().AddRelativeForce(new Vector3(0f, 5000f, -20000f));
			}
			torque = default(Vector3);
			vector = new Vector3(vCAnalogJoystickBase.AxisY * forward_Rotor_Torque_Multiplier, 1f, (0f - vCAnalogJoystickBase.AxisX) * sideways_Rotor_Torque_Multiplier);
		}
		if (main_Rotor_Active)
		{
			torque += vector * max_Rotor_Force * rotor_Velocity;
			if (rotor_Velocity != 0f)
			{
				GetComponent<Rigidbody>().AddRelativeForce(Vector3.up * max_Rotor_Force * rotor_Velocity / 3.5f);
			}
			if (!(Vector3.Angle(Vector3.up, base.transform.up) >= 80f) && controlsEnabled)
			{
				base.transform.rotation = Quaternion.Slerp(base.transform.rotation, Quaternion.Euler(0f, base.transform.rotation.eulerAngles.y, 0f), Time.deltaTime * rotor_Velocity * 2f);
			}
		}
		if (tail_Rotor_Active)
		{
			torque -= Vector3.up * max_tail_Rotor_Force * tail_Rotor_Velocity;
		}
		if (rotor_Velocity != 0f)
		{
			GetComponent<Rigidbody>().AddRelativeTorque(torque);
		}
		grounded = false;
	}

	public virtual void OnCollisionStay(Collision col)
	{
		if (Physics.Raycast(base.transform.position, -Vector3.up, out hit, rayDistance))
		{
			grounded = true;
		}
	}

	public virtual void Update()
	{
		VCAnalogJoystickBase vCAnalogJoystickBase = null;
		vCAnalogJoystickBase = VCAnalogJoystickBase.GetInstance("ezstick");
		if (controlsEnabled)
		{
			if (!(myTransform.position.x >= wall1.transform.position.x))
			{
				myTransform.position = new Vector3(wall1.transform.position.x, myTransform.position.y, myTransform.position.z);
			}
			if (!(myTransform.position.x <= wall2.transform.position.x))
			{
				myTransform.position = new Vector3(wall2.transform.position.x, myTransform.position.y, myTransform.position.z);
			}
			if (!(myTransform.position.y >= wall3.transform.position.y))
			{
				myTransform.position = new Vector3(myTransform.position.x, wall3.transform.position.y, myTransform.position.z);
			}
			if (!(myTransform.position.y <= wall4.transform.position.y))
			{
				myTransform.position = new Vector3(myTransform.position.x, wall4.transform.position.y, myTransform.position.z);
			}
			if (!(myTransform.position.z >= wall5.transform.position.z))
			{
				myTransform.position = new Vector3(myTransform.position.x, myTransform.position.y, wall5.transform.position.z);
			}
			if (!(myTransform.position.z <= wall6.transform.position.z))
			{
				myTransform.position = new Vector3(myTransform.position.x, myTransform.position.y, wall6.transform.position.z);
			}
		}
		GetComponent<AudioSource>().pitch = rotor_Velocity;
		alpha = rotor_Velocity;
		bladesTextureGO.GetComponent<Renderer>().material.color = new Color(1f, 1f, 1f, 1.2f - alpha);
		if (!(fuel <= 0f) && !(rotor_Velocity <= 0.2f))
		{
			fuel -= rotor_Velocity / 3f * Time.deltaTime;
		}
		if (!(alpha <= 0.2f))
		{
			rotatorTextureGO1.GetComponent<Renderer>().enabled = true;
			rotatorTextureGO2.GetComponent<Renderer>().enabled = true;
		}
		else
		{
			rotatorTextureGO1.GetComponent<Renderer>().enabled = false;
			rotatorTextureGO2.GetComponent<Renderer>().enabled = false;
		}
		if (main_Rotor_Active)
		{
			main_Rotor_GameObject.transform.rotation = base.transform.rotation * Quaternion.Euler(0f, rotor_Rotation / 2f, 0f);
		}
		if (tail_Rotor_Active)
		{
			tail_Rotor_GameObject.transform.rotation = base.transform.rotation * Quaternion.Euler(tail_Rotor_Rotation, 0f, 0f);
		}
		rotor_Rotation += max_Rotor_Velocity * rotor_Velocity * Time.deltaTime;
		tail_Rotor_Rotation += max_Tail_Rotor_Velocity * rotor_Velocity * Time.deltaTime;
		float b = GetComponent<Rigidbody>().mass * Mathf.Abs(Physics.gravity.y / max_Rotor_Force);
		float num = max_Rotor_Force * rotor_Velocity / max_tail_Rotor_Force;
		if (damaged)
		{
			controlsEnabled = false;
		}
		if (controlsEnabled)
		{
			if (!(Input.GetAxis("HeliVertical2") <= 0.2f) && !(fuel <= 0.3f))
			{
				rotor_Velocity += Input.GetAxis("HeliVertical2") * 0.0001f;
			}
			else if (Input.GetAxis("HeliVertical2") == 0f && !(fuel <= 0.3f))
			{
				rotor_Velocity = Mathf.Lerp(rotor_Velocity, UnityEngine.Random.Range(0.796f, 0.797f), Time.deltaTime);
			}
			if (!(Input.GetAxis("HeliVertical2") >= -0.2f))
			{
				rotor_Velocity = Mathf.Lerp(rotor_Velocity, b, Time.deltaTime / 3f);
			}
			if (!(rotor_Velocity <= 0.4f))
			{
				tail_Rotor_Velocity = num - Input.GetAxis("HeliHorizontal1");
			}
			else
			{
				tail_Rotor_Velocity = num;
			}
		}
		else if (!damaged)
		{
			rotor_Velocity = Mathf.Lerp(rotor_Velocity, 0f, Time.deltaTime / 2f);
			tail_Rotor_Velocity = 0f;
		}
		else
		{
			tail_Rotor_Velocity = num - Input.GetAxis("HeliHorizontal1");
		}
		if (!(fuel >= 0.3f))
		{
			rotor_Velocity = Mathf.Lerp(rotor_Velocity, 0f, Time.deltaTime / 15f);
			((AudioSource)noFuelSoundGO.GetComponent(typeof(AudioSource))).enabled = true;
		}
		if (grounded && !(rotor_Velocity >= 0.1f) && !(fuel > 0f))
		{
			((AudioSource)noFuelSoundGO.GetComponent(typeof(AudioSource))).enabled = false;
		}
		if (!(rotor_Velocity <= 1f))
		{
			rotor_Velocity = 1f;
		}
		else if (!(rotor_Velocity >= 0f))
		{
			rotor_Velocity = 0f;
		}
		if (!(fuel >= 0.1f))
		{
			fuel = 0f;
		}
		if (!controlsEnabled && !(rotor_Velocity >= 0.005f))
		{
			rotor_Velocity = 0f;
		}
	}

	public virtual void OnGUI()
	{
		GUI.skin = mySkin;
		GUIStyle gUIStyle = mySkin.customStyles[0];
		if (controlsEnabled)
		{
		}
	}

	public virtual void Main()
	{
	}
}
