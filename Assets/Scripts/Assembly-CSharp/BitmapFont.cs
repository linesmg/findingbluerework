using System.Collections.Generic;
using System.Globalization;
using UnityEngine;

public class BitmapFont
{
	private struct Glyph
	{
		public Rect uv;

		public float w;

		public float h;

		public float xo;

		public float yo;

		public float adv;
	}

	private readonly Dictionary<char, Glyph> glyphs = new Dictionary<char, Glyph>();

	private Texture2D tex;

	private float lineHeight = 1f;

	public float LineHeight
	{
		get
		{
			return lineHeight;
		}
	}

	public static BitmapFont Load(string path)
	{
		BitmapFont bitmapFont = new BitmapFont();
		bitmapFont.tex = Resources.Load<Texture2D>(path);
		TextAsset textAsset = Resources.Load<TextAsset>(path);
		if (bitmapFont.tex == null || textAsset == null)
		{
			return bitmapFont;
		}
		float num = 1f;
		float num2 = 1f;
		string[] array = textAsset.text.Split('\n');
		foreach (string text in array)
		{
			string text2 = text.Trim();
			if (text2.StartsWith("common "))
			{
				bitmapFont.lineHeight = Field(text2, "lineHeight");
				num = Field(text2, "scaleW");
				num2 = Field(text2, "scaleH");
			}
			else if (text2.StartsWith("char "))
			{
				float num3 = Field(text2, "x");
				float num4 = Field(text2, "y");
				float num5 = Field(text2, "width");
				float num6 = Field(text2, "height");
				bitmapFont.glyphs[(char)(int)Field(text2, "id")] = new Glyph
				{
					uv = new Rect(num3 / num, 1f - (num4 + num6) / num2, num5 / num, num6 / num2),
					w = num5,
					h = num6,
					xo = Field(text2, "xoffset"),
					yo = Field(text2, "yoffset"),
					adv = Field(text2, "xadvance")
				};
			}
		}
		Glyph value;
		if (!bitmapFont.glyphs.ContainsKey('\'') && bitmapFont.glyphs.TryGetValue('’', out value))
		{
			bitmapFont.glyphs['\''] = value;
		}
		return bitmapFont;
	}

	private static float Field(string line, string key)
	{
		int num = line.IndexOf(" " + key + "=");
		if (num < 0)
		{
			return 0f;
		}
		num += key.Length + 2;
		int i;
		for (i = num; i < line.Length && line[i] != ' '; i++)
		{
		}
		float result;
		float.TryParse(line.Substring(num, i - num), NumberStyles.Float, CultureInfo.InvariantCulture, out result);
		return result;
	}

	public float Width(string s, float size)
	{
		float num = size / lineHeight;
		float num2 = 0f;
		foreach (char key in s)
		{
			Glyph value;
			if (glyphs.TryGetValue(key, out value))
			{
				num2 += value.adv * num;
			}
		}
		return num2;
	}

	public void Draw(string s, Vector2 pos, float size, Color color)
	{
		if (tex == null)
		{
			return;
		}
		float num = size / lineHeight;
		float num2 = pos.x;
		Color color2 = GUI.color;
		GUI.color = color;
		foreach (char key in s)
		{
			Glyph value;
			if (glyphs.TryGetValue(key, out value))
			{
				if (value.w > 0f)
				{
					GUI.DrawTextureWithTexCoords(new Rect(num2 + value.xo * num, pos.y + value.yo * num, value.w * num, value.h * num), tex, value.uv);
				}
				num2 += value.adv * num;
			}
		}
		GUI.color = color2;
	}

	public void DrawOutlined(string s, Vector2 pos, float size, Color fill, Color outline)
	{
		float num = Mathf.Max(1f, size / 14f);
		for (int i = -1; i <= 1; i++)
		{
			for (int j = -1; j <= 1; j++)
			{
				if (i != 0 || j != 0)
				{
					Draw(s, pos + new Vector2((float)i * num, (float)j * num), size, outline);
				}
			}
		}
		Draw(s, pos, size, fill);
	}

	public void DrawCentered(string s, Rect r, float size, Color fill, Color outline)
	{
		Vector2 pos = new Vector2(r.center.x - Width(s, size) / 2f, r.center.y - size / 2f);
		DrawOutlined(s, pos, size, fill, outline);
	}

	public float DrawWrapped(string s, Rect r, float size, Color fill, Color outline, bool center)
	{
		List<string> list = new List<string>();
		string text = string.Empty;
		string[] array = s.Split(' ');
		foreach (string text2 in array)
		{
			string text3 = ((text.Length != 0) ? (text + " " + text2) : text2);
			if (Width(text3, size) > r.width && text.Length > 0)
			{
				list.Add(text);
				text = text2;
			}
			else
			{
				text = text3;
			}
		}
		if (text.Length > 0)
		{
			list.Add(text);
		}
		float num = r.y;
		foreach (string item in list)
		{
			float x = ((!center) ? r.x : (r.center.x - Width(item, size) / 2f));
			DrawOutlined(item, new Vector2(x, num), size, fill, outline);
			num += size * 1.15f;
		}
		return num - r.y;
	}
}
