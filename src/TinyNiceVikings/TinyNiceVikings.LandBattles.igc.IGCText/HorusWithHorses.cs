using System.Collections.Generic;
using SEngine.Localization;

namespace TinyNiceVikings.LandBattles.igc.IGCText;

internal class HorusWithHorses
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
				texttosay.Add(Localization.GetText(1092));
				break;
			case 1:
				texttosay.Add(Localization.GetText(1093));
				break;
			case 2:
				texttosay.Add(Localization.GetText(1094));
				break;
			case 3:
				texttosay.Add(Localization.GetText(1095));
				break;
			case 4:
				texttosay.Add(Localization.GetText(1096));
				break;
			case 5:
				texttosay.Add(Localization.GetText(1097));
				break;
			case 6:
				texttosay.Add(Localization.GetText(1098));
				break;
			case 7:
				texttosay.Add(Localization.GetText(1099));
				break;
			case 8:
				texttosay.Add(Localization.GetText(1100));
				break;
			case 9:
				texttosay.Add(Localization.GetText(1101));
				break;
			default:
				texttosay.Add(Localization.GetText(1102));
				break;
			}
		}
		return texttosay.Count > 0;
	}
}
