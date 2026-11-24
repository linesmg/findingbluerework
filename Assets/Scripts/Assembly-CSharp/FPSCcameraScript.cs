using System;
using UnityEngine;

[Serializable]
public class FPSCcameraScript : MonoBehaviour
{
	public float maxRayDistance;

	public LayerMask layerMask;

	public GUISkin mySkin;

	public bool showGui;

	public UIButton actBtn;

	public FPSCcameraScript()
	{
		maxRayDistance = 2f;
	}

	public virtual void Awake()
	{
		actBtn = (UIButton)GameObject.Find("EZatcBtn").GetComponent("UIButton");
	}

	public virtual void Update()
	{
		EZButtoncs eZButtoncs = null;
		eZButtoncs = (EZButtoncs)GameObject.Find("EZButtonController").GetComponent("EZButtoncs");
		Vector3 direction = base.gameObject.transform.TransformDirection(Vector3.forward);
		RaycastHit hitInfo = default(RaycastHit);
		Vector3 position = base.transform.position;
		if (Physics.Raycast(position, direction, out hitInfo, maxRayDistance, layerMask.value))
		{
			actBtn.Hide(false);
			if (eZButtoncs.btpress5 || Input.GetButtonDown("Use"))
			{
				GameObject gameObject = hitInfo.collider.gameObject;
				gameObject.BroadcastMessage("Action");
			}
		}
		else
		{
			actBtn.Hide(true);
		}
	}

	public virtual void Main()
	{
	}
}
