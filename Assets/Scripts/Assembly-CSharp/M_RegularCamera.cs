using UnityEngine;

public class M_RegularCamera : MonoBehaviour
{
	public O_Spring.SimpleSpring simpleSpring = new O_Spring.SimpleSpring();

	private Transform trans;

	private Vector3 startingPosition;

	private Camera camToChild;

	private void Awake()
	{
		simpleSpring.Init();
	}

	private void Start()
	{
	}

	private void Update()
	{
	}

	private void InputVectorMove(Vector3 inputVector)
	{
	}

	private void InputVectorRot(Vector3 inputVector)
	{
	}

	private void OnEnable()
	{
		simpleSpring.Enable();
	}

	private void OnDisable()
	{
		simpleSpring.Disable();
	}
}
