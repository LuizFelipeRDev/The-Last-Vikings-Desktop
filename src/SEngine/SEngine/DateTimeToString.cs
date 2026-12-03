using System;

namespace SEngine;

public class DateTimeToString
{
	public static string GstDateToString(DateTime datetime, DateTimeDisplay DateTimeDisplayType, out bool Crashed)
	{
		Crashed = false;
		try
		{
			switch (DateTimeDisplayType)
			{
			case DateTimeDisplay.Numeric_6_15_2008:
				return datetime.ToString("d");
			case DateTimeDisplay.Day_Sunday_June_15_2008:
				return datetime.ToString("D");
			case DateTimeDisplay.Day2_Sunday_June_15_2008_hourmin_PM:
				return datetime.ToString("f");
			case DateTimeDisplay.Day2_Sunday_June_15_2008_hourminsec_PM:
				return datetime.ToString("F");
			case DateTimeDisplay.Numeric_PlusTime:
				return datetime.ToString("g");
			case DateTimeDisplay.Numneric_PlusTimeAndSeconds:
				return datetime.ToString("G");
			case DateTimeDisplay.June_15_hour_min_PM:
				return datetime.ToString("m") + " " + datetime.ToString("t");
			}
		}
		catch
		{
			Crashed = true;
		}
		return " ";
	}
}
