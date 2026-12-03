using System.Collections.Generic;
using Microsoft.Xna.Framework;
using TinyNiceVikings.Utility;

namespace TinyNiceVikings.PremiumCurrency.Strings;

internal class SpecialStringUtil
{
	public static List<SpecialString> ConvertNormalStringsToSpecialStrings(string[] strings, Color defaultColor, string alignment)
	{
		List<SpecialString> list = new List<SpecialString>();
		foreach (string formattedString in strings)
		{
			SpecialString item = new SpecialString(formattedString, alignment, defaultColor);
			list.Add(item);
		}
		return list;
	}
}
