using System;
using System.Collections.Generic;
using System.Diagnostics;

namespace AnalyticsWrapper;

public class AnalyticsEventLog
{
	public static void TrackAnaylticsEvent(string eventName, Dictionary<string, string> properties)
	{
		// No analytics backend on the desktop build. Keep the hook so porting
		// another provider later is a one-place change.
		if (properties == null)
		{
			Debug.WriteLine("[analytics] " + eventName);
			return;
		}
		Debug.WriteLine("[analytics] " + eventName + " (" + properties.Count + " props)");
	}

	public static void TrackAnaylticsEvent(string EventName, params string[][] stringdata)
	{
		Dictionary<string, string> dictionary = new Dictionary<string, string>();
		for (int i = 0; i < stringdata.Length; i++)
		{
			dictionary.Add(stringdata[i][0], stringdata[i][1]);
		}
		TrackAnaylticsEvent(EventName, dictionary);
	}

	public static void TrackAnaylticsEvent(string eventName, string itemname, string itemvalue)
	{
		Dictionary<string, string> dictionary = new Dictionary<string, string>();
		dictionary.Add(itemname, itemvalue);
		TrackAnaylticsEvent(eventName, dictionary);
	}

	public static void SetScreenView(object _activity, string _screenname)
	{
		Debug.WriteLine("[analytics] screen: " + _screenname);
	}
}

public class AnalyticsInit
{
	internal static DateTime startTime;

	public static void InitializeAnalyticsWrapper(object _context, object _activity, bool enableANRWatching)
	{
		startTime = DateTime.UtcNow;
		GameFlags.HasBeenInitialized = true;
	}
}
