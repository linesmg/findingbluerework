using System;
using System.Diagnostics;
using System.Threading;
using UnityEngine;

public class FPS_Events : FPS_Root
{
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	private static Action<Vector3> OnInputMovementVector__BackingField;

	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	private static Action<Vector3> OnInputRotationVector__BackingField;

	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	private static Action<Vector3> OnAgentMovementVector__BackingField;

	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	private static Action<Vector3> OnAgentRotationVector__BackingField;

	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	private static Action<O_CharacterMotor> OnChangeCharacterMotor__BackingField;

	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	private static Action OnWeaponFire__BackingField;

	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	private static Action<int> OnChangePlayerHealth__BackingField;

	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	private static Action<float> OnInputSpeed__BackingField;

	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	private static Action<float> OnAgentSpeed__BackingField;

	public static event Action<Vector3> OnInputMovementVector
	{
		add
		{
			Action<Vector3> action = OnInputMovementVector__BackingField;
			Action<Vector3> action2;
			do
			{
				action2 = action;
				action = Interlocked.CompareExchange(ref OnInputMovementVector__BackingField, (Action<Vector3>)Delegate.Combine(action2, value), action);
			}
			while ((object)action != action2);
		}
		remove
		{
			Action<Vector3> action = OnInputMovementVector__BackingField;
			Action<Vector3> action2;
			do
			{
				action2 = action;
				action = Interlocked.CompareExchange(ref OnInputMovementVector__BackingField, (Action<Vector3>)Delegate.Remove(action2, value), action);
			}
			while ((object)action != action2);
		}
	}

	public static event Action<Vector3> OnInputRotationVector
	{
		add
		{
			Action<Vector3> action = OnInputRotationVector__BackingField;
			Action<Vector3> action2;
			do
			{
				action2 = action;
				action = Interlocked.CompareExchange(ref OnInputRotationVector__BackingField, (Action<Vector3>)Delegate.Combine(action2, value), action);
			}
			while ((object)action != action2);
		}
		remove
		{
			Action<Vector3> action = OnInputRotationVector__BackingField;
			Action<Vector3> action2;
			do
			{
				action2 = action;
				action = Interlocked.CompareExchange(ref OnInputRotationVector__BackingField, (Action<Vector3>)Delegate.Remove(action2, value), action);
			}
			while ((object)action != action2);
		}
	}

	public static event Action<Vector3> OnAgentMovementVector
	{
		add
		{
			Action<Vector3> action = OnAgentMovementVector__BackingField;
			Action<Vector3> action2;
			do
			{
				action2 = action;
				action = Interlocked.CompareExchange(ref OnAgentMovementVector__BackingField, (Action<Vector3>)Delegate.Combine(action2, value), action);
			}
			while ((object)action != action2);
		}
		remove
		{
			Action<Vector3> action = OnAgentMovementVector__BackingField;
			Action<Vector3> action2;
			do
			{
				action2 = action;
				action = Interlocked.CompareExchange(ref OnAgentMovementVector__BackingField, (Action<Vector3>)Delegate.Remove(action2, value), action);
			}
			while ((object)action != action2);
		}
	}

	public static event Action<Vector3> OnAgentRotationVector
	{
		add
		{
			Action<Vector3> action = OnAgentRotationVector__BackingField;
			Action<Vector3> action2;
			do
			{
				action2 = action;
				action = Interlocked.CompareExchange(ref OnAgentRotationVector__BackingField, (Action<Vector3>)Delegate.Combine(action2, value), action);
			}
			while ((object)action != action2);
		}
		remove
		{
			Action<Vector3> action = OnAgentRotationVector__BackingField;
			Action<Vector3> action2;
			do
			{
				action2 = action;
				action = Interlocked.CompareExchange(ref OnAgentRotationVector__BackingField, (Action<Vector3>)Delegate.Remove(action2, value), action);
			}
			while ((object)action != action2);
		}
	}

	public static event Action<O_CharacterMotor> OnChangeCharacterMotor
	{
		add
		{
			Action<O_CharacterMotor> action = OnChangeCharacterMotor__BackingField;
			Action<O_CharacterMotor> action2;
			do
			{
				action2 = action;
				action = Interlocked.CompareExchange(ref OnChangeCharacterMotor__BackingField, (Action<O_CharacterMotor>)Delegate.Combine(action2, value), action);
			}
			while ((object)action != action2);
		}
		remove
		{
			Action<O_CharacterMotor> action = OnChangeCharacterMotor__BackingField;
			Action<O_CharacterMotor> action2;
			do
			{
				action2 = action;
				action = Interlocked.CompareExchange(ref OnChangeCharacterMotor__BackingField, (Action<O_CharacterMotor>)Delegate.Remove(action2, value), action);
			}
			while ((object)action != action2);
		}
	}

	public static event Action OnWeaponFire
	{
		add
		{
			Action action = OnWeaponFire__BackingField;
			Action action2;
			do
			{
				action2 = action;
				action = Interlocked.CompareExchange(ref OnWeaponFire__BackingField, (Action)Delegate.Combine(action2, value), action);
			}
			while ((object)action != action2);
		}
		remove
		{
			Action action = OnWeaponFire__BackingField;
			Action action2;
			do
			{
				action2 = action;
				action = Interlocked.CompareExchange(ref OnWeaponFire__BackingField, (Action)Delegate.Remove(action2, value), action);
			}
			while ((object)action != action2);
		}
	}

	public static event Action<int> OnChangePlayerHealth
	{
		add
		{
			Action<int> action = OnChangePlayerHealth__BackingField;
			Action<int> action2;
			do
			{
				action2 = action;
				action = Interlocked.CompareExchange(ref OnChangePlayerHealth__BackingField, (Action<int>)Delegate.Combine(action2, value), action);
			}
			while ((object)action != action2);
		}
		remove
		{
			Action<int> action = OnChangePlayerHealth__BackingField;
			Action<int> action2;
			do
			{
				action2 = action;
				action = Interlocked.CompareExchange(ref OnChangePlayerHealth__BackingField, (Action<int>)Delegate.Remove(action2, value), action);
			}
			while ((object)action != action2);
		}
	}

	public static event Action<float> OnInputSpeed
	{
		add
		{
			Action<float> action = OnInputSpeed__BackingField;
			Action<float> action2;
			do
			{
				action2 = action;
				action = Interlocked.CompareExchange(ref OnInputSpeed__BackingField, (Action<float>)Delegate.Combine(action2, value), action);
			}
			while ((object)action != action2);
		}
		remove
		{
			Action<float> action = OnInputSpeed__BackingField;
			Action<float> action2;
			do
			{
				action2 = action;
				action = Interlocked.CompareExchange(ref OnInputSpeed__BackingField, (Action<float>)Delegate.Remove(action2, value), action);
			}
			while ((object)action != action2);
		}
	}

	public static event Action<float> OnAgentSpeed
	{
		add
		{
			Action<float> action = OnAgentSpeed__BackingField;
			Action<float> action2;
			do
			{
				action2 = action;
				action = Interlocked.CompareExchange(ref OnAgentSpeed__BackingField, (Action<float>)Delegate.Combine(action2, value), action);
			}
			while ((object)action != action2);
		}
		remove
		{
			Action<float> action = OnAgentSpeed__BackingField;
			Action<float> action2;
			do
			{
				action2 = action;
				action = Interlocked.CompareExchange(ref OnAgentSpeed__BackingField, (Action<float>)Delegate.Remove(action2, value), action);
			}
			while ((object)action != action2);
		}
	}

	public static void InputMovementVector(Vector3 input)
	{
		if (OnInputMovementVector__BackingField != null)
		{
			try
			{
				OnInputMovementVector__BackingField(input);
				InputSpeed(input);
			}
			catch
			{
			}
		}
	}

	public static void InputRotationVector(Vector3 input)
	{
		if (OnInputRotationVector__BackingField != null)
		{
			try
			{
				OnInputRotationVector__BackingField(input);
			}
			catch
			{
			}
		}
	}

	public static void AgentMovementVector(Vector3 movement)
	{
		if (OnAgentMovementVector__BackingField != null)
		{
			try
			{
				OnAgentMovementVector__BackingField(movement);
				AgentSpeed(movement);
			}
			catch
			{
			}
		}
	}

	public static void AgentRotationVector(Vector3 rotation)
	{
		if (OnAgentRotationVector__BackingField != null)
		{
			try
			{
				OnAgentRotationVector__BackingField(rotation);
			}
			catch
			{
			}
		}
	}

	public static void ChangeCharacterMotor(O_CharacterMotor motor)
	{
		if (OnChangeCharacterMotor__BackingField != null)
		{
			try
			{
				OnChangeCharacterMotor__BackingField(motor);
			}
			catch
			{
			}
		}
	}

	public static void WeaponFire()
	{
		if (OnWeaponFire__BackingField != null)
		{
			try
			{
				OnWeaponFire__BackingField();
			}
			catch
			{
			}
		}
	}

	public static void ChangePlayerHealth(int change)
	{
		if (OnChangePlayerHealth__BackingField != null)
		{
			try
			{
				OnChangePlayerHealth__BackingField(change);
			}
			catch
			{
			}
		}
	}

	public static void InputSpeed(Vector3 movement)
	{
		if (OnInputSpeed__BackingField != null)
		{
			try
			{
				OnInputSpeed__BackingField(movement.magnitude);
			}
			catch
			{
			}
		}
	}

	public static void AgentSpeed(Vector3 movement)
	{
		if (OnAgentSpeed__BackingField != null)
		{
			try
			{
				OnAgentSpeed__BackingField(movement.magnitude);
			}
			catch
			{
			}
		}
	}
}
