using System;
using UnityEngine;

[Serializable]
public class SpawnEnemyDamage : MonoBehaviour
{
	public int type;

	public int blueCount;

	public int addScore;

	public float hp;

	public float HpPerBar;

	public Rigidbody deadReplacement;

	public GameObject GOPos;

	private ScoreManager scoreManager;

	private Transform deadline;

	private Transform myTransform;

	private float totalHp;

	public UIProgressBar progressBar;

	public UIProgressBar progressBar2;

	public UIProgressBar progressBar3;

	public UIProgressBar progressBar4;

	public UIProgressBar progressBar5;

	private SaveTool stScript;

	private EnemySpawner stSpawner;

	public SpawnEnemyDamage()
	{
		hp = 100f;
		HpPerBar = 100f;
	}

	public virtual void Awake()
	{
		myTransform = base.transform;
		stScript = (SaveTool)GameObject.Find("SaveTool").GetComponent("SaveTool");
		if (type == 1)
		{
			stSpawner = (EnemySpawner)GameObject.Find("EnemySpawnArea1").GetComponent("EnemySpawner");
		}
		if (type == 2)
		{
			stSpawner = (EnemySpawner)GameObject.Find("EnemySpawnArea2").GetComponent("EnemySpawner");
		}
	}

	public virtual void Start()
	{
		hp *= stScript.enemyE;
		HpPerBar *= stScript.enemyE;
		deadline = GameObject.FindWithTag("deadLine").transform;
		GameObject gameObject = GameObject.FindWithTag("ScoreManager");
		scoreManager = (ScoreManager)gameObject.GetComponent("ScoreManager");
		totalHp = hp;
	}

	public virtual void Update()
	{
		if (totalHp == HpPerBar)
		{
			progressBar.Value = hp / totalHp;
		}
		if (totalHp == HpPerBar * 2f)
		{
			progressBar.Value = hp / (totalHp / 2f);
			progressBar2.Value = (hp - totalHp / 2f) / (totalHp / 2f);
		}
		if (totalHp == HpPerBar * 3f)
		{
			progressBar.Value = hp / (totalHp / 3f);
			progressBar2.Value = (hp - totalHp / 3f) / (totalHp / 3f);
			progressBar3.Value = (hp - totalHp / 3f * 2f) / (totalHp / 3f);
		}
		if (totalHp == HpPerBar * 4f)
		{
			progressBar.Value = hp / (totalHp / 4f);
			progressBar2.Value = (hp - totalHp / 4f) / (totalHp / 4f);
			progressBar3.Value = (hp - totalHp / 4f * 2f) / (totalHp / 4f);
			progressBar4.Value = (hp - totalHp / 4f * 3f) / (totalHp / 4f);
		}
		if (totalHp == HpPerBar * 5f)
		{
			progressBar.Value = hp / (totalHp / 5f);
			progressBar2.Value = (hp - totalHp / 5f) / (totalHp / 5f);
			progressBar3.Value = (hp - totalHp / 5f * 2f) / (totalHp / 5f);
			progressBar4.Value = (hp - totalHp / 5f * 3f) / (totalHp / 5f);
			progressBar5.Value = (hp - totalHp / 5f * 4f) / (totalHp / 5f);
		}
		if (!(myTransform.position.y >= deadline.position.y))
		{
			ApplyDamage(5000f);
		}
	}

	public virtual void ApplyDamage(float damage)
	{
		if (hp > 0f)
		{
			hp -= damage;
			if (!(hp > 0f))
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
			scoreManager.addScore(addScore);
			scoreManager.addCount(blueCount);
			stSpawner.addCount1();
			rigidbody.GetComponent<Rigidbody>().velocity = GetComponent<Rigidbody>().velocity;
			rigidbody.angularVelocity = GetComponent<Rigidbody>().angularVelocity;
		}
		UnityEngine.Object.Destroy(base.gameObject);
	}

	public virtual void Main()
	{
	}
}
