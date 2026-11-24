using System;
using EleckTek;
using UnityEngine;

public class PauseControllerMatcher : MonoBehaviour
{
	[Serializable]
	public class PauseControllerWatcher
	{
		public PauseController pauseController;

		public bool inversely;

		public void Update(PauseController to_watch)
		{
			if (!inversely && to_watch.activatePause != pauseController.activatePause)
			{
				pauseController.activatePause = to_watch.activatePause;
			}
			else if (inversely && to_watch.activatePause == pauseController.activatePause)
			{
				pauseController.activatePause = !to_watch.activatePause;
			}
		}
	}

	public PauseController controllerToWatch;

	public PauseControllerWatcher[] watchers;

	private void LateUpdate()
	{
		DoWatch();
	}

	private void DoWatch()
	{
		PauseControllerWatcher[] array = watchers;
		PauseControllerWatcher[] array2 = array;
		foreach (PauseControllerWatcher pauseControllerWatcher in array2)
		{
			pauseControllerWatcher.Update(controllerToWatch);
		}
	}
}
