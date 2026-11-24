using UnityEngine;

public class backanim : MonoBehaviour
{
	public UIButton nextbutton;

	public GameObject bg;

	private void Start()
	{
		nextbutton.AddInputDelegate(ICnext);
	}

	private void Update()
	{
	}

	private void ICnext(ref POINTER_INFO ptr)
	{
		if (ptr.evt == POINTER_INFO.INPUT_EVENT.PRESS)
		{
			bg.GetComponent<Animation>().Play("background");
		}
	}
}
