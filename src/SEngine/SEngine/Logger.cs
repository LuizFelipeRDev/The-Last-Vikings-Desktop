using System;
using System.Diagnostics;

namespace SEngine;

public static class Logger
{
	public static void Print(string _s)
	{
		Console.WriteLine(_s);
		System.Diagnostics.Debug.WriteLine(_s);
	}

	public static void Log(string tag, string message)
	{
		Console.WriteLine("[" + tag + "] " + message);
		System.Diagnostics.Debug.WriteLine("[" + tag + "] " + message);
	}
}
