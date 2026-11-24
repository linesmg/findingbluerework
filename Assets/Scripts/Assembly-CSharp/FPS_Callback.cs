using System.Collections.Generic;
using UnityEngine;

public class FPS_Callback : FPS_Root
{
	public class DelegateObjects
	{
		public enum DelegateTypes
		{
			OnInputMovementVector = 0
		}
	}

	private static List<DelegateObjects> delegateList;

	private static void EnterList()
	{
	}

	public static void OnInputMovementVector(Vector3 input)
	{
	}
}
