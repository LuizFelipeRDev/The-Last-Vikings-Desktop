using System;
using System.Globalization;
using AnalyticsWrapper;
using SEngine;

namespace TinyNiceVikings.Annalytics.gpgs;

internal class Gpgs_Server
{
	internal static void OnDateTimeRetrieved(string errormsg)
	{
		string[] array = new string[2] { "ErrorMsg", errormsg };
		string[] array2 = new string[2]
		{
			"DeviceRegion",
			CultureInfo.CurrentCulture.ToString()
		};
		string[] array3 = new string[2]
		{
			"UTCNow",
			DateTime.UtcNow.ToString()
		};
		string[] array4 = new string[2]
		{
			"DeviceCalendar",
			CultureInfo.CurrentCulture.Calendar.ToString()
		};
		string[] array5 = new string[2]
		{
			"LamdaOutputValue",
			TryToGetADate.GetLastLamdaRawStringOutput()
		};
		string eventName = "DateTime_Success";
		if (!string.IsNullOrEmpty(errormsg))
		{
			eventName = "DateTime_Error";
		}
		if (array5[1] == "no_response")
		{
			eventName = "DateTime_NoInternet";
		}
		AnalyticsEventLog.TrackAnaylticsEvent(eventName, array, array2, array3, array4, array5);
	}
}
