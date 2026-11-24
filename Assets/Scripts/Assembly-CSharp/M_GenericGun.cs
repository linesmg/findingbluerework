using System;
using System.Diagnostics;
using System.Threading;
using UnityEngine;

public class M_GenericGun : MonoBehaviour
{
	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	private Action OnFireWeapon__BackingField;

	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	private Action<Vector3> OnInputVectorMove__BackingField;

	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	private Action<Vector3> OnInputVectorRot__BackingField;

	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	private Action<Vector3> OnMovementVector__BackingField;

	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	private Action<float> OnMovementSpeed__BackingField;

	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	private Action<Vector3> OnImpact__BackingField;

	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	private Action<string> OnStringEvent__BackingField;

	[DebuggerBrowsable(DebuggerBrowsableState.Never)]
	private Action<Action> OnSwitchOutWeapon__BackingField;

	public event Action OnFireWeapon
	{
		add
		{
			Action action = OnFireWeapon__BackingField;
			Action action2;
			do
			{
				action2 = action;
				action = Interlocked.CompareExchange(ref OnFireWeapon__BackingField, (Action)Delegate.Combine(action2, value), action);
			}
			while ((object)action != action2);
		}
		remove
		{
			Action action = OnFireWeapon__BackingField;
			Action action2;
			do
			{
				action2 = action;
				action = Interlocked.CompareExchange(ref OnFireWeapon__BackingField, (Action)Delegate.Remove(action2, value), action);
			}
			while ((object)action != action2);
		}
	}

	public event Action<Vector3> OnInputVectorMove
	{
		add
		{
			Action<Vector3> action = OnInputVectorMove__BackingField;
			Action<Vector3> action2;
			do
			{
				action2 = action;
				action = Interlocked.CompareExchange(ref OnInputVectorMove__BackingField, (Action<Vector3>)Delegate.Combine(action2, value), action);
			}
			while ((object)action != action2);
		}
		remove
		{
			Action<Vector3> action = OnInputVectorMove__BackingField;
			Action<Vector3> action2;
			do
			{
				action2 = action;
				action = Interlocked.CompareExchange(ref OnInputVectorMove__BackingField, (Action<Vector3>)Delegate.Remove(action2, value), action);
			}
			while ((object)action != action2);
		}
	}

	public event Action<Vector3> OnInputVectorRot
	{
		add
		{
			Action<Vector3> action = OnInputVectorRot__BackingField;
			Action<Vector3> action2;
			do
			{
				action2 = action;
				action = Interlocked.CompareExchange(ref OnInputVectorRot__BackingField, (Action<Vector3>)Delegate.Combine(action2, value), action);
			}
			while ((object)action != action2);
		}
		remove
		{
			Action<Vector3> action = OnInputVectorRot__BackingField;
			Action<Vector3> action2;
			do
			{
				action2 = action;
				action = Interlocked.CompareExchange(ref OnInputVectorRot__BackingField, (Action<Vector3>)Delegate.Remove(action2, value), action);
			}
			while ((object)action != action2);
		}
	}

	public event Action<Vector3> OnMovementVector
	{
		add
		{
			Action<Vector3> action = OnMovementVector__BackingField;
			Action<Vector3> action2;
			do
			{
				action2 = action;
				action = Interlocked.CompareExchange(ref OnMovementVector__BackingField, (Action<Vector3>)Delegate.Combine(action2, value), action);
			}
			while ((object)action != action2);
		}
		remove
		{
			Action<Vector3> action = OnMovementVector__BackingField;
			Action<Vector3> action2;
			do
			{
				action2 = action;
				action = Interlocked.CompareExchange(ref OnMovementVector__BackingField, (Action<Vector3>)Delegate.Remove(action2, value), action);
			}
			while ((object)action != action2);
		}
	}

	public event Action<float> OnMovementSpeed
	{
		add
		{
			Action<float> action = OnMovementSpeed__BackingField;
			Action<float> action2;
			do
			{
				action2 = action;
				action = Interlocked.CompareExchange(ref OnMovementSpeed__BackingField, (Action<float>)Delegate.Combine(action2, value), action);
			}
			while ((object)action != action2);
		}
		remove
		{
			Action<float> action = OnMovementSpeed__BackingField;
			Action<float> action2;
			do
			{
				action2 = action;
				action = Interlocked.CompareExchange(ref OnMovementSpeed__BackingField, (Action<float>)Delegate.Remove(action2, value), action);
			}
			while ((object)action != action2);
		}
	}

	public event Action<Vector3> OnImpact
	{
		add
		{
			Action<Vector3> action = OnImpact__BackingField;
			Action<Vector3> action2;
			do
			{
				action2 = action;
				action = Interlocked.CompareExchange(ref OnImpact__BackingField, (Action<Vector3>)Delegate.Combine(action2, value), action);
			}
			while ((object)action != action2);
		}
		remove
		{
			Action<Vector3> action = OnImpact__BackingField;
			Action<Vector3> action2;
			do
			{
				action2 = action;
				action = Interlocked.CompareExchange(ref OnImpact__BackingField, (Action<Vector3>)Delegate.Remove(action2, value), action);
			}
			while ((object)action != action2);
		}
	}

	public event Action<string> OnStringEvent
	{
		add
		{
			Action<string> action = OnStringEvent__BackingField;
			Action<string> action2;
			do
			{
				action2 = action;
				action = Interlocked.CompareExchange(ref OnStringEvent__BackingField, (Action<string>)Delegate.Combine(action2, value), action);
			}
			while ((object)action != action2);
		}
		remove
		{
			Action<string> action = OnStringEvent__BackingField;
			Action<string> action2;
			do
			{
				action2 = action;
				action = Interlocked.CompareExchange(ref OnStringEvent__BackingField, (Action<string>)Delegate.Remove(action2, value), action);
			}
			while ((object)action != action2);
		}
	}

	public event Action<Action> OnSwitchOutWeapon
	{
		add
		{
			Action<Action> action = OnSwitchOutWeapon__BackingField;
			Action<Action> action2;
			do
			{
				action2 = action;
				action = Interlocked.CompareExchange(ref OnSwitchOutWeapon__BackingField, (Action<Action>)Delegate.Combine(action2, value), action);
			}
			while ((object)action != action2);
		}
		remove
		{
			Action<Action> action = OnSwitchOutWeapon__BackingField;
			Action<Action> action2;
			do
			{
				action2 = action;
				action = Interlocked.CompareExchange(ref OnSwitchOutWeapon__BackingField, (Action<Action>)Delegate.Remove(action2, value), action);
			}
			while ((object)action != action2);
		}
	}

	public virtual void FireWeapon()
	{
	}

	public virtual void EventFireWeapon()
	{
		if (OnFireWeapon__BackingField != null)
		{
			OnFireWeapon__BackingField();
		}
	}

	public virtual void InputVectorMove(Vector3 inputVector)
	{
		if (OnInputVectorMove__BackingField != null)
		{
			OnInputVectorMove__BackingField(inputVector);
		}
	}

	public virtual void InputVectorRot(Vector3 inputVector)
	{
		if (OnInputVectorRot__BackingField != null)
		{
			OnInputVectorRot__BackingField(inputVector);
		}
	}

	public virtual void MovementVector(Vector3 movement)
	{
	}

	public virtual void MovementSpeed(float speed)
	{
	}

	public virtual void Impact(Vector3 impact)
	{
	}

	public virtual void StringEvent(string namedEvent)
	{
	}

	public virtual void DisableWeapon()
	{
	}

	public virtual void EnableWeapon()
	{
	}

	public virtual void SwitchOutWeapon(Action del)
	{
	}

	public virtual void SwitchInWeapon()
	{
	}
}
