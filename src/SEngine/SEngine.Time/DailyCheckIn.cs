using System;
using SEngine.Objects;

namespace SEngine.Time;

public class DailyCheckIn
{
	private Longfiscator_V1 dayoflastcheckin;

	private bool Allow24HourGrace;

	private static int VersionNumber;

	public DailyCheckIn(bool _Allow24HourGrace = true)
	{
		Allow24HourGrace = _Allow24HourGrace;
		dayoflastcheckin = new Longfiscator_V1();
	}

	public bool CheckMissedADay(DateTimeManager datetime, out long DaysMissed)
	{
		DaysMissed = 0L;
		bool WasServerTime;
		DateTime dateTimeNow = datetime.GetDateTimeNow(out WasServerTime);
		if (WasServerTime)
		{
			TimeSpan timeSpan = new TimeSpan(dateTimeNow.Ticks);
			if (dayoflastcheckin.GetUnvallidatedValue() < (long)(timeSpan.TotalDays - 1.0))
			{
				DaysMissed = (long)timeSpan.TotalDays - 1 - dayoflastcheckin.GetUnvallidatedValue();
				dayoflastcheckin.ForceSetNewValue((long)(timeSpan.TotalDays - 1.0));
				return true;
			}
		}
		return false;
	}

	public string SimpleGetTimeUntilnewDay(DateTimeManager datetime)
	{
		bool IsReady;
		string timeUntilNextCheckIn = GetTimeUntilNextCheckIn(datetime, out IsReady);
		if (IsReady)
		{
			bool WasServerTime;
			DateTime dateTimeNow = datetime.GetDateTimeNow(out WasServerTime);
			TimeSpan timeSpan = new TimeSpan(dateTimeNow.Ticks);
			DateTime end_Time = new DateTime(new TimeSpan((int)dayoflastcheckin.GetUnvallidatedValue() + 2, 0, 0, 0).Ticks);
			if (end_Time.Ticks > dateTimeNow.Ticks)
			{
				IsReady = false;
				return TimeUtils.GetDifferenceInTimeAsString(end_Time, dateTimeNow);
			}
		}
		return timeUntilNextCheckIn;
	}

	public string GetTimeUntilNextCheckIn(DateTimeManager datetime, out bool IsReady)
	{
		bool WasServerTime;
		DateTime dateTimeNow = datetime.GetDateTimeNow(out WasServerTime);
		DateTime end_Time = new DateTime(new TimeSpan((int)dayoflastcheckin.GetUnvallidatedValue() + 1, 0, 0, 0).Ticks);
		if (end_Time.Ticks > dateTimeNow.Ticks)
		{
			IsReady = false;
			return TimeUtils.GetDifferenceInTimeAsString(end_Time, dateTimeNow);
		}
		IsReady = true;
		return "00:00:00";
	}

	public int GetDayOfThisCheckIn_UseForSeed(DateTimeManager datetime)
	{
		bool WasServerTime;
		return (int)new TimeSpan(datetime.GetDateTimeNow(out WasServerTime).Ticks).TotalDays;
	}

	public bool HasBeenClaimed(DateTimeManager datetime)
	{
		bool WasServerTime;
		DateTime dateTimeNow = datetime.GetDateTimeNow(out WasServerTime);
		TimeSpan timeSpan = new TimeSpan((int)dayoflastcheckin.GetUnvallidatedValue(), 0, 0, 0);
		TimeSpan timeSpan2 = new TimeSpan(dateTimeNow.Ticks);
		if ((long)timeSpan.TotalDays < (long)timeSpan2.TotalDays)
		{
			return false;
		}
		return true;
	}

	public bool TryToCollect(DateTimeManager datetime, bool WillConsume = true, bool ForceConsume = false)
	{
		bool VallidationSucceeded = false;
		long num = dayoflastcheckin.GetvallidateValue(ref VallidationSucceeded);
		bool WasServerTime;
		DateTime dateTimeNow = datetime.GetDateTimeNow(out WasServerTime);
		if (WasServerTime)
		{
			TimeSpan timeSpan = new TimeSpan(dateTimeNow.Ticks);
			if ((long)timeSpan.TotalDays > num)
			{
				if (WillConsume)
				{
					dayoflastcheckin.ForceSetNewValue((long)timeSpan.TotalDays);
				}
				return true;
			}
			return false;
		}
		if (Allow24HourGrace && VallidationSucceeded)
		{
			bool TimeHasBeenSet;
			DateTime lastServerTime = datetime.GetLastServerTime(out TimeHasBeenSet);
			TimeSpan timeSpan2 = new TimeSpan(DateTime.UtcNow.Ticks);
			TimeSpan timeSpan3 = new TimeSpan(lastServerTime.Ticks);
			if (TimeHasBeenSet && (long)timeSpan3.TotalDays == num && (long)timeSpan2.TotalDays == num + 1)
			{
				if (WillConsume)
				{
					dayoflastcheckin.SmartAddValue_MinimumThreshold(QukcAdd: false, 1L, dayoflastcheckin.GetUnvallidatedValue(), dayoflastcheckin.GetUnvallidatedValue() + 2);
				}
				return true;
			}
		}
		if (!VallidationSucceeded || ForceConsume)
		{
			if (WasServerTime)
			{
				dayoflastcheckin.ForceSetNewValue(num);
			}
			else if (ForceConsume)
			{
				dayoflastcheckin.ForceSetNewValue((long)new TimeSpan(DateTime.UtcNow.Ticks).TotalDays);
			}
		}
		return false;
	}

	public void SaveDailyCheckIn(Writer writer)
	{
		writer.WriteInt("x", VersionNumber);
		dayoflastcheckin.SaveObfiscator(writer);
	}

	public DailyCheckIn(Reader reader, bool _Allow24HourGrace = true)
	{
		Allow24HourGrace = _Allow24HourGrace;
		int _out = 0;
		reader.ReadInt("x", ref _out);
		dayoflastcheckin = new Longfiscator_V1(reader);
	}
}
