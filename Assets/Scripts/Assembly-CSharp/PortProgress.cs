using PreviewLabs;

public static class PortProgress
{
	private const string GoldFile = "file.es?encrypt=true&password=enMoney";

	private const int StartingGold = 100;

	private static readonly string[] ScoreKeys = new string[121]
	{
		"hiscore10", "hiscore11", "hiscore12", "hiscore13", "hiscore14", "hiscore15", "hiscore16", "hiscore21", "hiscore22", "hiscore23",
		"hiscore24", "hiscore25", "hiscore26", "hiscore31", "hiscore32", "hiscore33", "hiscore34", "hiscore35", "hiscore36", "hiscore41",
		"hiscore42", "hiscore43", "hiscore44", "hiscore45", "hiscore46", "hiscore51", "hiscore52", "hiscore53", "hiscore54", "hiscore55",
		"hiscore56", "hiscore61", "hiscore62", "hiscore63", "hiscore64", "hiscore65", "hiscore66", "hiscore71", "hiscore72", "hiscore73",
		"hiscore74", "hiscore75", "hiscore76", "hiscore81", "hiscore82", "hiscore83", "hiscore84", "hiscore85", "hiscore86", "hiscore91",
		"hiscore92", "hiscore93", "hiscore94", "hiscore95", "hiscore96", "hiscore101", "hiscore102", "hiscore103", "hiscore104", "hiscore105",
		"hiscore106", "hiscore111", "hiscore112", "hiscore113", "hiscore114", "hiscore115", "hiscore116", "hiscore121", "hiscore122", "hiscore123",
		"hiscore124", "hiscore125", "hiscore126", "hiscore131", "hiscore132", "hiscore133", "hiscore134", "hiscore135", "hiscore136", "hiscore141",
		"hiscore142", "hiscore143", "hiscore144", "hiscore145", "hiscore146", "hiscore151", "hiscore152", "hiscore153", "hiscore154", "hiscore155",
		"hiscore156", "hiscore161", "hiscore162", "hiscore163", "hiscore164", "hiscore165", "hiscore166", "hiscore171", "hiscore172", "hiscore173",
		"hiscore174", "hiscore175", "hiscore176", "hiscore181", "hiscore182", "hiscore183", "hiscore184", "hiscore185", "hiscore186", "hiscore191",
		"hiscore192", "hiscore193", "hiscore194", "hiscore195", "hiscore196", "hiscore201", "hiscore202", "hiscore203", "hiscore204", "hiscore205",
		"hiscore206"
	};

	public static int Gold
	{
		get
		{
			return ES2.Exists("file.es?encrypt=true&password=enMoney") ? ES2.Load<int>("file.es?encrypt=true&password=enMoney") : 0;
		}
		set
		{
			ES2.Save(value, "file.es?encrypt=true&password=enMoney");
		}
	}

	public static void AddGold(int amount)
	{
		Gold += amount;
	}

	public static void UnlockAllLevels()
	{
		string[] scoreKeys = ScoreKeys;
		foreach (string key in scoreKeys)
		{
			if (PlayerPrefs.GetInt(key) == 0)
			{
				PlayerPrefs.SetInt(key, 1);
			}
		}
		PlayerPrefs.SetInt("openall", 1);
		PlayerPrefs.Flush();
	}

	public static void LockAllLevels()
	{
		string[] scoreKeys = ScoreKeys;
		foreach (string key in scoreKeys)
		{
			PlayerPrefs.SetInt(key, 0);
		}
		PlayerPrefs.SetInt("openall", 0);
		PlayerPrefs.Flush();
	}

	public static void ResetAll()
	{
		LockAllLevels();
		for (int i = 0; i <= 9; i++)
		{
			PlayerPrefs.SetInt("w" + i, 0);
		}
		PlayerPrefs.SetInt("energy", 0);
		PlayerPrefs.SetInt("money", 0);
		PlayerPrefs.Flush();
		Gold = 100;
	}
}
