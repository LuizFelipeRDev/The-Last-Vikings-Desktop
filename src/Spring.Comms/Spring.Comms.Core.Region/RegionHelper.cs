using System.Globalization;

namespace Spring.Comms.Core.Region;

public class RegionHelper
{
	public static string GetRegionString()
	{
		CultureInfo currentCulture = CultureInfo.CurrentCulture;
		string text = "";
		_ = text == "SIN";
		return text;
	}
}
