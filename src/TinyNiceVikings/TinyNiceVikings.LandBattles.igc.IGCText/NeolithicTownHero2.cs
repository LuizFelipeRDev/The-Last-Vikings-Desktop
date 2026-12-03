using System.Collections.Generic;
using SEngine.Localization;

namespace TinyNiceVikings.LandBattles.igc.IGCText;

internal class NeolithicTownHero2
{
	internal static bool GetCutSceneDialogue(ref List<string> texttosay, Player player)
	{
		texttosay = new List<string>();
		bool flag = true;
		int num = Game1.Rnd.Next(0, 5);
		if (flag)
		{
			switch (num)
			{
			case 0:
				texttosay.Add(Localization.GetText(1066));
				break;
			case 1:
				texttosay.Add(Localization.GetText(1067));
				break;
			case 2:
				texttosay.Add(Localization.GetText(1068));
				break;
			case 3:
				texttosay.Add(Localization.GetText(1069));
				break;
			default:
				texttosay.Add(Localization.GetText(1070));
				break;
			}
		}
		return texttosay.Count > 0;
	}
}
