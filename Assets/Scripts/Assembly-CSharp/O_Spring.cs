using System;
using UnityEngine;

[Serializable]
public class O_Spring
{
	[Serializable]
	public class SimpleSpring
	{
		public Transform trans;

		public Transform targetTrans;

		public Transform targetParentTrans;

		public float smoothTime = 0.2f;

		public float rotSmoothTime = 0.1f;

		public float moveTowardsMaxDeltaMovementForces = 1f;

		public float moveTowardsMaxDeltaRotationForces = 1f;

		public float inputVectorMovementDivide = -350f;

		public float inputVectorRotationDivide = -25f;

		private Vector3 posVec;

		private float rotVelX;

		private float rotVelY;

		private float rotVelZ;

		private Vector3 movementForces = Vector3.zero;

		private Vector3 rotationForces = Vector3.zero;

		private Vector3 startingPosition;

		public void Init()
		{
			startingPosition = trans.localPosition;
		}

		public void Enable()
		{
			FPS_Events.OnInputMovementVector += InputMovementVector;
			FPS_Events.OnInputRotationVector += InputRotationVector;
			targetParentTrans.localPosition = startingPosition;
			trans.localPosition = targetTrans.localPosition;
			trans.rotation = targetTrans.rotation;
		}

		public void Disable()
		{
			FPS_Events.OnInputMovementVector -= InputMovementVector;
			FPS_Events.OnInputRotationVector -= InputRotationVector;
		}

		public void InputMovementVector(Vector3 inputVector)
		{
			movementForces += inputVector / inputVectorMovementDivide;
		}

		public void InputRotationVector(Vector3 inputVector)
		{
			rotationForces += new Vector3(inputVector.y, inputVector.x, 0f) / inputVectorRotationDivide;
		}

		public void FixPosition()
		{
			trans.localPosition += movementForces;
			trans.localEulerAngles += rotationForces;
			movementForces = Vector3.MoveTowards(movementForces, Vector3.zero, moveTowardsMaxDeltaMovementForces);
			rotationForces = Vector3.MoveTowards(rotationForces, Vector3.zero, moveTowardsMaxDeltaRotationForces);
			trans.eulerAngles = new Vector3(Mathf.SmoothDampAngle(trans.eulerAngles.x, targetTrans.eulerAngles.x, ref rotVelX, rotSmoothTime), Mathf.SmoothDampAngle(trans.eulerAngles.y, targetTrans.eulerAngles.y, ref rotVelY, rotSmoothTime), Mathf.SmoothDampAngle(trans.eulerAngles.z, targetTrans.eulerAngles.z, ref rotVelZ, rotSmoothTime));
			trans.position = Vector3.SmoothDamp(trans.position, targetTrans.position, ref posVec, smoothTime);
		}
	}

	[Serializable]
	public class ProceduralSpring
	{
	}

	[Serializable]
	public class AdvancedCameraAnimationSpring
	{
	}
}
