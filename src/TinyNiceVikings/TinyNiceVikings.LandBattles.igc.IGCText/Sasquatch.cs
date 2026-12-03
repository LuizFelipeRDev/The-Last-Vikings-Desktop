using System.Collections.Generic;
using TinyNiceVikings.Deprecated.Localization;

namespace TinyNiceVikings.LandBattles.igc.IGCText;

internal class Sasquatch
{
	internal static bool GetCutSceneDialogue(ref List<string> texttosay, Player player)
	{
		texttosay = new List<string>();
		bool flag = true;
		flag = Game1.Rnd.Next(0, 10) < 2;
		int num = Game1.Rnd.Next(0, 5);
		if (flag)
		{
			switch (num)
			{
			case 0:
				texttosay.Add(Localization.GetText(1041));
				break;
			case 1:
				texttosay.Add(Localization.GetText(1042));
				break;
			case 2:
				texttosay.Add(Localization.GetText(1043));
				break;
			case 3:
				texttosay.Add(Localization.GetText(1044));
				break;
			default:
				texttosay.Add(Localization.GetText(1045));
				break;
			}
		}
		return texttosay.Count > 0;
	}
}
