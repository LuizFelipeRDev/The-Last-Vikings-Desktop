using System.Collections.Generic;
using SEngine.Localization;

namespace TinyNiceVikings.LandBattles.igc.IGCText;

internal class TeepeeVillagers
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
				texttosay.Add(Localization.GetText(1019));
				break;
			case 1:
				texttosay.Add(Localization.GetText(1020));
				break;
			case 2:
				texttosay.Add(Localization.GetText(1021));
				break;
			case 3:
				texttosay.Add(Localization.GetText(1022));
				break;
			default:
				texttosay.Add(Localization.GetText(1023));
				break;
			}
		}
		if (Game1.Rnd.Next(0, 50) == 0)
		{
			texttosay = new List<string>();
			texttosay.Add(Localization.GetText(1024));
		}
		return texttosay.Count > 0;
	}
}
