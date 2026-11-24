using UnityEngine;
using UnityEngine.UI;

public class newbuttoncs : MonoBehaviour
{
	public Texture2D texture;

	public Texture2D textureoff;

	public bool turnedoff;

	private void OnMouseDown()
	{
		RawImage rawImage = GetComponent<RawImage>();
		if (rawImage == null)
		{
			return;
		}
		if (rawImage.texture != textureoff)
		{
			rawImage.texture = textureoff;
			turnedoff = true;
		}
		else
		{
			rawImage.texture = texture;
			turnedoff = false;
		}
	}

	private void Start()
	{
	}

	private void Update()
	{
	}
}
