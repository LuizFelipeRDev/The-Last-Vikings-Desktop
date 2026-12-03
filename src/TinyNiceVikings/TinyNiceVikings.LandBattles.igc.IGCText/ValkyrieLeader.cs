using System;
using System.Collections.Generic;
using SEngine.Localization;

namespace TinyNiceVikings.LandBattles.igc.IGCText;

internal class ValkyrieLeader
{
	internal static bool GetCutSceneDialogue(ref List<string> texttosay, Player player)
	{
		texttosay = new List<string>();
		bool flag = true;
		int num = Game1.Rnd.Next(0, 10);
		if (flag)
		{
			switch (num)
			{
			case 0:
				texttosay.Add(Localization.GetText(976));
				break;
			case 1:
				texttosay.Add(Localization.GetText(977));
				break;
			case 2:
				texttosay.Add(Localization.GetText(978));
				break;
			case 3:
				texttosay.Add(Localization.GetText(979));
				break;
			case 4:
				texttosay.Add(Localization.GetText(980));
				break;
			case 5:
				texttosay.Add(Localization.GetText(981));
				break;
			case 6:
				texttosay.Add(Localization.GetText(982));
				break;
			case 7:
				texttosay.Add(Localization.GetText(983));
				break;
			case 8:
				texttosay.Add(Localization.GetText(984));
				break;
			case 9:
				texttosay.Add(Localization.GetText(985));
				break;
			}
			if (Game1.Rnd.Next(0, 20) == 0)
			{
				texttosay = new List<string>();
				texttosay.Add(Localization.GetText(986));
				texttosay.Add(Localization.GetText(987));
				texttosay.Add(Localization.GetText(988));
			}
			if (DateTime.Now.DayOfYear == 79)
			{
				texttosay = new List<string>();
				texttosay.Add(Localization.GetText(989));
				texttosay.Add(Localization.GetText(990));
				texttosay.Add(Localization.GetText(991));
				texttosay.Add(Localization.GetText(992));
				texttosay.Add(Localization.GetText(993));
				texttosay.Add(Localization.GetText(994));
			}
		}
		return texttosay.Count > 0;
	}
}
