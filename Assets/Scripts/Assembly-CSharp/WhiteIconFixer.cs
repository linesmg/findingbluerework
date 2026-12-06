using UnityEngine;
using UnityEngine.UI;

public class WhiteIconFixer : MonoBehaviour
{
    private void Awake()
    {
        Image img = GetComponent<Image>();
        if (img == null || img.sprite == null) return;
        Texture2D tex = img.sprite.texture;
        if (tex == null || !tex.isReadable) return;

        Texture2D copy = new Texture2D(tex.width, tex.height, TextureFormat.RGBA32, false);
        Color[] pixels = tex.GetPixels();
        for (int i = 0; i < pixels.Length; i++)
            pixels[i] = new Color(1f, 1f, 1f, pixels[i].a);
        copy.SetPixels(pixels);
        copy.Apply();

        img.sprite = Sprite.Create(copy, img.sprite.rect, new Vector2(0.5f, 0.5f), img.sprite.pixelsPerUnit);
        img.color = Color.white;
    }
}