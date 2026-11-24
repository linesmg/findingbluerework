using System;
using Boo.Lang.Runtime;
using UnityEngine;

[Serializable]
public class ProGrids : MonoBehaviour
{
	public Color gridLineColor_XY;

	public Color gridLineColor_XZ;

	public Color gridLineColor_YZ;

	public bool showAngles;

	public bool showGrid;

	public bool drawGrid_XZ;

	public bool drawGrid_XY;

	public bool drawGrid_YZ;

	public bool snapToGrid;

	public float gridSnapSize_Base;

	public int gridUnitsIndex;

	public float gridSnapSize_Factored;

	public Vector3 gridCenterPos;

	private int halfSegs_H;

	private int halfSegs_V;

	private int visSegs;

	public int[] superUnitSize;

	private Vector3 rightRotation;

	private Vector3 leftRotation;

	private Vector3 topRotation;

	private Vector3 bottomRotation;

	private Vector3 frontRotation;

	private Vector3 backRotation;

	public Vector3 camView;

	public Vector3 gridObjPos;

	public Vector3 nearestSnapPos;

	public Vector3 activePoint;

	public ProGrids()
	{
		showAngles = true;
		showGrid = true;
		gridSnapSize_Base = 0.25f;
		gridUnitsIndex = 1;
		gridSnapSize_Factored = 0.25f;
		superUnitSize = new int[4] { 10, 10, 10, 12 };
		rightRotation = new Vector3(-1f, 0f, 0f);
		leftRotation = new Vector3(1f, 0f, 0f);
		topRotation = new Vector3(0f, -1f, 0f);
		bottomRotation = new Vector3(0f, 1f, 0f);
		frontRotation = new Vector3(0f, 0f, -1f);
		backRotation = new Vector3(0f, 0f, 1f);
	}

	public virtual void FindGridCenter()
	{
		if ((bool)Camera.current)
		{
			nearestSnapPos = Camera.current.transform.position;
			if (camView == rightRotation || camView == leftRotation)
			{
				nearestSnapPos.x += 10f * camView.x;
			}
			if (camView == backRotation || camView == frontRotation)
			{
				nearestSnapPos.z += 10f * camView.z;
			}
			if (camView == topRotation || camView == bottomRotation)
			{
				nearestSnapPos.y += 10f * camView.y;
			}
		}
		nearestSnapPos.x = gridSnapSize_Factored * Mathf.Round(nearestSnapPos.x / gridSnapSize_Factored);
		nearestSnapPos.y = gridSnapSize_Factored * Mathf.Round(nearestSnapPos.y / gridSnapSize_Factored);
		nearestSnapPos.z = gridSnapSize_Factored * Mathf.Round(nearestSnapPos.z / gridSnapSize_Factored);
		gridCenterPos = nearestSnapPos;
	}

	public virtual void CalcScreenSegs(int axisIndex)
	{
		Vector3 vector = default(Vector3);
		Vector3 vector2 = default(Vector3);
		vector = Camera.current.ScreenToWorldPoint(new Vector3(0f, 0f, 0f));
		vector2 = Camera.current.ScreenToWorldPoint(new Vector3(Camera.current.pixelWidth, Camera.current.pixelHeight, 0f));
		float num = 0f;
		float num2 = 0f;
		switch (axisIndex)
		{
		case 0:
			num = vector.x - vector2.x;
			num2 = vector.z - vector2.z;
			break;
		case 1:
			num = vector.x - vector2.x;
			num2 = vector.y - vector2.y;
			break;
		case 2:
			num = vector.z - vector2.z;
			num2 = vector.y - vector2.y;
			break;
		}
		if (!(num >= 0f))
		{
			num *= -1f;
		}
		if (!(num2 >= 0f))
		{
			num2 *= -1f;
		}
		halfSegs_H = (int)(Mathf.Round(num / gridSnapSize_Factored * 0.5f) + 1f);
		halfSegs_V = (int)(Mathf.Round(num2 / gridSnapSize_Factored * 0.5f) + 1f);
	}

	public virtual void OnDrawGizmos()
	{
		if (!showGrid)
		{
			return;
		}
		drawGrid_YZ = false;
		drawGrid_XY = false;
		drawGrid_XZ = false;
		if (Camera.current.orthographic)
		{
			camView = Camera.current.transform.TransformDirection(Vector3.forward);
			if (camView == rightRotation || camView == leftRotation)
			{
				drawGrid_YZ = true;
			}
			if (camView == backRotation || camView == frontRotation)
			{
				drawGrid_XY = true;
			}
			if (camView == topRotation || camView == bottomRotation)
			{
				drawGrid_XZ = true;
			}
		}
		float num = 0f;
		float num2 = 0f;
		float num3 = 0f;
		if (drawGrid_XZ)
		{
			Gizmos.color = new Color(0.5f, 0.5f, 0f, 0.5f);
			if (!RuntimeServices.EqualityOperator(activePoint, null) && showAngles)
			{
				Gizmos.DrawRay(new Vector3(activePoint.x - 100f, activePoint.y, activePoint.z - 100f), new Vector3(1f, 0f, 1f) * 200f);
				Gizmos.DrawRay(new Vector3(activePoint.x - 100f, activePoint.y, activePoint.z + 100f), new Vector3(1f, 0f, -1f) * 200f);
				Gizmos.DrawRay(new Vector3(activePoint.x, activePoint.y, activePoint.z + 100f), new Vector3(0f, 0f, -1f) * 200f);
				Gizmos.DrawRay(new Vector3(activePoint.x - 100f, activePoint.y, activePoint.z), new Vector3(1f, 0f, 0f) * 200f);
			}
			FindGridCenter();
			CalcScreenSegs(0);
			Gizmos.color = gridLineColor_XZ;
			visSegs = 10;
			for (num = halfSegs_H * -1; num < (float)(halfSegs_H + 1); num++)
			{
				Gizmos.DrawRay(new Vector3(gridCenterPos.x + num * gridSnapSize_Factored, gridCenterPos.y, gridCenterPos.z - (float)halfSegs_V * gridSnapSize_Factored), Vector3.forward * halfSegs_V * 2f * gridSnapSize_Factored);
			}
			for (num3 = halfSegs_V * -1; num3 < (float)(halfSegs_V + 1); num3++)
			{
				Gizmos.DrawRay(new Vector3(gridCenterPos.x - (float)halfSegs_H * gridSnapSize_Factored, gridCenterPos.y, gridCenterPos.z + num3 * gridSnapSize_Factored), Vector3.right * halfSegs_H * 2f * gridSnapSize_Factored);
			}
		}
		if (drawGrid_XY)
		{
			Gizmos.color = new Color(0.5f, 0.5f, 0f, 0.5f);
			if (!RuntimeServices.EqualityOperator(activePoint, null) && showAngles)
			{
				Gizmos.DrawRay(new Vector3(activePoint.x - 100f, activePoint.y - 100f, activePoint.z), new Vector3(1f, 1f, 0f) * 200f);
				Gizmos.DrawRay(new Vector3(activePoint.x - 100f, activePoint.y + 100f, activePoint.z), new Vector3(1f, -1f, 0f) * 200f);
				Gizmos.DrawRay(new Vector3(activePoint.x, activePoint.y + 100f, activePoint.z), new Vector3(0f, -1f, 0f) * 200f);
				Gizmos.DrawRay(new Vector3(activePoint.x - 100f, activePoint.y, activePoint.z), new Vector3(1f, 0f, 0f) * 200f);
			}
			FindGridCenter();
			CalcScreenSegs(1);
			Gizmos.color = gridLineColor_XY;
			for (num = halfSegs_H * -1; num < (float)(halfSegs_H + 1); num++)
			{
				Gizmos.DrawRay(new Vector3(gridCenterPos.x + num * gridSnapSize_Factored, gridCenterPos.y - (float)halfSegs_V * gridSnapSize_Factored, gridCenterPos.z), Vector3.up * halfSegs_V * 2f * gridSnapSize_Factored);
			}
			for (num2 = halfSegs_V * -1; num2 < (float)(halfSegs_V + 1); num2++)
			{
				Gizmos.DrawRay(new Vector3(gridCenterPos.x - (float)halfSegs_H * gridSnapSize_Factored, gridCenterPos.y + num2 * gridSnapSize_Factored, gridCenterPos.z), Vector3.right * halfSegs_H * 2f * gridSnapSize_Factored);
			}
		}
		if (drawGrid_YZ)
		{
			Gizmos.color = new Color(0.5f, 0.5f, 0f, 0.5f);
			if (!RuntimeServices.EqualityOperator(activePoint, null) && showAngles)
			{
				Gizmos.DrawRay(new Vector3(activePoint.x, activePoint.y - 100f, activePoint.z - 100f), new Vector3(0f, 1f, 1f) * 200f);
				Gizmos.DrawRay(new Vector3(activePoint.x, activePoint.y + 100f, activePoint.z - 100f), new Vector3(0f, -1f, 1f) * 200f);
				Gizmos.DrawRay(new Vector3(activePoint.x, activePoint.y + 100f, activePoint.z), new Vector3(0f, -1f, 0f) * 200f);
				Gizmos.DrawRay(new Vector3(activePoint.x, activePoint.y, activePoint.z - 100f), new Vector3(0f, 0f, 1f) * 200f);
			}
			FindGridCenter();
			CalcScreenSegs(2);
			Gizmos.color = gridLineColor_YZ;
			for (num3 = halfSegs_H * -1; num3 < (float)(halfSegs_H + 1); num3++)
			{
				Gizmos.DrawRay(new Vector3(gridCenterPos.x, gridCenterPos.y - (float)halfSegs_V * gridSnapSize_Factored, gridCenterPos.z + num3 * gridSnapSize_Factored), Vector3.up * halfSegs_V * 2f * gridSnapSize_Factored);
			}
			for (num2 = halfSegs_V * -1; num2 < (float)(halfSegs_V + 1); num2++)
			{
				Gizmos.DrawRay(new Vector3(gridCenterPos.x, gridCenterPos.y + num2 * gridSnapSize_Factored, gridCenterPos.z - (float)halfSegs_H * gridSnapSize_Factored), Vector3.forward * halfSegs_H * 2f * gridSnapSize_Factored);
			}
		}
	}

	public virtual void Main()
	{
	}
}
