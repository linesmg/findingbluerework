using System;
using System.Collections;
using UnityEngine;

public static class UnityRuntimeServices
{
	public static IEnumerator GetEnumerator(object obj)
	{
		if (obj is IEnumerable enumerable)
		{
			return enumerable.GetEnumerator();
		}
		return System.Array.Empty<object>().GetEnumerator();
	}

	public static void Update(IEnumerator enumerator, object newValue)
	{
	}

	public static bool Initialized = true;
    	public static IEnumerator EmptyEnumerator => System.Array.Empty<object>().GetEnumerator();

}
