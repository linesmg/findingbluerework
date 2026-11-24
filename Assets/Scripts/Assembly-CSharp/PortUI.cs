using UnityEngine;

public static class PortUI
{
	private static readonly Rect PlateNormal = new Rect(427f, 799f, 175f, 55f);

	private static readonly Rect PlateHover = new Rect(603f, 799f, 175f, 55f);

	private const float PlateCapLeft = 19f;

	private const float PlateCapRight = 19f;

	private const float PlateBlankX = 24f;

	private static readonly Rect BackNormal = new Rect(0f, 14f, 175f, 55f);

	private static readonly Rect BackHover = new Rect(251f, 799f, 175f, 55f);

	private static readonly Rect PanelGray = new Rect(150f, 656f, 80f, 80f);

	private static readonly Color LabelFill = new Color32(236, 240, byte.MaxValue, byte.MaxValue);

	private static readonly Color LabelOutline = new Color32(70, 78, 118, byte.MaxValue);

	private static Texture2D atlas;

	private static BitmapFont gold;

	private static BitmapFont white;

	public static Texture2D Atlas
	{
		get
		{
			if (atlas == null)
			{
				atlas = Resources.Load<Texture2D>("PortUI/ui_atlas");
			}
			return atlas;
		}
	}

	public static BitmapFont Gold
	{
		get
		{
			if (gold == null)
			{
				gold = BitmapFont.Load("PortUI/font_gold");
			}
			return gold;
		}
	}

	public static BitmapFont White
	{
		get
		{
			if (white == null)
			{
				white = BitmapFont.Load("PortUI/font_white");
			}
			return white;
		}
	}

	public static void DrawAtlas(Rect screen, Rect px)
	{
		Texture2D texture2D = Atlas;
		if (!(texture2D == null))
		{
			float num = texture2D.width;
			float num2 = texture2D.height;
			GUI.DrawTextureWithTexCoords(screen, texture2D, new Rect(px.x / num, 1f - (px.y + px.height) / num2, px.width / num, px.height / num2));
		}
	}

	public static void DrawPlate(Rect r, bool hover)
	{
		Rect rect = ((!hover) ? PlateNormal : PlateHover);
		float num = r.height / rect.height;
		float num2 = 19f * num;
		float num3 = 19f * num;
		DrawAtlas(new Rect(r.x, r.y, num2, r.height), new Rect(rect.x, rect.y, 19f, rect.height));
		DrawAtlas(new Rect(r.x + num2, r.y, Mathf.Max(0f, r.width - num2 - num3), r.height), new Rect(rect.x + 24f, rect.y, 1f, rect.height));
		DrawAtlas(new Rect(r.xMax - num3, r.y, num3, r.height), new Rect(rect.xMax - 19f, rect.y, 19f, rect.height));
	}

	public static bool Button(Rect r, string label)
	{
		bool hover = r.Contains(Event.current.mousePosition);
		DrawPlate(r, hover);
		Rect r2 = new Rect(r.x, r.y, r.width, r.height * 0.86f);
		White.DrawCentered(label, r2, r2.height * 0.5f, LabelFill, LabelOutline);
		return GUI.Button(r, GUIContent.none, GUIStyle.none);
	}

	public static bool BackButton(Rect r)
	{
		DrawAtlas(r, (!r.Contains(Event.current.mousePosition)) ? BackNormal : BackHover);
		return GUI.Button(r, GUIContent.none, GUIStyle.none);
	}

	public static void Panel(Rect r)
	{
		DrawAtlas(r, PanelGray);
	}

	public static bool TryGetScreenRect(GameObject go, out Rect rect)
	{
		rect = default(Rect);
		if (go == null || !go.activeInHierarchy)
		{
			return false;
		}
		Renderer component = go.GetComponent<Renderer>();
		if (component == null || !component.enabled)
		{
			return false;
		}
		Bounds bounds = component.bounds;
		Camera camera = null;
		Rect rect2 = default(Rect);
		Camera[] allCameras = Camera.allCameras;
		foreach (Camera camera2 in allCameras)
		{
			if ((camera2.cullingMask & (1 << go.layer)) == 0 || (camera != null && camera2.depth <= camera.depth))
			{
				continue;
			}
			float num = float.MaxValue;
			float num2 = float.MaxValue;
			float num3 = float.MinValue;
			float num4 = float.MinValue;
			bool flag = true;
			for (int j = 0; j < 8; j++)
			{
				Vector3 position = bounds.center + Vector3.Scale(bounds.extents, new Vector3(((j & 1) != 0) ? 1 : (-1), ((j & 2) != 0) ? 1 : (-1), ((j & 4) != 0) ? 1 : (-1)));
				Vector3 vector = camera2.WorldToScreenPoint(position);
				if (vector.z <= 0f)
				{
					flag = false;
					break;
				}
				num = Mathf.Min(num, vector.x);
				num3 = Mathf.Max(num3, vector.x);
				num2 = Mathf.Min(num2, vector.y);
				num4 = Mathf.Max(num4, vector.y);
			}
			if (flag)
			{
				Rect pixelRect = camera2.pixelRect;
				if (!(num3 < pixelRect.xMin) && !(num > pixelRect.xMax) && !(num4 < pixelRect.yMin) && !(num2 > pixelRect.yMax))
				{
					camera = camera2;
					rect2 = new Rect(num, (float)Screen.height - num4, num3 - num, num4 - num2);
				}
			}
		}
		rect = rect2;
		return camera != null;
	}

	public static Rect CenteredRect(float cx, float cy, float w, float h)
	{
		return new Rect(cx - w / 2f, cy - h / 2f, w, h);
	}
}
