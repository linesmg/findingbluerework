using UnityEngine;

public static class PortSettings
{
	private const string SensKey = "PCPort.MouseSensitivity";

	public const float MinSens = 0.1f;

	public const float MaxSens = 5f;

	private static float? sens;

	private const string MobileUIKey = "PCPort.ShowMobileUI";

	private const string CrosshairKey = "PCPort.ShowCrosshair";

	private const string DiscordKey = "PCPort.DiscordPresence";

	private const string SoundVolumeKey = "PCPort.SoundVolume";

	private const string MusicVolumeKey = "PCPort.MusicVolume";

	private static float? soundVolume;

	private static float? musicVolume;

	public static bool ShowMobileUI
	{
		get
		{
			return PlayerPrefs.GetInt("PCPort.ShowMobileUI", 1) == 1;
		}
		set
		{
			PlayerPrefs.SetInt("PCPort.ShowMobileUI", value ? 1 : 0);
			PlayerPrefs.Save();
		}
	}

	public static bool ShowCrosshair
	{
		get
		{
			return PlayerPrefs.GetInt("PCPort.ShowCrosshair", 0) == 1;
		}
		set
		{
			PlayerPrefs.SetInt("PCPort.ShowCrosshair", value ? 1 : 0);
			PlayerPrefs.Save();
		}
	}

	public static bool DiscordPresence
	{
		get
		{
			return PlayerPrefs.GetInt("PCPort.DiscordPresence", 1) == 1;
		}
		set
		{
			PlayerPrefs.SetInt("PCPort.DiscordPresence", value ? 1 : 0);
			PlayerPrefs.Save();
		}
	}

	public static float MouseSensitivity
	{
		get
		{
			if (!sens.HasValue)
			{
				sens = PlayerPrefs.GetFloat("PCPort.MouseSensitivity", 1f);
			}
			return sens.Value;
		}
		set
		{
			sens = Mathf.Clamp(Mathf.Round(value * 10f) / 10f, 0.1f, 5f);
			PlayerPrefs.SetFloat("PCPort.MouseSensitivity", sens.Value);
			PlayerPrefs.Save();
		}
	}

	public static float SoundVolume
	{
		get
		{
			if (!soundVolume.HasValue)
			{
				soundVolume = PlayerPrefs.GetFloat("PCPort.SoundVolume", 1f);
			}
			return soundVolume.Value;
		}
		set
		{
			soundVolume = Mathf.Clamp01(Mathf.Round(value * 100f) / 100f);
			PlayerPrefs.SetFloat("PCPort.SoundVolume", soundVolume.Value);
			PlayerPrefs.Save();
		}
	}

	public static float MusicVolume
	{
		get
		{
			if (!musicVolume.HasValue)
			{
				musicVolume = PlayerPrefs.GetFloat("PCPort.MusicVolume", 1f);
			}
			return musicVolume.Value;
		}
		set
		{
			musicVolume = Mathf.Clamp01(Mathf.Round(value * 100f) / 100f);
			PlayerPrefs.SetFloat("PCPort.MusicVolume", musicVolume.Value);
			PlayerPrefs.Save();
		}
	}
}