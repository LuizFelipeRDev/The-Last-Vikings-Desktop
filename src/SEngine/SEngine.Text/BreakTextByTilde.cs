using System.Collections.Generic;
using System.Text;

namespace SEngine.Text;

internal class BreakTextByTilde
{
	internal static List<string> getStringBrokeByTilde(string TextToBreak)
	{
		List<string> list = new List<string>();
		StringBuilder stringBuilder = new StringBuilder();
		foreach (char c in TextToBreak)
		{
			if (c == '~')
			{
				string item = stringBuilder.ToString();
				list.Add(item);
			}
			else
			{
				stringBuilder.Append(c);
			}
		}
		if (stringBuilder.Length > 0)
		{
			string item2 = stringBuilder.ToString();
			list.Add(item2);
		}
		return list;
	}
}
