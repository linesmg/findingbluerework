using System;
using UnityEngine;

[Serializable]
public class AmmoPickupAK47 : MonoBehaviour
{
	public int id;

	public WeaponManager bbb;

	public AudioClip sound;

	public virtual void Start()
	{
		bbb = (WeaponManager)UnityEngine.Object.FindObjectOfType(typeof(WeaponManager));
	}

	public virtual void OnTriggerEnter(Collider other)
{
    if (other.CompareTag("Player"))
    {
        // Ищем менеджер предметов
        itemStatus item = FindObjectOfType<itemStatus>();
        if (item != null)
        {
            // Добавляем 12 патронов в запас автомата (a2)
            item.a2 += 12;

            // Воспроизводим звук подбора
            if (sound != null)
                AudioSource.PlayClipAtPoint(sound, base.transform.position);

            // Уничтожаем объект патронов
            UnityEngine.Object.Destroy(base.gameObject);
        }
    }
}

	public virtual void Main()
	{
	}
}
