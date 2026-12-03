using System;

namespace SEngine.Time;

public class TimePack
{
	private int SaveVersionNumber;

	private bool TimeWindowPackIsActive;

	private DateTime StartTime;

	private TimePackType timepacktype;

	private bool HasTimeTravelled;

	public DateTime TimeWillEnd;

	private DateTime ServerTimeWhenTimeTravel;

	private DateTime ErrorTimeAtTimeTravel;

	public TimePack(TimePackType _TimePackType)
	{
		SaveVersionNumber = 0;
		timepacktype = _TimePackType;
		ServerTimeWhenTimeTravel = default(DateTime);
		ErrorTimeAtTimeTravel = default(DateTime);
		StartTime = default(DateTime);
		TimeWillEnd = default(DateTime);
	}

	public bool IsTimePackActive(DateTimeManager datetimemanager, out DateTimeError error)
	{
		error = DateTimeError.OK;
		_ = timepacktype;
		if (!TimeWindowPackIsActive)
		{
			return false;
		}
		bool WasServerTime;
		DateTime dateTimeNow = datetimemanager.GetDateTimeNow(out WasServerTime);
		if (WasServerTime)
		{
			if (dateTimeNow < TimeWillEnd)
			{
				return true;
			}
			TimeWindowPackIsActive = false;
			return false;
		}
		DateTime timeOfLastServerGet = datetimemanager.TimeOfLastServerGet;
		timeOfLastServerGet.AddDays(1.0);
		if (dateTimeNow > timeOfLastServerGet)
		{
			error = DateTimeError.OverTwentyFourHoursSinceServerConnect;
			return false;
		}
		if (!datetimemanager.TimeHasBeenGotFromServerAtLeastOnce())
		{
			error = DateTimeError.DateTimeHasNeverBeenRetrievedFromInternet;
			return false;
		}
		if (dateTimeNow > TimeWillEnd)
		{
			return true;
		}
		TimeWindowPackIsActive = false;
		return false;
	}

	public bool TimeIsComplete(DateTimeManager datetimemanager, bool AllowServerTimeOnly)
	{
		if (datetimemanager.GetDateTimeNow(out var WasServerTime) > TimeWillEnd)
		{
			if (AllowServerTimeOnly && !WasServerTime)
			{
				return false;
			}
			return true;
		}
		return false;
	}

	public string GetTImeRemainingAsString(DateTimeManager datetimemanager, bool IncludeSeconds = false)
	{
		string text = "";
		bool WasServerTime;
		if (!IncludeSeconds)
		{
			return TimeUtils.GetDifferenceInTimeAsString_TwoPrimeDigitOnly(TimeWillEnd, datetimemanager.GetDateTimeNow(out WasServerTime));
		}
		return TimeUtils.GetDifferenceInTimeAsString(TimeWillEnd, datetimemanager.GetDateTimeNow(out WasServerTime));
	}

	public string GetRemainingDayTimeLeftAsString(DateTimeManager datetimemanager, bool IncludeSeconds = false)
	{
		string text = "";
		bool WasServerTime;
		if (!IncludeSeconds)
		{
			return TimeUtils.GetDifferenceInTimeAsString_TwoPrimeDigitOnly(StartTime.AddDays(1.0), datetimemanager.GetDateTimeNow(out WasServerTime));
		}
		return TimeUtils.GetDifferenceInTimeAsString(StartTime.AddDays(1.0), datetimemanager.GetDateTimeNow(out WasServerTime));
	}

	public bool SetNewNonExtendableTimeWinow(int MinutesToAddXminusTwo, int SecondsToAddXMinueTwo, DateTimeManager datetimemanager, out DateTimeError error, bool IgnoreServerFlag = false)
	{
		bool WasServerTime;
		DateTime dateTimeNow = datetimemanager.GetDateTimeNow(out WasServerTime);
		if (IgnoreServerFlag || WasServerTime)
		{
			TimeWillEnd = dateTimeNow;
			StartTime = dateTimeNow;
			AddHoursToActivePeriod(MinutesToAddXminusTwo, SecondsToAddXMinueTwo, datetimemanager, out error, IgnoreServerFlag);
		}
		else
		{
			error = DateTimeError.DateTimeHasNeverBeenRetrievedFromInternet;
		}
		return true;
	}

	public bool AddHoursToActivePeriod(int MinutesToAddXminusTwo, int SecondsToAddXMinueTwo, DateTimeManager datetimemanager, out DateTimeError error, bool IgnoreServerFlag = false)
	{
		error = DateTimeError.OK;
		_ = timepacktype;
		bool result = false;
		bool WasServerTime;
		DateTime dateTimeNow = datetimemanager.GetDateTimeNow(out WasServerTime);
		if (WasServerTime && StartTime > dateTimeNow)
		{
			result = true;
			error = DateTimeError.LastRecordedTimeInFuture;
		}
		else
		{
			if (!WasServerTime)
			{
				DateTime timeOfLastServerGet = datetimemanager.TimeOfLastServerGet;
				timeOfLastServerGet.AddDays(1.0);
				if (dateTimeNow > timeOfLastServerGet)
				{
					error = DateTimeError.OverTwentyFourHoursSinceServerConnect;
					result = true;
				}
			}
			if (!datetimemanager.TimeHasBeenGotFromServerAtLeastOnce())
			{
				result = true;
				error = DateTimeError.DateTimeHasNeverBeenRetrievedFromInternet;
			}
			if (IgnoreServerFlag && !WasServerTime)
			{
				error = DateTimeError.OK;
			}
			if (error == DateTimeError.OK)
			{
				if (TimeWillEnd < dateTimeNow)
				{
					TimeWillEnd = dateTimeNow;
				}
				StartTime = dateTimeNow;
				TimeWillEnd = TimeWillEnd.AddMinutes(MinutesToAddXminusTwo * -2);
				TimeWillEnd = TimeWillEnd.AddSeconds(SecondsToAddXMinueTwo * -2);
				TimeWindowPackIsActive = true;
			}
		}
		return result;
	}

	public void GetTimePassedSinceStarting(DateTimeManager datetimemanager, out int Hours, out int Minutes, out int Seconds, out DateTimeError error, bool IgnoreServerFlag = false)
	{
		Hours = 0;
		Minutes = 0;
		Seconds = 0;
		bool WasServerTime;
		DateTime dateTimeNow = datetimemanager.GetDateTimeNow(out WasServerTime);
		if (StartTime < dateTimeNow)
		{
			TimeSpan timeSpan = dateTimeNow.Subtract(StartTime);
			Hours = timeSpan.Hours;
			Minutes = timeSpan.Minutes;
			Seconds = timeSpan.Seconds;
			int days = timeSpan.Days;
			if (days > 0)
			{
				Hours += days * 24;
			}
			error = DateTimeError.OK;
			if (!IgnoreServerFlag && !WasServerTime)
			{
				bool flag = false;
				DateTime timeOfLastServerGet = datetimemanager.TimeOfLastServerGet;
				timeOfLastServerGet.AddDays(1.0);
				if (dateTimeNow > timeOfLastServerGet)
				{
					error = DateTimeError.OverTwentyFourHoursSinceServerConnect;
					flag = true;
					Hours = 0;
					Minutes = 0;
					Seconds = 0;
				}
				else if (!datetimemanager.TimeHasBeenGotFromServerAtLeastOnce())
				{
					error = DateTimeError.DateTimeHasNeverBeenRetrievedFromInternet;
					Hours = 0;
					Minutes = 0;
					Seconds = 0;
				}
			}
		}
		else
		{
			error = DateTimeError.LastRecordedTimeInFuture;
		}
		_ = StartTime.DayOfYear;
		_ = dateTimeNow.DayOfYear;
	}

	public bool HasOneDayPassedForThisPlayer(DateTimeManager datetimemanager, out int DaysPassed, bool WillResetDate = true)
	{
		DaysPassed = 0;
		bool WasServerTime;
		DateTime dateTimeNow = datetimemanager.GetDateTimeNow(out WasServerTime);
		if (WasServerTime)
		{
			if (StartTime.DayOfYear != dateTimeNow.DayOfYear)
			{
				if (StartTime.Year != dateTimeNow.Year)
				{
					int num = dateTimeNow.Year - StartTime.Year;
					if (num > 0)
					{
						DaysPassed = 365 * (num - 1);
						DaysPassed += 365 - StartTime.DayOfYear;
						DaysPassed += dateTimeNow.DayOfYear;
					}
					else
					{
						HasTimeTravelled = true;
					}
				}
				else if (StartTime.DayOfYear < dateTimeNow.DayOfYear)
				{
					DaysPassed = dateTimeNow.DayOfYear - StartTime.DayOfYear;
				}
				else
				{
					HasTimeTravelled = true;
				}
				if (WillResetDate)
				{
					StartTime = dateTimeNow;
				}
			}
			return true;
		}
		return false;
	}

	public void AddHoursToTimePack()
	{
	}

	public void SaveTimePack(Writer writer)
	{
		writer.WriteInt("t", SaveVersionNumber);
		writer.WriteByte("t", (byte)timepacktype);
		writer.WriteBool("t", TimeWindowPackIsActive);
		writer.WriteLong("t", StartTime.Ticks);
		writer.WriteLong("t", TimeWillEnd.Ticks);
		writer.WriteBool("t", HasTimeTravelled);
		writer.WriteLong("t", ServerTimeWhenTimeTravel.Ticks);
		writer.WriteLong("t", ErrorTimeAtTimeTravel.Ticks);
	}

	public void LoadTimePack(Reader reader)
	{
		reader.ReadInt("t", ref SaveVersionNumber);
		byte _out = 0;
		reader.ReadByte("t", ref _out);
		timepacktype = (TimePackType)_out;
		reader.ReadBool("t", ref TimeWindowPackIsActive);
		long _out2 = 0L;
		reader.ReadLong("t", ref _out2);
		StartTime = new DateTime(_out2);
		reader.ReadLong("t", ref _out2);
		TimeWillEnd = new DateTime(_out2);
		reader.ReadBool("t", ref HasTimeTravelled);
		reader.ReadLong("t", ref _out2);
		ServerTimeWhenTimeTravel = new DateTime(_out2);
		reader.ReadLong("t", ref _out2);
		ErrorTimeAtTimeTravel = new DateTime(_out2);
	}
}
