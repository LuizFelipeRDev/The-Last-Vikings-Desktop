using System;
using SEngine;

namespace TinyNiceVikings;

internal class Playerbehaviour
{
	private DateTime DayOfLastCheckIn;

	private int TotalUniqueDaysAppLaunchedOn;

	private DateTime TimeOfLastSave;

	private TimeSpan TimePlayed;

	public Playerbehaviour()
	{
		DayOfLastCheckIn = DateTime.UtcNow;
		TimeOfLastSave = DateTime.UtcNow;
		TotalUniqueDaysAppLaunchedOn = 1;
		TimePlayed = default(TimeSpan);
	}

	public string[] GetTotalUniqueDaysAppLaunchedOn()
	{
		return new string[2]
		{
			"TotalDaysLaunched",
			TotalUniqueDaysAppLaunchedOn.ToString() ?? ""
		};
	}

	public string[] GetTimePlayedAsString()
	{
		TimePlayed = new TimeSpan(TimePlayed.Ticks + (DateTime.UtcNow.Ticks - TimeOfLastSave.Ticks));
		TimeOfLastSave = DateTime.UtcNow;
		string text = Math.Floor(TimePlayed.TotalMinutes) + "." + TimePlayed.Seconds;
		return new string[2] { "TimePlayed01", text };
	}

	public void SavePlayerbehaviour(Writer writer)
	{
		writer.WriteLong("l", DayOfLastCheckIn.Ticks);
		writer.WriteInt("l", TotalUniqueDaysAppLaunchedOn);
		TimePlayed = new TimeSpan(TimePlayed.Ticks + (DateTime.UtcNow.Ticks - TimeOfLastSave.Ticks));
		TimeOfLastSave = DateTime.UtcNow;
		writer.WriteLong("l", TimePlayed.Ticks);
	}

	public void LoadPlayerbehaviour(Reader reader)
	{
		long _out = 0L;
		reader.ReadLong("l", ref _out);
		DayOfLastCheckIn = new DateTime(_out);
		reader.ReadInt("l", ref TotalUniqueDaysAppLaunchedOn);
		if (DayOfLastCheckIn.DayOfYear != DateTime.UtcNow.DayOfYear)
		{
			TotalUniqueDaysAppLaunchedOn++;
			DayOfLastCheckIn = DateTime.UtcNow;
		}
		reader.ReadLong("l", ref _out);
		TimePlayed = new TimeSpan(_out);
		TimeOfLastSave = DateTime.UtcNow;
	}
}
