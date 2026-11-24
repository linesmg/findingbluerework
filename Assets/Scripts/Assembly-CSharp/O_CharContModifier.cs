using System;
using UnityEngine;

[Serializable]
public class O_CharContModifier : O_Modifier
{
	public O_CharacterMotorVariables motorVariables = new O_CharacterMotorVariables();

	public O_CrouchControl crouchControl = new O_CrouchControl();

	public void Init(Component comp)
	{
		instanceId = comp.GetInstanceID();
	}

	public override void Update()
	{
		base.Update();
	}
}
