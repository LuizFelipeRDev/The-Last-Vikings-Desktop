namespace TinyNiceVikings.Annalytics.Flurry;

internal class AnalyticsGeneral
{
	internal static string GetBoolToString(bool ThisBool)
	{
		if (ThisBool)
		{
			return "true";
		}
		return "false";
	}
}
