using UnityEngine;

public class weapons_IceHeart_Ice : MonoBehaviour
{
	private void Start()
	{
	}

	private void Update()
	{
		float x = Mathf.Repeat(Time.time * 0.075f, 1f);
		base.gameObject.GetComponent<Renderer>().material.SetTextureOffset("_MainTex", new Vector2(x, 0f));
	}
}
