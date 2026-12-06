using System;
using SEngine;
using TinyNiceVikings.Annalytics.gpgs;

namespace TinyNiceVikings.TimeManager;

internal class DateTimeManager
{
	private TryToGetADate getdatetime;

	public bool IsCurrentlyUsingServerTime;

	private DateTime timenow;

	private long DIfferenceBetweenServerDateTimeAndLocalDateTimeAtTimeOfGet;

	private DateTime UTCAtLastServerDateTimeGet;

	public DateTime TimeOfLastServerGet;

	private bool isQueryingForServerDateTime;

	private DateTime LastServerTimeRecorded;

	public DateTimeManager()
	{
		timenow = DateTime.UtcNow;
		isQueryingForServerDateTime = false;
		LastServerTimeRecorded = default(DateTime);
		IsCurrentlyUsingServerTime = false;
		if (FlagSettings.UseLocalTime_NotServer)
		{
			UseLocalTimeAsServerTime();
		}
	}

	private void UseLocalTimeAsServerTime()
	{
		IsCurrentlyUsingServerTime = true;
		TimeOfLastServerGet = DateTime.UtcNow;
		LastServerTimeRecorded = TimeOfLastServerGet;
		UTCAtLastServerDateTimeGet = DateTime.UtcNow;
		DIfferenceBetweenServerDateTimeAndLocalDateTimeAtTimeOfGet = 0L;
	}

	private void OnDateTimeRetrieved(string _errorStr, DateTime _dateTime)
	{
		if (FlagSettings.UseLocalTime_NotServer)
		{
			UseLocalTimeAsServerTime();
			isQueryingForServerDateTime = false;
			return;
		}
		if (!string.IsNullOrEmpty(_errorStr))
		{
			IsCurrentlyUsingServerTime = false;
		}
		else
		{
			IsCurrentlyUsingServerTime = true;
			TimeOfLastServerGet = _dateTime;
			DIfferenceBetweenServerDateTimeAndLocalDateTimeAtTimeOfGet = TimeOfLastServerGet.Ticks - DateTime.UtcNow.Ticks;
			UTCAtLastServerDateTimeGet = DateTime.UtcNow;
			LastServerTimeRecorded = TimeOfLastServerGet;
		}
		Gpgs_Server.OnDateTimeRetrieved(_errorStr);
		isQueryingForServerDateTime = false;
	}

	public DateTime GetLastServerTime(out bool TimeHasBeenSet)
	{
		TimeHasBeenSet = false;
		if (LastServerTimeRecorded.Ticks != 0)
		{
			TimeHasBeenSet = true;
		}
		return LastServerTimeRecorded;
	}

	public DateTime GetUTCAtLastServerDateTimeGet()
	{
		return UTCAtLastServerDateTimeGet;
	}

	public void SmartForceGetTimeFromServer()
	{
		if (FlagSettings.UseLocalTime_NotServer)
		{
			return;
		}
		DateTime utcNow = DateTime.UtcNow;
		int num = Math.Abs((int)(utcNow - UTCAtLastServerDateTimeGet).TotalHours);
		int num2 = Math.Abs((int)(utcNow - LastServerTimeRecorded).TotalHours);
		Console.WriteLine("[DATETIME] timedifference(H) = " + num);
		if (num > 8 && num2 > 8)
		{
			Console.WriteLine("[DATETIME] SmartForceGetTime Is going to get the time now");
			TryToGetDateTime();
		}
	}

	public DateTime GetDateTimeNow(out bool WasServerTime, bool ForceUpdate = false)
	{
		if (FlagSettings.UseLocalTime_NotServer)
		{
			WasServerTime = true;
			return DateTime.UtcNow;
		}
		WasServerTime = false;
		if (ForceUpdate)
		{
			TryToGetDateTime();
		}
		if (IsCurrentlyUsingServerTime)
		{
			DateTime result = new DateTime(DateTime.UtcNow.Ticks + DIfferenceBetweenServerDateTimeAndLocalDateTimeAtTimeOfGet);
			if (DateTime.UtcNow > UTCAtLastServerDateTimeGet.AddHours(8.0) || DateTime.UtcNow < UTCAtLastServerDateTimeGet)
			{
				IsCurrentlyUsingServerTime = false;
				Console.WriteLine("[DATETIME]: Retrieving time");
				TryToGetDateTime();
				WasServerTime = false;
			}
			else
			{
				WasServerTime = true;
			}
			return result;
		}
		return DateTime.UtcNow;
	}

	private void TryToGetDateTime()
	{
		if (!isQueryingForServerDateTime)
		{
			try
			{
				getdatetime = new TryToGetADate(OnDateTimeRetrieved, Lamda: true);
			}
			catch (Exception ex)
			{
				Console.WriteLine(ex.Message);
				isQueryingForServerDateTime = false;
			}
			isQueryingForServerDateTime = true;
		}
	}

	public void SaveTime(Writer writer)
	{
		writer.WriteLong("t", LastServerTimeRecorded.Ticks);
	}

	public void LoadTime(Reader reader)
	{
		long _out = 0L;
		reader.ReadLong("t", ref _out);
		LastServerTimeRecorded = new DateTime(_out);
	}

	public void SaveTimeDifferences(Writer writer)
	{
		writer.WriteBool("t", IsCurrentlyUsingServerTime);
		writer.WriteLong("t", UTCAtLastServerDateTimeGet.Ticks);
		writer.WriteLong("t", DIfferenceBetweenServerDateTimeAndLocalDateTimeAtTimeOfGet);
	}

	public void LoadTimeDifferences(Reader reader)
	{
		reader.ReadBool("t", ref IsCurrentlyUsingServerTime);
		long _out = 0L;
		reader.ReadLong("t", ref _out);
		UTCAtLastServerDateTimeGet = new DateTime(_out);
		reader.ReadLong("t", ref DIfferenceBetweenServerDateTimeAndLocalDateTimeAtTimeOfGet);
		if (FlagSettings.UseLocalTime_NotServer)
		{
			UseLocalTimeAsServerTime();
		}
	}
}
