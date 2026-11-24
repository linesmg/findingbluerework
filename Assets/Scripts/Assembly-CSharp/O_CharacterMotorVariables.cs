using System;

[Serializable]
public class O_CharacterMotorVariables
{
	public M_CharacterMotor.CharacterMotorMovement movement = new M_CharacterMotor.CharacterMotorMovement();

	public M_CharacterMotor.CharacterMotorJumping jumping = new M_CharacterMotor.CharacterMotorJumping();

	public M_CharacterMotor.CharacterMotorMovingPlatform platform = new M_CharacterMotor.CharacterMotorMovingPlatform();

	public M_CharacterMotor.CharacterMotorSliding sliding = new M_CharacterMotor.CharacterMotorSliding();

	public M_CharacterMotor.LadderControls ladder = new M_CharacterMotor.LadderControls();

	public M_CharacterMotor.WaterControls water = new M_CharacterMotor.WaterControls();
}
