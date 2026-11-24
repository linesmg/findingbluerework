using UnityEngine;

public class O_Modifier
{
	public enum ModifierType
	{
		CameraMod = 0,
		ContrMod = 1,
		GunMod = 2
	}

	[HideInInspector]
	public int instanceId;

	public bool dominantModifier;

	public ModifierType modType;

	public virtual void Update()
	{
	}
}
