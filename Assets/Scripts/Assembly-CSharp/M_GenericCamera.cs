using UnityEngine;

public abstract class M_GenericCamera : MonoBehaviour
{
	public abstract Camera CamToChild { get; set; }

	public abstract void FireWeapon();

	public abstract void InputVectorMove(Vector3 inputVector);

	public abstract void InputVectorRot(Vector3 inputVector);

	public abstract void MovementVector(Vector3 movement);

	public abstract void MovementSpeed(float speed);

	public abstract void Impact(Vector3 impact);

	public abstract void StringEvent(string namedEvent);

	public abstract void DisableCamera();

	public abstract void EnableCamera(Camera camToSet);
}
