using System;
using System.Globalization;

namespace SEngine.Time;

public class DateTimeManager
{
	private TryToGetADate getdatetime;

	public bool IsCurrentlyUsingServerTime;

	private DateTime timenow;

	private long DIfferenceBetweenServerDateTimeAndLocalDateTimeAtTimeOfGet;

	private DateTime UTCAtLastServerDateTimeGet;

	public DateTime TimeOfLastServerGet;

	public bool isQueryingForServerDateTime;

	private DateTime LastServerTimeRecorded;

	public bool TriedToGetDateThisFrame;

	public DateTimeManager()
	{
		IsCurrentlyUsingServerTime = false;
		timenow = DateTime.UtcNow;
		isQueryingForServerDateTime = false;
		LastServerTimeRecorded = default(DateTime);
	}

	public void ForceDataTmeFromSpringserver(DateTime _dateTime)
	{
		IsCurrentlyUsingServerTime = true;
		TimeOfLastServerGet = _dateTime;
		DIfferenceBetweenServerDateTimeAndLocalDateTimeAtTimeOfGet = TimeOfLastServerGet.Ticks - DateTime.UtcNow.Ticks;
		UTCAtLastServerDateTimeGet = DateTime.UtcNow;
		LastServerTimeRecorded = TimeOfLastServerGet;
	}

	private void OnDateTimeRetrieved(string _errorStr, DateTime _dateTime)
	{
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
		isQueryingForServerDateTime = false;
	}

	public void UpdateDateTimeToServerNow()
	{
		TryToGetDateTime();
	}

	public bool TimeHasBeenGotFromServerAtLeastOnce()
	{
		return LastServerTimeRecorded.Ticks != 0;
	}

	public DateTime GetLastServerTime(out bool TimeHasBeenSet)
	{
		TimeHasBeenSet = false;
		if (LastServerTimeRecorded.Ticks != 0L)
		{
			TimeHasBeenSet = true;
		}
		return LastServerTimeRecorded;
	}

	public void SmartForceGetTimeFromServer()
	{
		DateTime utcNow = DateTime.UtcNow;
		TimeSpan timeSpan = utcNow - UTCAtLastServerDateTimeGet;
		Console.WriteLine("[DATETIME] timedifference(H) = " + Math.Abs((int)timeSpan.TotalHours));
		if (timeSpan.TotalHours > 8.0)
		{
			TryToGetDateTime();
		}
	}

	public DateTime GetDateTimeNow(out bool WasServerTime, bool ForceUpdate = false)
	{
		bool flag = false;
		WasServerTime = false;
		if (flag)
		{
			WasServerTime = true;
			return DateTime.UtcNow;
		}
		if (ForceUpdate)
		{
			TryToGetDateTime();
		}
		if (IsCurrentlyUsingServerTime)
		{
			DateTime result = new DateTime(DateTime.UtcNow.Ticks + DIfferenceBetweenServerDateTimeAndLocalDateTimeAtTimeOfGet);
			if (DateTime.UtcNow > UTCAtLastServerDateTimeGet.AddHours(8.0))
			{
				IsCurrentlyUsingServerTime = false;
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
		TriedToGetDateThisFrame = true;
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

	public void MergeDateTimeManagersForMultiplePlayers(DateTimeManager date_timemanager)
	{
		bool TimeHasBeenSet = false;
		DateTime lastServerTime = date_timemanager.GetLastServerTime(out TimeHasBeenSet);
		if (TimeHasBeenSet && lastServerTime > LastServerTimeRecorded)
		{
			LastServerTimeRecorded = lastServerTime;
		}
	}
}
