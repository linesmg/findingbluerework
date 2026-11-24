using UnityEngine;

public class VCTouchWrapper
{
	public int fingerId;

	public TouchPhase phase;

	public Vector2 position;

	public Vector2 deltaPosition;

	public bool visited;

	public bool debugTouch;

	public bool Active
	{
		get
		{
			return phase == TouchPhase.Began || phase == TouchPhase.Moved || phase == TouchPhase.Stationary;
		}
	}

	public VCTouchWrapper()
	{
		visited = false;
		position = default(Vector2);
		deltaPosition = default(Vector2);
		phase = TouchPhase.Canceled;
		fingerId = -1;
	}

	public VCTouchWrapper(Vector2 position)
	{
		visited = true;
		this.position = position;
		deltaPosition = default(Vector2);
		fingerId = 0;
		phase = TouchPhase.Began;
	}

	public VCTouchWrapper(Touch touch)
	{
		Set(touch);
	}

	public void Reset()
	{
		visited = false;
		position = Vector2.zero;
		deltaPosition = Vector2.zero;
		phase = TouchPhase.Ended;
		fingerId = -1;
		debugTouch = false;
	}

	public void Set(Touch touch)
	{
		visited = true;
		position = touch.position;
		deltaPosition = touch.deltaPosition;
		phase = touch.phase;
		fingerId = touch.fingerId;
	}
}
