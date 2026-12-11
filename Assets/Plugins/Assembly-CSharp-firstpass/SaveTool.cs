using PreviewLabs;
using UnityEngine;

public class SaveTool : MonoBehaviour
{
	public int idLevel;

	public int hiscoreC;

	public int soundOn;

	public int musicOn;

	public bool eventOn;

	public int playerE;

	public float enemyE;

	public float enemyA;

	public float enemyF;

	private void Awake()
	{
		if (idLevel >= 10 && idLevel < 20)
		{
			enemyE = 1f;
		}
		if (idLevel > 20 && idLevel < 30)
		{
			enemyE = 1.5f;
		}
		if (idLevel > 30 && idLevel < 40)
		{
			enemyE = 2f;
		}
		if (idLevel > 40 && idLevel < 50)
		{
			enemyE = 2.5f;
		}
		if (idLevel > 50 && idLevel < 60)
		{
			enemyE = 3f;
		}
		if (idLevel > 60 && idLevel < 70)
		{
			enemyE = 3f;
		}
		if (idLevel > 70 && idLevel < 80)
		{
			enemyE = 3f;
		}
		if (idLevel > 80 && idLevel < 90)
		{
			enemyE = 3f;
		}
		if (idLevel > 90 && idLevel < 100)
		{
			enemyE = 3f;
		}
		if (idLevel > 100 && idLevel < 110)
		{
			enemyE = 3f;
		}
		if (idLevel > 110 && idLevel < 210)
		{
			enemyE = 3f;
		}
		if (idLevel >= 10 && idLevel < 20)
		{
			enemyA = 1f;
		}
		if (idLevel > 20 && idLevel < 30)
		{
			enemyA = 1.5f;
		}
		if (idLevel > 30 && idLevel < 40)
		{
			enemyA = 2f;
		}
		if (idLevel > 40 && idLevel < 50)
		{
			enemyA = 2.5f;
		}
		if (idLevel > 50 && idLevel < 60)
		{
			enemyA = 3f;
		}
		if (idLevel > 60 && idLevel < 70)
		{
			enemyA = 3f;
		}
		if (idLevel > 70 && idLevel < 80)
		{
			enemyA = 3f;
		}
		if (idLevel > 80 && idLevel < 90)
		{
			enemyA = 3f;
		}
		if (idLevel > 90 && idLevel < 100)
		{
			enemyA = 3f;
		}
		if (idLevel > 100 && idLevel < 110)
		{
			enemyA = 3f;
		}
		if (idLevel > 110 && idLevel < 210)
		{
				enemyA = 3f;
		}
		if (idLevel >= 10 && idLevel < 20)
		{
			enemyF = 1f;
		}
		if (idLevel > 20 && idLevel < 30)
		{
			enemyF = 1.5f;
		}
		if (idLevel > 30 && idLevel < 40)
		{
			enemyF = 1.5f;
		}
		if (idLevel > 40 && idLevel < 50)
		{
			enemyF = 2f;
		}
		if (idLevel > 50 && idLevel < 60)
		{
			enemyF = 2f;
		}
		if (idLevel > 60 && idLevel < 70)
		{
			enemyF = 2f;
		}
		if (idLevel > 70 && idLevel < 80)
		{
			enemyF = 2.5f;
		}
		if (idLevel > 80 && idLevel < 90)
		{
			enemyF = 2.5f;
		}
		if (idLevel > 90 && idLevel < 100)
		{
			enemyF = 2.5f;
		}
		if (idLevel > 100 && idLevel < 110)
		{
			enemyF = 3f;
		}
		if (idLevel > 110 && idLevel < 210)
		{
			enemyF = 3.5f;
		}
	}

	private void Start()
	{
		eventOn = false;
	}

	private void Update()
	{
	}

	// -----------------------------------------------------------------
	// Безопасное чтение PlayerPrefs без спама Easy Save 2 Error:
	// проверяем наличие файла сохранения через ES2.Exists и
	// дополнительно оборачиваем чтение в try/catch.
	// -----------------------------------------------------------------

	private static bool HasES2Save()
	{
		try
		{
			return ES2.Exists("file.es?encrypt=true&password=enMoney");
		}
		catch
		{
			return false;
		}
	}

		private static int SafeGetInt(string key, int defaultValue)
	{
		try
		{
			string fullPath = "file.es?tag=" + key + "&encrypt=true&password=enMoney";
			if (!ES2.Exists(fullPath))
				return defaultValue;
			return PreviewLabs.PlayerPrefs.GetInt(key, defaultValue);
		}
		catch
		{
			return defaultValue;
		}
	}


	public void loadE()
	{
		playerE = SafeGetInt("energy", 0);
	}

	public void Loadsound()
	{
		soundOn = SafeGetInt("soundOn", 0);
		musicOn = SafeGetInt("musicOn", 0);
	}

	public void LoadScore()
	{
		if (idLevel == 10)
		{
			hiscoreC = SafeGetInt("hiscore10", 0);
		}
		if (idLevel == 11)
		{
			hiscoreC = SafeGetInt("hiscore11", 0);
		}
		if (idLevel == 12)
		{
			hiscoreC = SafeGetInt("hiscore12", 0);
		}
		if (idLevel == 13)
		{
			hiscoreC = SafeGetInt("hiscore13", 0);
		}
		if (idLevel == 14)
		{
			hiscoreC = SafeGetInt("hiscore14", 0);
		}
		if (idLevel == 15)
		{
			hiscoreC = SafeGetInt("hiscore15", 0);
		}
		if (idLevel == 16)
		{
			hiscoreC = SafeGetInt("hiscore16", 0);
		}
		if (idLevel == 21)
		{
			hiscoreC = SafeGetInt("hiscore21", 0);
		}
		if (idLevel == 22)
		{
			hiscoreC = SafeGetInt("hiscore22", 0);
		}
		if (idLevel == 23)
		{
			hiscoreC = SafeGetInt("hiscore23", 0);
		}
		if (idLevel == 24)
		{
			hiscoreC = SafeGetInt("hiscore24", 0);
		}
		if (idLevel == 25)
		{
			hiscoreC = SafeGetInt("hiscore25", 0);
		}
		if (idLevel == 26)
		{
			hiscoreC = SafeGetInt("hiscore26", 0);
		}
		if (idLevel == 31)
		{
			hiscoreC = SafeGetInt("hiscore31", 0);
		}
		if (idLevel == 32)
		{
			hiscoreC = SafeGetInt("hiscore32", 0);
		}
		if (idLevel == 33)
		{
			hiscoreC = SafeGetInt("hiscore33", 0);
		}
		if (idLevel == 34)
		{
			hiscoreC = SafeGetInt("hiscore34", 0);
		}
		if (idLevel == 35)
		{
			hiscoreC = SafeGetInt("hiscore35", 0);
		}
		if (idLevel == 36)
		{
			hiscoreC = SafeGetInt("hiscore36", 0);
		}
		if (idLevel == 41)
		{
			hiscoreC = SafeGetInt("hiscore41", 0);
		}
		if (idLevel == 42)
		{
			hiscoreC = SafeGetInt("hiscore42", 0);
		}
		if (idLevel == 43)
		{
			hiscoreC = SafeGetInt("hiscore43", 0);
		}
		if (idLevel == 44)
		{
			hiscoreC = SafeGetInt("hiscore44", 0);
		}
		if (idLevel == 45)
		{
			hiscoreC = SafeGetInt("hiscore45", 0);
		}
		if (idLevel == 46)
		{
			hiscoreC = SafeGetInt("hiscore46", 0);
		}
		if (idLevel == 51)
		{
			hiscoreC = SafeGetInt("hiscore51", 0);
		}
		if (idLevel == 52)
		{
			hiscoreC = SafeGetInt("hiscore52", 0);
		}
		if (idLevel == 53)
		{
			hiscoreC = SafeGetInt("hiscore53", 0);
		}
		if (idLevel == 54)
		{
			hiscoreC = SafeGetInt("hiscore54", 0);
		}
		if (idLevel == 55)
		{
			hiscoreC = SafeGetInt("hiscore55", 0);
		}
		if (idLevel == 56)
		{
			hiscoreC = SafeGetInt("hiscore56", 0);
		}
		if (idLevel == 61)
		{
			hiscoreC = SafeGetInt("hiscore61", 0);
		}
		if (idLevel == 62)
		{
			hiscoreC = SafeGetInt("hiscore62", 0);
		}
		if (idLevel == 63)
		{
			hiscoreC = SafeGetInt("hiscore63", 0);
		}
		if (idLevel == 64)
		{
			hiscoreC = SafeGetInt("hiscore64", 0);
		}
		if (idLevel == 65)
		{
			hiscoreC = SafeGetInt("hiscore65", 0);
		}
		if (idLevel == 66)
		{
			hiscoreC = SafeGetInt("hiscore66", 0);
		}
		if (idLevel == 71)
		{
			hiscoreC = SafeGetInt("hiscore71", 0);
		}
		if (idLevel == 72)
		{
			hiscoreC = SafeGetInt("hiscore72", 0);
		}
		if (idLevel == 73)
		{
			hiscoreC = SafeGetInt("hiscore73", 0);
		}
		if (idLevel == 74)
		{
			hiscoreC = SafeGetInt("hiscore74", 0);
		}
		if (idLevel == 75)
		{
			hiscoreC = SafeGetInt("hiscore75", 0);
		}
		if (idLevel == 76)
		{
			hiscoreC = SafeGetInt("hiscore76", 0);
		}
		if (idLevel == 81)
		{
			hiscoreC = SafeGetInt("hiscore81", 0);
		}
		if (idLevel == 82)
		{
			hiscoreC = SafeGetInt("hiscore82", 0);
		}
		if (idLevel == 83)
		{
			hiscoreC = SafeGetInt("hiscore83", 0);
		}
		if (idLevel == 84)
		{
			hiscoreC = SafeGetInt("hiscore84", 0);
		}
		if (idLevel == 85)
		{
			hiscoreC = SafeGetInt("hiscore85", 0);
		}
		if (idLevel == 86)
		{
			hiscoreC = SafeGetInt("hiscore86", 0);
		}
		if (idLevel == 91)
		{
			hiscoreC = SafeGetInt("hiscore91", 0);
		}
		if (idLevel == 92)
		{
			hiscoreC = SafeGetInt("hiscore92", 0);
		}
		if (idLevel == 93)
		{
			hiscoreC = SafeGetInt("hiscore93", 0);
		}
		if (idLevel == 94)
		{
			hiscoreC = SafeGetInt("hiscore94", 0);
		}
		if (idLevel == 95)
		{
			hiscoreC = SafeGetInt("hiscore95", 0);
		}
		if (idLevel == 96)
		{
			hiscoreC = SafeGetInt("hiscore96", 0);
		}
		if (idLevel == 101)
		{
			hiscoreC = SafeGetInt("hiscore101", 0);
		}
		if (idLevel == 102)
		{
			hiscoreC = SafeGetInt("hiscore102", 0);
		}
		if (idLevel == 103)
		{
			hiscoreC = SafeGetInt("hiscore103", 0);
		}
		if (idLevel == 104)
		{
			hiscoreC = SafeGetInt("hiscore104", 0);
		}
		if (idLevel == 105)
		{
			hiscoreC = SafeGetInt("hiscore105", 0);
		}
		if (idLevel == 106)
		{
			hiscoreC = SafeGetInt("hiscore106", 0);
		}
		if (idLevel == 111)
		{
			hiscoreC = SafeGetInt("hiscore111", 0);
		}
		if (idLevel == 112)
		{
			hiscoreC = SafeGetInt("hiscore112", 0);
		}
		if (idLevel == 113)
		{
			hiscoreC = SafeGetInt("hiscore113", 0);
		}
		if (idLevel == 114)
		{
			hiscoreC = SafeGetInt("hiscore114", 0);
		}
		if (idLevel == 115)
		{
			hiscoreC = SafeGetInt("hiscore115", 0);
		}
		if (idLevel == 116)
		{
			hiscoreC = SafeGetInt("hiscore116", 0);
		}
		if (idLevel == 121)
		{
			hiscoreC = SafeGetInt("hiscore121", 0);
		}
		if (idLevel == 122)
		{
			hiscoreC = SafeGetInt("hiscore122", 0);
		}
		if (idLevel == 123)
		{
			hiscoreC = SafeGetInt("hiscore123", 0);
		}
		if (idLevel == 124)
		{
			hiscoreC = SafeGetInt("hiscore124", 0);
		}
		if (idLevel == 125)
		{
			hiscoreC = SafeGetInt("hiscore125", 0);
		}
		if (idLevel == 126)
		{
			hiscoreC = SafeGetInt("hiscore126", 0);
		}
		if (idLevel == 131)
		{
			hiscoreC = SafeGetInt("hiscore131", 0);
		}
		if (idLevel == 132)
		{
			hiscoreC = SafeGetInt("hiscore132", 0);
		}
		if (idLevel == 133)
		{
			hiscoreC = SafeGetInt("hiscore133", 0);
		}
		if (idLevel == 134)
		{
			hiscoreC = SafeGetInt("hiscore134", 0);
		}
		if (idLevel == 135)
		{
			hiscoreC = SafeGetInt("hiscore135", 0);
		}
		if (idLevel == 136)
		{
			hiscoreC = SafeGetInt("hiscore136", 0);
		}
		if (idLevel == 141)
		{
			hiscoreC = SafeGetInt("hiscore141", 0);
		}
		if (idLevel == 142)
		{
			hiscoreC = SafeGetInt("hiscore142", 0);
		}
		if (idLevel == 143)
		{
			hiscoreC = SafeGetInt("hiscore143", 0);
		}
		if (idLevel == 144)
		{
			hiscoreC = SafeGetInt("hiscore144", 0);
		}
		if (idLevel == 145)
		{
			hiscoreC = SafeGetInt("hiscore145", 0);
		}
		if (idLevel == 146)
		{
			hiscoreC = SafeGetInt("hiscore146", 0);
		}
		if (idLevel == 151)
		{
			hiscoreC = SafeGetInt("hiscore151", 0);
		}
		if (idLevel == 152)
		{
			hiscoreC = SafeGetInt("hiscore152", 0);
		}
		if (idLevel == 153)
		{
			hiscoreC = SafeGetInt("hiscore153", 0);
		}
		if (idLevel == 154)
		{
			hiscoreC = SafeGetInt("hiscore154", 0);
		}
		if (idLevel == 155)
		{
			hiscoreC = SafeGetInt("hiscore155", 0);
		}
		if (idLevel == 156)
		{
			hiscoreC = SafeGetInt("hiscore156", 0);
		}
		if (idLevel == 161)
		{
			hiscoreC = SafeGetInt("hiscore161", 0);
		}
		if (idLevel == 162)
		{
			hiscoreC = SafeGetInt("hiscore162", 0);
		}
		if (idLevel == 163)
		{
			hiscoreC = SafeGetInt("hiscore163", 0);
		}
		if (idLevel == 164)
		{
			hiscoreC = SafeGetInt("hiscore164", 0);
		}
		if (idLevel == 165)
		{
			hiscoreC = SafeGetInt("hiscore165", 0);
		}
		if (idLevel == 166)
		{
			hiscoreC = SafeGetInt("hiscore166", 0);
		}
		if (idLevel == 171)
		{
			hiscoreC = SafeGetInt("hiscore171", 0);
		}
		if (idLevel == 172)
		{
			hiscoreC = SafeGetInt("hiscore172", 0);
		}
		if (idLevel == 173)
		{
			hiscoreC = SafeGetInt("hiscore173", 0);
		}
		if (idLevel == 174)
		{
			hiscoreC = SafeGetInt("hiscore174", 0);
		}
		if (idLevel == 175)
		{
			hiscoreC = SafeGetInt("hiscore175", 0);
		}
		if (idLevel == 176)
		{
			hiscoreC = SafeGetInt("hiscore176", 0);
		}
		if (idLevel == 181)
		{
			hiscoreC = SafeGetInt("hiscore181", 0);
		}
		if (idLevel == 182)
		{
			hiscoreC = SafeGetInt("hiscore182", 0);
		}
		if (idLevel == 183)
		{
			hiscoreC = SafeGetInt("hiscore183", 0);
		}
		if (idLevel == 184)
		{
			hiscoreC = SafeGetInt("hiscore184", 0);
		}
		if (idLevel == 185)
		{
			hiscoreC = SafeGetInt("hiscore185", 0);
		}
		if (idLevel == 186)
		{
			hiscoreC = SafeGetInt("hiscore186", 0);
		}
		if (idLevel == 191)
		{
			hiscoreC = SafeGetInt("hiscore191", 0);
		}
		if (idLevel == 192)
		{
			hiscoreC = SafeGetInt("hiscore192", 0);
		}
		if (idLevel == 193)
		{
			hiscoreC = SafeGetInt("hiscore193", 0);
		}
		if (idLevel == 194)
		{
			hiscoreC = SafeGetInt("hiscore194", 0);
		}
		if (idLevel == 195)
		{
			hiscoreC = SafeGetInt("hiscore195", 0);
		}
		if (idLevel == 196)
		{
			hiscoreC = SafeGetInt("hiscore196", 0);
		}
		if (idLevel == 201)
		{
			hiscoreC = SafeGetInt("hiscore201", 0);
		}
		if (idLevel == 202)
		{
			hiscoreC = SafeGetInt("hiscore202", 0);
		}
		if (idLevel == 203)
		{
			hiscoreC = SafeGetInt("hiscore203", 0);
		}
		if (idLevel == 204)
		{
			hiscoreC = SafeGetInt("hiscore204", 0);
		}
		if (idLevel == 205)
		{
			hiscoreC = SafeGetInt("hiscore205", 0);
		}
		if (idLevel == 206)
		{
			hiscoreC = SafeGetInt("hiscore206", 0);
		}
	}

	public void SaveScore()
	{
		if (idLevel == 10)
		{
			PreviewLabs.PlayerPrefs.SetInt("hiscore10", hiscoreC);
		}
		if (idLevel == 11)
		{
			PreviewLabs.PlayerPrefs.SetInt("hiscore11", hiscoreC);
		}
		if (idLevel == 12)
		{
			PreviewLabs.PlayerPrefs.SetInt("hiscore12", hiscoreC);
		}
		if (idLevel == 13)
		{
			PreviewLabs.PlayerPrefs.SetInt("hiscore13", hiscoreC);
		}
		if (idLevel == 14)
		{
			PreviewLabs.PlayerPrefs.SetInt("hiscore14", hiscoreC);
		}
		if (idLevel == 15)
		{
			PreviewLabs.PlayerPrefs.SetInt("hiscore15", hiscoreC);
		}
		if (idLevel == 16)
		{
			PreviewLabs.PlayerPrefs.SetInt("hiscore16", hiscoreC);
		}
		if (idLevel == 21)
		{
			PreviewLabs.PlayerPrefs.SetInt("hiscore21", hiscoreC);
		}
		if (idLevel == 22)
		{
			PreviewLabs.PlayerPrefs.SetInt("hiscore22", hiscoreC);
		}
		if (idLevel == 23)
		{
			PreviewLabs.PlayerPrefs.SetInt("hiscore23", hiscoreC);
		}
		if (idLevel == 24)
		{
			PreviewLabs.PlayerPrefs.SetInt("hiscore24", hiscoreC);
		}
		if (idLevel == 25)
		{
			PreviewLabs.PlayerPrefs.SetInt("hiscore25", hiscoreC);
		}
		if (idLevel == 26)
		{
			PreviewLabs.PlayerPrefs.SetInt("hiscore26", hiscoreC);
		}
		if (idLevel == 31)
		{
			PreviewLabs.PlayerPrefs.SetInt("hiscore31", hiscoreC);
		}
		if (idLevel == 32)
		{
			PreviewLabs.PlayerPrefs.SetInt("hiscore32", hiscoreC);
		}
		if (idLevel == 33)
		{
			PreviewLabs.PlayerPrefs.SetInt("hiscore33", hiscoreC);
		}
		if (idLevel == 34)
		{
			PreviewLabs.PlayerPrefs.SetInt("hiscore34", hiscoreC);
		}
		if (idLevel == 35)
		{
			PreviewLabs.PlayerPrefs.SetInt("hiscore35", hiscoreC);
		}
		if (idLevel == 36)
		{
			PreviewLabs.PlayerPrefs.SetInt("hiscore36", hiscoreC);
		}
		if (idLevel == 41)
		{
			PreviewLabs.PlayerPrefs.SetInt("hiscore41", hiscoreC);
		}
		if (idLevel == 42)
		{
			PreviewLabs.PlayerPrefs.SetInt("hiscore42", hiscoreC);
		}
		if (idLevel == 43)
		{
			PreviewLabs.PlayerPrefs.SetInt("hiscore43", hiscoreC);
		}
		if (idLevel == 44)
		{
			PreviewLabs.PlayerPrefs.SetInt("hiscore44", hiscoreC);
		}
		if (idLevel == 45)
		{
			PreviewLabs.PlayerPrefs.SetInt("hiscore45", hiscoreC);
		}
		if (idLevel == 46)
		{
			PreviewLabs.PlayerPrefs.SetInt("hiscore46", hiscoreC);
		}
		if (idLevel == 51)
		{
			PreviewLabs.PlayerPrefs.SetInt("hiscore51", hiscoreC);
		}
		if (idLevel == 52)
		{
			PreviewLabs.PlayerPrefs.SetInt("hiscore52", hiscoreC);
		}
		if (idLevel == 53)
		{
			PreviewLabs.PlayerPrefs.SetInt("hiscore53", hiscoreC);
		}
		if (idLevel == 54)
		{
			PreviewLabs.PlayerPrefs.SetInt("hiscore54", hiscoreC);
		}
		if (idLevel == 55)
		{
			PreviewLabs.PlayerPrefs.SetInt("hiscore55", hiscoreC);
		}
		if (idLevel == 56)
		{
			PreviewLabs.PlayerPrefs.SetInt("hiscore56", hiscoreC);
		}
		if (idLevel == 61)
		{
			PreviewLabs.PlayerPrefs.SetInt("hiscore61", hiscoreC);
		}
		if (idLevel == 62)
		{
			PreviewLabs.PlayerPrefs.SetInt("hiscore62", hiscoreC);
		}
		if (idLevel == 63)
		{
			PreviewLabs.PlayerPrefs.SetInt("hiscore63", hiscoreC);
		}
		if (idLevel == 64)
		{
			PreviewLabs.PlayerPrefs.SetInt("hiscore64", hiscoreC);
		}
		if (idLevel == 65)
		{
			PreviewLabs.PlayerPrefs.SetInt("hiscore65", hiscoreC);
		}
		if (idLevel == 66)
		{
			PreviewLabs.PlayerPrefs.SetInt("hiscore66", hiscoreC);
		}
		if (idLevel == 71)
		{
			PreviewLabs.PlayerPrefs.SetInt("hiscore71", hiscoreC);
		}
		if (idLevel == 72)
		{
			PreviewLabs.PlayerPrefs.SetInt("hiscore72", hiscoreC);
		}
		if (idLevel == 73)
		{
			PreviewLabs.PlayerPrefs.SetInt("hiscore73", hiscoreC);
		}
		if (idLevel == 74)
		{
			PreviewLabs.PlayerPrefs.SetInt("hiscore74", hiscoreC);
		}
		if (idLevel == 75)
		{
			PreviewLabs.PlayerPrefs.SetInt("hiscore75", hiscoreC);
		}
		if (idLevel == 76)
		{
			PreviewLabs.PlayerPrefs.SetInt("hiscore76", hiscoreC);
		}
		if (idLevel == 81)
		{
			PreviewLabs.PlayerPrefs.SetInt("hiscore81", hiscoreC);
		}
		if (idLevel == 82)
		{
			PreviewLabs.PlayerPrefs.SetInt("hiscore82", hiscoreC);
		}
		if (idLevel == 83)
		{
			PreviewLabs.PlayerPrefs.SetInt("hiscore83", hiscoreC);
		}
		if (idLevel == 84)
		{
			PreviewLabs.PlayerPrefs.SetInt("hiscore84", hiscoreC);
		}
		if (idLevel == 85)
		{
			PreviewLabs.PlayerPrefs.SetInt("hiscore85", hiscoreC);
		}
		if (idLevel == 86)
		{
			PreviewLabs.PlayerPrefs.SetInt("hiscore86", hiscoreC);
		}
		if (idLevel == 91)
		{
			PreviewLabs.PlayerPrefs.SetInt("hiscore91", hiscoreC);
		}
		if (idLevel == 92)
		{
			PreviewLabs.PlayerPrefs.SetInt("hiscore92", hiscoreC);
		}
		if (idLevel == 93)
		{
			PreviewLabs.PlayerPrefs.SetInt("hiscore93", hiscoreC);
		}
		if (idLevel == 94)
		{
			PreviewLabs.PlayerPrefs.SetInt("hiscore94", hiscoreC);
		}
		if (idLevel == 95)
		{
			PreviewLabs.PlayerPrefs.SetInt("hiscore95", hiscoreC);
		}
		if (idLevel == 96)
		{
			PreviewLabs.PlayerPrefs.SetInt("hiscore96", hiscoreC);
		}
		if (idLevel == 101)
		{
			PreviewLabs.PlayerPrefs.SetInt("hiscore101", hiscoreC);
		}
		if (idLevel == 102)
		{
			PreviewLabs.PlayerPrefs.SetInt("hiscore102", hiscoreC);
		}
		if (idLevel == 103)
		{
			PreviewLabs.PlayerPrefs.SetInt("hiscore103", hiscoreC);
		}
		if (idLevel == 104)
		{
			PreviewLabs.PlayerPrefs.SetInt("hiscore104", hiscoreC);
		}
		if (idLevel == 105)
		{
			PreviewLabs.PlayerPrefs.SetInt("hiscore105", hiscoreC);
		}
		if (idLevel == 106)
		{
			PreviewLabs.PlayerPrefs.SetInt("hiscore106", hiscoreC);
		}
		if (idLevel == 111)
		{
			PreviewLabs.PlayerPrefs.SetInt("hiscore111", hiscoreC);
		}
		if (idLevel == 112)
		{
			PreviewLabs.PlayerPrefs.SetInt("hiscore112", hiscoreC);
		}
		if (idLevel == 113)
		{
			PreviewLabs.PlayerPrefs.SetInt("hiscore113", hiscoreC);
		}
		if (idLevel == 114)
		{
			PreviewLabs.PlayerPrefs.SetInt("hiscore114", hiscoreC);
		}
		if (idLevel == 115)
		{
			PreviewLabs.PlayerPrefs.SetInt("hiscore115", hiscoreC);
		}
		if (idLevel == 116)
		{
			PreviewLabs.PlayerPrefs.SetInt("hiscore116", hiscoreC);
		}
		if (idLevel == 121)
		{
			PreviewLabs.PlayerPrefs.SetInt("hiscore121", hiscoreC);
		}
		if (idLevel == 122)
		{
			PreviewLabs.PlayerPrefs.SetInt("hiscore122", hiscoreC);
		}
		if (idLevel == 123)
		{
			PreviewLabs.PlayerPrefs.SetInt("hiscore123", hiscoreC);
		}
		if (idLevel == 124)
		{
			PreviewLabs.PlayerPrefs.SetInt("hiscore124", hiscoreC);
		}
		if (idLevel == 125)
		{
			PreviewLabs.PlayerPrefs.SetInt("hiscore125", hiscoreC);
		}
		if (idLevel == 126)
		{
			PreviewLabs.PlayerPrefs.SetInt("hiscore126", hiscoreC);
		}
		if (idLevel == 131)
		{
			PreviewLabs.PlayerPrefs.SetInt("hiscore131", hiscoreC);
		}
		if (idLevel == 132)
		{
			PreviewLabs.PlayerPrefs.SetInt("hiscore132", hiscoreC);
		}
		if (idLevel == 133)
		{
			PreviewLabs.PlayerPrefs.SetInt("hiscore133", hiscoreC);
		}
		if (idLevel == 134)
		{
			PreviewLabs.PlayerPrefs.SetInt("hiscore134", hiscoreC);
		}
		if (idLevel == 135)
		{
			PreviewLabs.PlayerPrefs.SetInt("hiscore135", hiscoreC);
		}
		if (idLevel == 136)
		{
			PreviewLabs.PlayerPrefs.SetInt("hiscore136", hiscoreC);
		}
		if (idLevel == 141)
		{
			PreviewLabs.PlayerPrefs.SetInt("hiscore141", hiscoreC);
		}
		if (idLevel == 142)
		{
			PreviewLabs.PlayerPrefs.SetInt("hiscore142", hiscoreC);
		}
		if (idLevel == 143)
		{
			PreviewLabs.PlayerPrefs.SetInt("hiscore143", hiscoreC);
		}
		if (idLevel == 144)
		{
			PreviewLabs.PlayerPrefs.SetInt("hiscore144", hiscoreC);
		}
		if (idLevel == 145)
		{
			PreviewLabs.PlayerPrefs.SetInt("hiscore145", hiscoreC);
		}
		if (idLevel == 146)
		{
			PreviewLabs.PlayerPrefs.SetInt("hiscore146", hiscoreC);
		}
		if (idLevel == 151)
		{
			PreviewLabs.PlayerPrefs.SetInt("hiscore151", hiscoreC);
		}
		if (idLevel == 152)
		{
			PreviewLabs.PlayerPrefs.SetInt("hiscore152", hiscoreC);
		}
		if (idLevel == 153)
		{
			PreviewLabs.PlayerPrefs.SetInt("hiscore153", hiscoreC);
		}
		if (idLevel == 154)
		{
			PreviewLabs.PlayerPrefs.SetInt("hiscore154", hiscoreC);
		}
		if (idLevel == 155)
		{
			PreviewLabs.PlayerPrefs.SetInt("hiscore155", hiscoreC);
		}
		if (idLevel == 156)
		{
			PreviewLabs.PlayerPrefs.SetInt("hiscore156", hiscoreC);
		}
		if (idLevel == 161)
		{
			PreviewLabs.PlayerPrefs.SetInt("hiscore161", hiscoreC);
		}
		if (idLevel == 162)
		{
			PreviewLabs.PlayerPrefs.SetInt("hiscore162", hiscoreC);
		}
		if (idLevel == 163)
		{
			PreviewLabs.PlayerPrefs.SetInt("hiscore163", hiscoreC);
		}
		if (idLevel == 164)
		{
			PreviewLabs.PlayerPrefs.SetInt("hiscore164", hiscoreC);
		}
		if (idLevel == 165)
		{
			PreviewLabs.PlayerPrefs.SetInt("hiscore165", hiscoreC);
		}
		if (idLevel == 166)
		{
			PreviewLabs.PlayerPrefs.SetInt("hiscore166", hiscoreC);
		}
		if (idLevel == 171)
		{
			PreviewLabs.PlayerPrefs.SetInt("hiscore171", hiscoreC);
		}
		if (idLevel == 172)
		{
			PreviewLabs.PlayerPrefs.SetInt("hiscore172", hiscoreC);
		}
		if (idLevel == 173)
		{
			PreviewLabs.PlayerPrefs.SetInt("hiscore173", hiscoreC);
		}
		if (idLevel == 174)
		{
			PreviewLabs.PlayerPrefs.SetInt("hiscore174", hiscoreC);
		}
		if (idLevel == 175)
		{
			PreviewLabs.PlayerPrefs.SetInt("hiscore175", hiscoreC);
		}
		if (idLevel == 176)
		{
			PreviewLabs.PlayerPrefs.SetInt("hiscore176", hiscoreC);
		}
		if (idLevel == 181)
		{
			PreviewLabs.PlayerPrefs.SetInt("hiscore181", hiscoreC);
		}
		if (idLevel == 182)
		{
			PreviewLabs.PlayerPrefs.SetInt("hiscore182", hiscoreC);
		}
		if (idLevel == 183)
		{
			PreviewLabs.PlayerPrefs.SetInt("hiscore183", hiscoreC);
		}
		if (idLevel == 184)
		{
			PreviewLabs.PlayerPrefs.SetInt("hiscore184", hiscoreC);
		}
		if (idLevel == 185)
		{
			PreviewLabs.PlayerPrefs.SetInt("hiscore185", hiscoreC);
		}
		if (idLevel == 186)
		{
			PreviewLabs.PlayerPrefs.SetInt("hiscore186", hiscoreC);
		}
		if (idLevel == 191)
		{
			PreviewLabs.PlayerPrefs.SetInt("hiscore191", hiscoreC);
		}
		if (idLevel == 192)
		{
			PreviewLabs.PlayerPrefs.SetInt("hiscore192", hiscoreC);
		}
		if (idLevel == 193)
		{
			PreviewLabs.PlayerPrefs.SetInt("hiscore193", hiscoreC);
		}
		if (idLevel == 194)
		{
			PreviewLabs.PlayerPrefs.SetInt("hiscore194", hiscoreC);
		}
		if (idLevel == 195)
		{
			PreviewLabs.PlayerPrefs.SetInt("hiscore195", hiscoreC);
		}
		if (idLevel == 196)
		{
			PreviewLabs.PlayerPrefs.SetInt("hiscore196", hiscoreC);
		}
		if (idLevel == 201)
		{
			PreviewLabs.PlayerPrefs.SetInt("hiscore201", hiscoreC);
		}
		if (idLevel == 202)
		{
			PreviewLabs.PlayerPrefs.SetInt("hiscore202", hiscoreC);
		}
		if (idLevel == 203)
		{
			PreviewLabs.PlayerPrefs.SetInt("hiscore203", hiscoreC);
		}
		if (idLevel == 204)
		{
			PreviewLabs.PlayerPrefs.SetInt("hiscore204", hiscoreC);
		}
		if (idLevel == 205)
		{
			PreviewLabs.PlayerPrefs.SetInt("hiscore205", hiscoreC);
		}
		if (idLevel == 206)
		{
			PreviewLabs.PlayerPrefs.SetInt("hiscore206", hiscoreC);
		}
		PreviewLabs.PlayerPrefs.Flush();
	}
}