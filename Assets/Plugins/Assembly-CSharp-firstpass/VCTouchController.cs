using System.Collections.Generic;
using UnityEngine;

public class VCTouchController : MonoBehaviour
{
	private const int kMaxTouches = 5;

	private const int kEmulatedTouchFingerId = 99999;

	public bool multitouch = true;

	[HideInInspector]
	public List<VCTouchWrapper> touches;

	private List<VCTouchWrapper> _activeTouchesCache;

	private bool _activeTouchesCacheNeedsUpdate;

	public static VCTouchController Instance { get; private set; }

	public List<VCTouchWrapper> ActiveTouches
	{
		get
		{
			if (_activeTouchesCache == null)
			{
				_activeTouchesCache = new List<VCTouchWrapper>();
			}
			if (_activeTouchesCacheNeedsUpdate)
			{
				_activeTouchesCache.Clear();
				foreach (VCTouchWrapper touch in touches)
				{
					if (touch.Active)
					{
						_activeTouchesCache.Add(touch);
					}
				}
			}
			return _activeTouchesCache;
		}
	}

	public static void ResetInstance()
	{
		Instance = null;
	}

	private void Awake()
	{
		base.useGUILayout = false;
		if (Instance != null)
		{
			VCUtils.DestroyWithError(base.gameObject, "Only one VCTouchController can be in a scene!  Destroying the gameObject with this component.");
			return;
		}
		Instance = this;
		touches = new List<VCTouchWrapper>();
		for (int i = 0; i < 5; i++)
		{
			touches.Add(new VCTouchWrapper());
		}
	}

	private void Update()
	{
		Input.multiTouchEnabled = multitouch;
		Touch[] array = Input.touches;
		for (int i = 0; i < array.Length; i++)
		{
			Touch touch = array[i];
			VCTouchWrapper vCTouchWrapper = null;
			foreach (VCTouchWrapper touch2 in touches)
			{
				if (touch2.fingerId == touch.fingerId)
				{
					vCTouchWrapper = touch2;
					break;
				}
			}
			if (vCTouchWrapper == null)
			{
				VCTouchWrapper vCTouchWrapper2 = null;
				foreach (VCTouchWrapper touch3 in touches)
				{
					if (touch3.fingerId == -1)
					{
						vCTouchWrapper2 = touch3;
						break;
					}
				}
				if (vCTouchWrapper2 == null)
				{
					Debug.LogWarning("Cannot find an available TouchWrapper to assign Touch info from!  Consider increasing VCTouchController.kMaxTouches.");
				}
				else
				{
					vCTouchWrapper2.Set(touch);
				}
			}
			else
			{
				vCTouchWrapper.visited = true;
				vCTouchWrapper.deltaPosition = touch.position - vCTouchWrapper.position;
				vCTouchWrapper.position = touch.position;
				vCTouchWrapper.phase = touch.phase;
			}
		}
		foreach (VCTouchWrapper touch4 in touches)
		{
			if (!touch4.visited)
			{
				touch4.Reset();
			}
			else
			{
				touch4.visited = false;
			}
		}
		_activeTouchesCacheNeedsUpdate = true;
	}

	public VCTouchWrapper GetTouch(int fingerId)
	{
		foreach (VCTouchWrapper touch in touches)
		{
			if (touch.fingerId == fingerId)
			{
				return touch;
			}
		}
		return null;
	}
}
