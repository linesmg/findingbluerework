using System;
using System.Collections;
using System.Collections.Generic;
using Boo.Lang;
using UnityEngine;
using UnityScript.Lang;

[Serializable]
public class EnemySpawner : MonoBehaviour
{
	[Serializable]
	internal sealed class _0024Spawn_0024228 : GenericGenerator<WaitForSeconds>
	{
		[Serializable]
		internal sealed class _0024 : GenericGeneratorEnumerator<WaitForSeconds>, IEnumerator
		{
			internal int _0024s_0024229;

			internal GameObject _0024obj_0024230;

			internal Transform _0024pos_0024231;

			internal EnemySpawner _0024self__0024232;

			public _0024(EnemySpawner self_)
			{
				_0024self__0024232 = self_;
			}

			public override bool MoveNext()
			{
				int state = _state;
				int num;
				if (state != 2)
				{
					if (state == 1 || _0024self__0024232.wait)
					{
						goto IL_018e;
					}
					if (_0024self__0024232.totalE > 0 && _0024self__0024232.amountEnemies > 0 && _0024self__0024232.onOff)
					{
						_0024self__0024232.wait = true;
						num = (Yield(2, new WaitForSeconds(UnityEngine.Random.Range(_0024self__0024232.yieldTimeMin, _0024self__0024232.yieldTimeMax))) ? 1 : 0);
						goto IL_01a2;
					}
					if (_0024self__0024232.amountEnemies == 0)
					{
						_0024self__0024232.onOff = false;
					}
				}
				else
				{
					for (_0024s_0024229 = 0; _0024s_0024229 < _0024self__0024232.enemiesToSpawnAtTheSameTime; _0024s_0024229++)
					{
						_0024obj_0024230 = _0024self__0024232.enemyPrefabs[UnityEngine.Random.Range(0, Extensions.get_length((System.Array)_0024self__0024232.enemyPrefabs))];
						_0024pos_0024231 = _0024self__0024232.spawnPoints[UnityEngine.Random.Range(0, Extensions.get_length((System.Array)_0024self__0024232.spawnPoints))];
						UnityEngine.Object.Instantiate(_0024obj_0024230, _0024pos_0024231.position, _0024pos_0024231.rotation);
					}
					_0024self__0024232.amountEnemies--;
					_0024self__0024232.wait = false;
				}
				YieldDefault(1);
				goto IL_018e;
				IL_018e:
				num = 0;
				goto IL_01a2;
				IL_01a2:
				return (byte)num != 0;
			}
		}

		internal EnemySpawner _0024self__0024233;

		public _0024Spawn_0024228(EnemySpawner self_)
		{
			_0024self__0024233 = self_;
		}

		public override IEnumerator<WaitForSeconds> GetEnumerator()
		{
			return new _0024(_0024self__0024233);
		}
	}

	public bool nolimit;

	public Transform[] spawnPoints;

	public GameObject[] enemyPrefabs;

	public int amountEnemies;

	public int tempEnemies;

	public int tempEnemies2;

	public int totalE;

	public int yieldTimeMin;

	public int yieldTimeMax;

	public int enemiesToSpawnAtTheSameTime;

	private bool wait;

	public MeshRenderer[] disableRenderers;

	public bool onOff;

	public bool triggerOn;

	public EnemySpawner()
	{
		amountEnemies = 20;
		yieldTimeMin = 2;
		yieldTimeMax = 5;
		enemiesToSpawnAtTheSameTime = 1;
	}

	public virtual void Start()
	{
		tempEnemies = amountEnemies;
		tempEnemies2 = amountEnemies;
		for (int i = 0; i < Extensions.get_length((System.Array)disableRenderers); i++)
		{
			disableRenderers[i].enabled = false;
		}
		onOff = true;
	}

	public virtual void OnTriggerStay(Collider other)
	{
		if (other.CompareTag("Player"))
		{
			triggerOn = true;
		}
	}

	public virtual void Update()
	{
		if (triggerOn)
		{
			StartCoroutine(Spawn());
		}
	}

	public virtual void addCount1()
	{
		Debug.Log("add1");
		tempEnemies--;
		if (!nolimit)
		{
			totalE--;
		}
		if (tempEnemies == 0)
		{
			Debug.Log("respwan");
			onOff = true;
			amountEnemies = tempEnemies2;
			tempEnemies = tempEnemies2;
			StartCoroutine(Spawn());
		}
	}

	public virtual IEnumerator Spawn()
	{
		return new _0024Spawn_0024228(this).GetEnumerator();
	}

	public virtual void Main()
	{
	}
}
