using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class J4 : MonoBehaviour
{
	public EZButtoncs ttp;

	private string state = "idle";

	public int ammo = 200;

	public int ammoMax = 200;

	public int missleAmmo = 10;

	public int missleAmmoMax = 10;

	private float fSpeed = 5f;

	private float bSpeed = 3f;

	private int health = 100;

	private int healthMax = 100;

	private bool airborne;

	private float fireRate;

	public GameObject bullet;

	public GameObject missle;

	private static List<GameObject> enemys = new List<GameObject>();

	private static int currentTarget = 0;

	public GameObject explosion;

	public Texture2D healthBar;

	public itemStatus itemSC;

	public SpriteText txt;

	public bool controlEnable;

	public bool turnOn;

	public float delayTime;

	private void Awake()
	{
		ttp = GameObject.Find("EZButtonController").GetComponent<EZButtoncs>();
		itemSC = GameObject.Find("02ItemStatus").GetComponent<itemStatus>();
		txt = GameObject.Find("EZbulletLeft7").GetComponent<SpriteText>();
	}

	private void Start()
	{
	}

	private void Update()
	{
		if (controlEnable)
		{
			txt.Text = string.Empty + itemSC.a7;
		}
		FireHomingMissles();
		SelectTarget();
	}

	private void SelectTarget()
	{
		if (Input.GetKeyDown("f"))
		{
			currentTarget++;
			if (currentTarget > enemys.Count - 1)
			{
				currentTarget = 0;
			}
		}
	}

	private void FireHomingMissles()
	{
		if (ttp.btpress7 && !turnOn)
		{
			StartCoroutine(Delay());
			if (itemSC.a7 > 0)
			{
				itemSC.a7--;
				GameObject gameObject = Object.Instantiate(missle, GameObject.Find("missleSpawnL").transform.position, GameObject.Find("missleSpawnL").transform.rotation);
				GameObject gameObject2 = Object.Instantiate(missle, GameObject.Find("missleSpawnR").transform.position, GameObject.Find("missleSpawnR").transform.rotation);
			}
		}
	}

	public static List<GameObject> GetEnemyList()
	{
		return enemys;
	}

	public static int GetCurrentTarget()
	{
		return currentTarget;
	}

	public static void SetCurrentTarget(int newTarget)
	{
		currentTarget = newTarget;
		if (currentTarget < 0)
		{
			currentTarget = 0;
		}
		else if (currentTarget > enemys.Count)
		{
			currentTarget = enemys.Count;
		}
	}

	private IEnumerator Delay()
	{
		turnOn = true;
		yield return new WaitForSeconds(delayTime);
		turnOn = false;
	}
}
