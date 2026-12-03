using System;

namespace SEngine;

public class GetOS_VersionNumber
{
	public static Vector2Int GetOSVersionNumber()
	{
		Vector2Int vector2Int = new Vector2Int();
		try
		{
			Version version = Environment.OSVersion.Version;
			vector2Int.X = version.Major;
			vector2Int.Y = version.Minor;
		}
		catch (Exception ex)
		{
			Logger.Print("FAILED: " + ex.Message);
		}
		return vector2Int;
	}
}
