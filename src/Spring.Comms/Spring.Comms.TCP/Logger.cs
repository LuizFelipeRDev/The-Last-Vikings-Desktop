using System;

namespace Spring.Comms.TCP;

public static class Logger
{
	public static void Print(string _s)
	{
	}

	public static void Log(string tag, string message)
	{
		Console.WriteLine("[" + tag + "] " + message);
	}
}
