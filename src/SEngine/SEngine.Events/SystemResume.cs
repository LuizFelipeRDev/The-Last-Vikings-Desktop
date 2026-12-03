using System;

namespace SEngine.Events;

public class SystemResume
{
	public static bool SystemHasJustResumed = false;

	public static bool SystemHasJustEnteredBackground = false;

	public static DateTime timeenterredBG = DateTime.UtcNow;

	public static void OnSystemResumeFromSuspended()
	{
		Console.WriteLine("[SEngine] OnSystemResumeFromSuspended");
		SystemHasJustResumed = true;
	}

	public static void OnSystemEnterBackground()
	{
		Console.WriteLine("[SEngine] OnSystemEnterBackground");
		timeenterredBG = DateTime.UtcNow;
		SystemHasJustEnteredBackground = true;
	}
}
