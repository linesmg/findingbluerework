using UnityEngine;

public class targetedEnemy : MonoBehaviour
{
	public Transform theTarget;

	private RaycastHit hit = default(RaycastHit);

	private float theSpeed = 2f;

	private int health = 40;

	private int id;

	private int nodePath;

	private int currentNode = 1;

	private string state = "idle";

	private float fireRate;

	private string audioState = "ready";

	public GameObject bullet;

	public GameObject lockOn;

	private GameObject lockOnCursor;

	private bool isTarget;

	private int enemyTargetIndex;

	private bool hasLockOn;

	private bool inTargetList;

	private float dist;

	public float range;

	public GameObject explosion;

	private void Start()
	{
	}

	private void Update()
	{
		CheckTargetStatus();
	}

	private void MakeCursor()
	{
		GameObject gameObject = Object.Instantiate(lockOn, GameObject.Find("Main Camera").transform.position, GameObject.Find("Main Camera").transform.rotation);
		gameObject.GetComponent<LockOn>().SetTarget(base.gameObject);
		lockOnCursor = gameObject;
		isTarget = true;
		hasLockOn = true;
	}

	private void DestroyCursor()
	{
		Object.Destroy(lockOnCursor);
		isTarget = false;
		hasLockOn = false;
	}

	private void CheckTargetStatus()
	{
		if (!(state != "die") || !(GameObject.Find("J4") != null))
		{
			return;
		}
		for (int i = 0; i < J4.GetEnemyList().Count; i++)
		{
			if (J4.GetEnemyList()[i] == base.gameObject)
			{
				enemyTargetIndex = i;
			}
		}
		float num = Vector3.Distance(base.transform.position, GameObject.Find("J4").transform.position);
		if (num > range)
		{
			if (inTargetList)
			{
				DeleteFromJ4EnemyList();
			}
		}
		else
		{
			if (!(num < range))
			{
				return;
			}
			if (!inTargetList)
			{
				if (GetComponent<Renderer>().isVisible)
				{
					AddToJ4EnemyList();
				}
				else
				{
					DeleteFromJ4EnemyList();
				}
			}
			else
			{
				if (!inTargetList)
				{
					return;
				}
				if (enemyTargetIndex == J4.GetCurrentTarget())
				{
					if (GetComponent<Renderer>().isVisible)
					{
						if (!hasLockOn)
						{
							MakeCursor();
						}
					}
					else
					{
						DeleteFromJ4EnemyList();
					}
				}
				else if (J4.GetCurrentTarget() != enemyTargetIndex && hasLockOn)
				{
					DestroyCursor();
				}
			}
		}
	}

	private void AddToJ4EnemyList()
	{
		J4.GetEnemyList().Add(base.gameObject);
		inTargetList = true;
	}

	private void DeleteFromJ4EnemyList()
	{
		J4.GetEnemyList().Remove(base.gameObject);
		DestroyCursor();
		inTargetList = false;
	}
}
