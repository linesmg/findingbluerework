using System.Collections.Generic;
using UnityEngine;

public class PortFreeCam : MonoBehaviour
{
	private static PortFreeCam instance;

	private const float MinSpeed = 1f;

	private const float MaxSpeed = 200f;

	private float speed = 12f;

	private bool hideHint;

	private Camera cam;

	private Vector3 velocity;

	private float yaw;

	private float pitch;

	private float smoothYaw;

	private float smoothPitch;

	private readonly List<Camera> disabledCameras = new List<Camera>();

	private readonly List<Behaviour> disabledBehaviours = new List<Behaviour>();

	private readonly List<Rigidbody> frozenBodies = new List<Rigidbody>();

	public static bool Active { get; private set; }

	[RuntimeInitializeOnLoadMethod]
	private static void Spawn()
	{
		if (instance == null)
		{
			new GameObject("PortFreeCam").AddComponent<PortFreeCam>();
		}
	}

	private void Awake()
	{
		if (instance != null && instance != this)
		{
			Object.Destroy(base.gameObject);
			return;
		}
		instance = this;
		Object.DontDestroyOnLoad(base.gameObject);
	}

	private void OnLevelWasLoaded(int level)
	{
		disabledCameras.Clear();
		disabledBehaviours.Clear();
		frozenBodies.Clear();
		if (cam != null)
		{
			Object.Destroy(cam.gameObject);
		}
		Active = false;
	}

	private void Update()
	{
		if (Input.GetKeyDown(KeyCode.F5))
		{
			if (Active)
			{
				Exit();
			}
			else if (Object.FindObjectOfType<EZButtoncs>() != null && Time.timeScale > 0f)
			{
				Enter();
			}
		}
		if (Active && Input.GetKeyDown(KeyCode.H))
		{
			hideHint = !hideHint;
		}
		if (Active)
		{
			Fly();
		}
	}

	private void Enter()
	{
		Camera camera = FindWorldCamera();
		if (camera == null)
		{
			return;
		}
		GameObject gameObject = new GameObject("PortFreeCam Camera");
		cam = gameObject.AddComponent<Camera>();
		cam.CopyFrom(camera);
		cam.depth = 50f;
		cam.farClipPlane = Mathf.Max(camera.farClipPlane, 2000f);
		gameObject.AddComponent<FlareLayer>();
		gameObject.transform.position = camera.transform.position;
		gameObject.transform.rotation = Quaternion.Euler(camera.transform.eulerAngles.x, camera.transform.eulerAngles.y, 0f);
		Vector3 eulerAngles = gameObject.transform.eulerAngles;
		yaw = (smoothYaw = eulerAngles.y);
		pitch = (smoothPitch = ((!(eulerAngles.x > 180f)) ? eulerAngles.x : (eulerAngles.x - 360f)));
		velocity = Vector3.zero;
		Camera[] allCameras = Camera.allCameras;
		foreach (Camera camera2 in allCameras)
		{
			if (!(camera2 == cam) && camera2.enabled)
			{
				camera2.enabled = false;
				disabledCameras.Add(camera2);
			}
		}
		MonoBehaviour[] array = Object.FindObjectsOfType<MonoBehaviour>();
		foreach (MonoBehaviour monoBehaviour in array)
		{
			if (monoBehaviour.enabled && (monoBehaviour is RigidController || monoBehaviour is RigidController2 || monoBehaviour is Btn_RotatePlayer || monoBehaviour is FootStepsRigidbody))
			{
				monoBehaviour.enabled = false;
				disabledBehaviours.Add(monoBehaviour);
				Rigidbody component = monoBehaviour.GetComponent<Rigidbody>();
				if (component != null && !component.isKinematic && !frozenBodies.Contains(component))
				{
					component.velocity = Vector3.zero;
					component.isKinematic = true;
					frozenBodies.Add(component);
				}
			}
		}
		Active = true;
	}

	private void Exit()
	{
		foreach (Camera disabledCamera in disabledCameras)
		{
			if (disabledCamera != null)
			{
				disabledCamera.enabled = true;
			}
		}
		foreach (Behaviour disabledBehaviour in disabledBehaviours)
		{
			if (disabledBehaviour != null)
			{
				disabledBehaviour.enabled = true;
			}
		}
		foreach (Rigidbody frozenBody in frozenBodies)
		{
			if (frozenBody != null)
			{
				frozenBody.isKinematic = false;
			}
		}
		disabledCameras.Clear();
		disabledBehaviours.Clear();
		frozenBodies.Clear();
		if (cam != null)
		{
			Object.Destroy(cam.gameObject);
		}
		Active = false;
	}

	private static Camera FindWorldCamera()
	{
		Camera[] allCameras = Camera.allCameras;
		foreach (Camera camera in allCameras)
		{
			if (camera.name == "Main Camera")
			{
				return camera;
			}
		}
		return Camera.main;
	}

	private void Fly()
	{
		if (cam == null)
		{
			Active = false;
			return;
		}
		float unscaledDeltaTime = Time.unscaledDeltaTime;
		float num = 2.5f * PortSettings.MouseSensitivity;
		yaw += Input.GetAxisRaw("Mouse X") * num;
		pitch = Mathf.Clamp(pitch - Input.GetAxisRaw("Mouse Y") * num, -89f, 89f);
		float t = 1f - Mathf.Exp(-14f * unscaledDeltaTime);
		smoothYaw = Mathf.LerpAngle(smoothYaw, yaw, t);
		smoothPitch = Mathf.Lerp(smoothPitch, pitch, t);
		cam.transform.rotation = Quaternion.Euler(smoothPitch, smoothYaw, 0f);
		float axis = Input.GetAxis("Mouse ScrollWheel");
		if (axis != 0f)
		{
			speed = Mathf.Clamp(speed * ((!(axis > 0f)) ? 0.8f : 1.25f), 1f, 200f);
		}
		Vector3 vector = new Vector3(((!Input.GetKey(KeyCode.D) && !Input.GetKey(KeyCode.RightArrow)) ? 0f : 1f) - ((!Input.GetKey(KeyCode.A) && !Input.GetKey(KeyCode.LeftArrow)) ? 0f : 1f), ((!Input.GetKey(KeyCode.E) && !Input.GetKey(KeyCode.Space)) ? 0f : 1f) - ((!Input.GetKey(KeyCode.Q) && !Input.GetKey(KeyCode.LeftControl)) ? 0f : 1f), ((!Input.GetKey(KeyCode.W) && !Input.GetKey(KeyCode.UpArrow)) ? 0f : 1f) - ((!Input.GetKey(KeyCode.S) && !Input.GetKey(KeyCode.DownArrow)) ? 0f : 1f));
		if (vector.sqrMagnitude > 1f)
		{
			vector.Normalize();
		}
		float num2 = speed * ((!Input.GetKey(KeyCode.LeftShift)) ? 1f : 3f);
		Vector3 b = cam.transform.TransformDirection(new Vector3(vector.x, 0f, vector.z)) * num2 + Vector3.up * vector.y * num2;
		velocity = Vector3.Lerp(velocity, b, 1f - Mathf.Exp(-5f * unscaledDeltaTime));
		cam.transform.position += velocity * unscaledDeltaTime;
	}

	private void OnGUI()
	{
		if (Active && !hideHint)
		{
			GUI.depth = -800;
			string text = "FREE CAM  (F5 to exit)   WASD move · Mouse look · E/Space up · Q/Ctrl down · Shift fast · Wheel speed " + speed.ToString("0") + " · H hide this";
			GUIStyle gUIStyle = new GUIStyle(GUI.skin.label);
			gUIStyle.fontSize = Mathf.Max(11, Screen.height / 55);
			gUIStyle.fontStyle = FontStyle.Bold;
			GUIStyle gUIStyle2 = gUIStyle;
			Vector2 vector = gUIStyle2.CalcSize(new GUIContent(text));
			Rect position = new Rect(10f, 8f, vector.x, vector.y);
			gUIStyle2.normal.textColor = new Color(0f, 0f, 0f, 0.7f);
			GUI.Label(new Rect(position.x + 1f, position.y + 1f, position.width, position.height), text, gUIStyle2);
			gUIStyle2.normal.textColor = Color.white;
			GUI.Label(position, text, gUIStyle2);
		}
	}
}
