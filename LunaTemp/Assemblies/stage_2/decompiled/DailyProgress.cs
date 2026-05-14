using System;
using UnityEngine;

public static class DailyProgress
{
	private const string KEY_PREFIX = "DAILY_WIN_";

	public static string DateKey(DateTime d)
	{
		return $"{d:yyyyMMdd}";
	}

	public static bool IsWin(DateTime d)
	{
		return PlayerPrefs.GetInt("DAILY_WIN_" + DateKey(d), 0) == 1;
	}

	public static void SetWin(DateTime d, bool win)
	{
		PlayerPrefs.SetInt("DAILY_WIN_" + DateKey(d), win ? 1 : 0);
		PlayerPrefs.Save();
	}
}
