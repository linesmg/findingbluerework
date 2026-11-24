using System;
using UnityEngine;

[Serializable]
public class O_CrouchControl
{
	public float speed = 0.5f;

	public Transform playerObj;

	public Transform mainObj;

	public CharacterController contr;

	private float mainToPos = 0.5f;

	private float contrSizeTo = 2f;

	public float unCrouchMainToPos = 0.5f;

	public float unCrouchContrSizeTo = 2f;

	public float crouchMainToPos;

	public float crouchContrSizeTo = 1f;

	[HideInInspector]
	public bool isCrouching;

	public void SwitchCrouch()
	{
		if (isCrouching)
		{
			if (!Physics.SphereCast(new Ray(playerObj.position, Vector3.up), contr.radius, contr.height))
			{
				ChangeVariables(unCrouchMainToPos, unCrouchContrSizeTo);
				isCrouching = false;
			}
		}
		else
		{
			ChangeVariables(crouchMainToPos, crouchContrSizeTo);
			isCrouching = true;
		}
	}

	private void ChangeVariables(float mainPos, float contrSize)
	{
		mainToPos = mainPos;
		contrSizeTo = contrSize;
	}

	public void UpdateCrouch()
	{
		if (mainToPos != mainObj.localPosition.y)
		{
			mainObj.localPosition = new Vector3(0f, Mathf.SmoothStep(mainObj.localPosition.y, mainToPos, speed), 0f);
		}
		if (contr.height != contrSizeTo)
		{
			float num = Mathf.SmoothStep(contr.height, contrSizeTo, speed);
			float num2 = contr.height - num;
			contr.height = num;
			if (num > 0f)
			{
				playerObj.position = new Vector3(playerObj.position.x, playerObj.position.y + num2 / -2f, playerObj.position.z);
			}
		}
	}
}
