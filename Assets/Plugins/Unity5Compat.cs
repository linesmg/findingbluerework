using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Boo.Lang
{
	[Serializable]
	public class GenericGenerator<T> : IEnumerable<T>, IEnumerable
	{
		public virtual IEnumerator<T> GetEnumerator() { yield break; }
		IEnumerator IEnumerable.GetEnumerator() { return GetEnumerator(); }
	}

	[Serializable]
	public abstract class GenericGeneratorEnumerator<T> : IEnumerator<T>, IEnumerator, IDisposable
	{
		protected int _state;
		protected T _current;
		public T Current => _current;
		object IEnumerator.Current => _current;
		public abstract bool MoveNext();
		public void Reset() { _state = 0; }
		public void Dispose() { }
		protected bool Yield(int state, T value) { _state = state; _current = value; return true; }
		protected void YieldDefault(int state) { _state = state; }
	}
}

namespace Boo.Lang.Runtime
{
	public static class RuntimeServices
	{
		public static bool EqualityOperator(object lhs, object rhs) => Equals(lhs, rhs);
		public static float UnboxSingle(object value) => System.Convert.ToSingle(value);
		public static int UnboxInt32(object value) => System.Convert.ToInt32(value);
		public static long UnboxInt64(object value) => System.Convert.ToInt64(value);
		public static double UnboxDouble(object value) => System.Convert.ToDouble(value);
		public static bool UnboxBoolean(object value) => System.Convert.ToBoolean(value);
		public static byte UnboxByte(object value) => System.Convert.ToByte(value);
		public static short UnboxInt16(object value) => System.Convert.ToInt16(value);
		public static decimal UnboxDecimal(object value) => System.Convert.ToDecimal(value);
		public static char UnboxChar(object value) => System.Convert.ToChar(value);

        	public static class UnityRuntimeServices
	{
		public static System.Collections.IEnumerator GetEnumerator(object obj)
		{
			if (obj is System.Collections.IEnumerable enumerable) return enumerable.GetEnumerator();
			return System.Array.Empty<object>().GetEnumerator();
		}

		public static void Update(System.Collections.IEnumerator enumerator, object newValue) { }
		public static bool Initialized = true;
	}


		public static object Coerce(object value, System.Type toType)
		{
			if (value == null) return null;
			if (toType.IsInstanceOfType(value)) return value;
			if (toType == typeof(bool)) return System.Convert.ToBoolean(value);
			if (toType == typeof(int)) return System.Convert.ToInt32(value);
			if (toType == typeof(float)) return System.Convert.ToSingle(value);
			if (toType == typeof(double)) return System.Convert.ToDouble(value);
			if (toType == typeof(string)) return value.ToString();
			return System.Convert.ChangeType(value, toType);
		}
	}
}



public class ParticleEmitter : Component
{
	public bool emit { get; set; }
    public bool enabled { get; set; }
	public float minEmission { get; set; }
	public float maxEmission { get; set; }
	public float minEnergy { get; set; }
	public float maxEnergy { get; set; }
	public Vector3 worldVelocity { get; set; }
	public Vector3 localVelocity { get; set; }
	public Vector3 rndVelocity { get; set; }
	public void Emit() { }
	public void Emit(int count) { }
	public void ClearParticles() { }
}

namespace UnityScript.Lang
{
	public class Array : System.Collections.ArrayList
	{
		public int length => Count;
	}

	public static class Extensions
	{
		public static int get_length(System.Array a) => a.Length;
	}
}

public static class UnityRuntimeServices
{
	public static System.Collections.IEnumerator GetEnumerator(object obj)
	{
		if (obj is System.Collections.IEnumerable enumerable)
		{
			return enumerable.GetEnumerator();
		}
		return System.Array.Empty<object>().GetEnumerator();
	}

	public static void Update(System.Collections.IEnumerator enumerator, object newValue)
	{
	}

	public static bool Initialized = true;
}

