using System.Collections.Generic;
using SEngine.Localization;

namespace TinyNiceVikings.LandBattles.igc.IGCText;

internal class NeolithicTownHero
{
	internal static bool GetCutSceneDialogue(ref List<string> texttosay, Player player)
	{
		texttosay = new List<string>();
		bool flag = true;
		flag = Game1.Rnd.Next(0, 10) < 2;
		int num = Game1.Rnd.Next(0, 4);
		if (flag)
		{
			switch (num)
			{
			case 0:
				texttosay.Add(Localization.GetText(1071));
				break;
			case 1:
				texttosay.Add(Localization.GetText(1072));
				break;
			case 2:
				texttosay.Add(Localization.GetText(1073));
				break;
			default:
				texttosay.Add(Localization.GetText(1074));
				break;
			}
		}
		return texttosay.Count > 0;
	}
}
