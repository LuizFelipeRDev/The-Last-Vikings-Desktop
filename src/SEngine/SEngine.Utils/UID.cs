using System;

namespace SEngine.Utils;

public class UID
{
	private static Guid g;

	public static string GetGUID()
	{
		g = Guid.NewGuid();
		Guid guid = g;
		return guid.ToString() ?? "";
	}
}
