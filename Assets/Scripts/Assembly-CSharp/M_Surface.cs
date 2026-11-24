using UnityEngine;

public class M_Surface : MonoBehaviour
{
	public enum Surface
	{
		Water = 0,
		Wood = 1,
		Metal = 2,
		Rock = 3,
		Electrical = 4,
		Blood = 5,
		Zombie = 6
	}

	public Surface surfaceProp = Surface.Rock;
}
