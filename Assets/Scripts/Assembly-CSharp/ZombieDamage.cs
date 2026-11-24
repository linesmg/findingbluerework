using System;
using UnityEngine;

[Serializable]
public class ZombieDamage : MonoBehaviour
{
	public int bluepoint;

	public float maximumHitPoints;

	public float hitPoints;

	public Rigidbody deadReplacement;

	public GameObject GOPos;

	private ScoreManager scoreManager;

	public UIProgressBar progressBar;

	public ZombieDamage()
	{
		maximumHitPoints = 100f;
		hitPoints = 100f;
	}

	public virtual void Start()
	{
		GameObject gameObject = GameObject.FindWithTag("ScoreManager");
		scoreManager = (ScoreManager)gameObject.GetComponent("ScoreManager");
	}

	public virtual void Update()
	{
		progressBar.Value = hitPoints / 100f;
	}

	public virtual void ApplyDamage(float damage)
	{
		if (hitPoints > 0f)
		{
			hitPoints -= damage;
			if (!(hitPoints > 0f))
			{
				Replace();
			}
		}
	}

	public virtual void Replace()
	{
		if ((bool)deadReplacement)
		{
			Rigidbody rigidbody = UnityEngine.Object.Instantiate(deadReplacement, GOPos.transform.position, GOPos.transform.rotation);
			scoreManager.addScore(bluepoint);
			rigidbody.GetComponent<Rigidbody>().velocity = GetComponent<Rigidbody>().velocity;
			rigidbody.angularVelocity = GetComponent<Rigidbody>().angularVelocity;
		}
		UnityEngine.Object.Destroy(base.gameObject);
	}

	public virtual void Main()
	{
	}
}
