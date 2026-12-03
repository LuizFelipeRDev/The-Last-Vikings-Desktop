using System;
using System.Globalization;

namespace SEngine;

public static class TimeUtils
{
	public static string GetDifferenceInTimeAsString_TwoPrimeDigitOnly(DateTime End_Time, DateTime TimeNow)
	{
		try
		{
			TimeSpan timeSpan = End_Time.Subtract(TimeNow);
			if (timeSpan.Days >= 1)
			{
				return timeSpan.Days + "d " + timeSpan.Hours;
			}
			if (timeSpan.Hours >= 1)
			{
				return timeSpan.Hours + "h " + timeSpan.Minutes;
			}
			return GetDifferenceInTimeAsString(End_Time, TimeNow);
		}
		catch
		{
			return "xx";
		}
	}

	public static DateTime AddToDateTime(DateTime Source, int Days, int Hours, int minutes = 0, int Seconds = 0)
	{
		TimeSpan timeSpan = new TimeSpan(Source.Ticks);
		TimeSpan timeSpan2 = new TimeSpan(Days, Hours, minutes, Seconds);
		return new DateTime(timeSpan.Ticks + timeSpan2.Ticks);
	}

	public static string GetTimeAsString(DateTime TimeToConvert, string _format = "hh\\:mm\\:ss", bool AutoTrim = true)
	{
		try
		{
			TimeSpan timeSpan = TimeSpan.FromTicks(TimeToConvert.Ticks);
			bool flag = false;
			if (AutoTrim)
			{
				if (timeSpan.Days > 10)
				{
					_format = "dd\\:hh\\:mm\\:ss";
				}
				else if (timeSpan.Days > 0)
				{
					_format = "d\\:hh\\:mm\\:ss";
				}
				else if (timeSpan.Hours > 10)
				{
					_format = "hh\\:mm\\:ss";
				}
				else if (timeSpan.Hours > 0)
				{
					_format = "h\\:mm\\:ss";
				}
				else if (timeSpan.Minutes > 10)
				{
					_format = "mm\\:ss";
				}
				else if (timeSpan.Minutes > 0)
				{
					_format = "m\\:ss";
				}
				else if (timeSpan.Seconds > 9)
				{
					_format = "ss";
				}
				else
				{
					_format = "ss";
					flag = true;
				}
			}
			string text = timeSpan.ToString(_format, CultureInfo.InvariantCulture);
			if (flag && text[0] == '0' && text.Length == 2)
			{
				text = text[text.Length - 1].ToString() ?? "";
			}
			return text;
		}
		catch
		{
			return "?:??:??";
		}
	}

	public static string GetDifferenceInTimeAsString(DateTime End_Time, DateTime TimeNow, string _format = "hh\\:mm\\:ss", bool AutoTrim = true)
	{
		try
		{
			TimeSpan timeSpan = End_Time.Subtract(TimeNow);
			bool flag = false;
			if (AutoTrim)
			{
				if (timeSpan.Days > 10)
				{
					_format = "dd\\:hh\\:mm\\:ss";
				}
				else if (timeSpan.Days > 0)
				{
					_format = "d\\:hh\\:mm\\:ss";
				}
				else if (timeSpan.Hours > 10)
				{
					_format = "hh\\:mm\\:ss";
				}
				else if (timeSpan.Hours > 0)
				{
					_format = "h\\:mm\\:ss";
				}
				else if (timeSpan.Minutes > 10)
				{
					_format = "mm\\:ss";
				}
				else if (timeSpan.Minutes > 0)
				{
					_format = "m\\:ss";
				}
				else if (timeSpan.Seconds > 9)
				{
					_format = "ss";
				}
				else
				{
					_format = "ss";
					flag = true;
				}
			}
			string text = timeSpan.ToString(_format, CultureInfo.InvariantCulture);
			if (flag && text[0] == '0' && text.Length == 2)
			{
				text = text[text.Length - 1].ToString() ?? "";
			}
			return text;
		}
		catch
		{
			return "?:??:??";
		}
	}
}
