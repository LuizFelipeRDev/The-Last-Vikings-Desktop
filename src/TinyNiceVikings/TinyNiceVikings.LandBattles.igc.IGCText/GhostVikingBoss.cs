using System.Collections.Generic;
using SEngine.Localization;

namespace TinyNiceVikings.LandBattles.igc.IGCText;

internal class GhostVikingBoss
{
	internal static bool GetCutSceneDialogue(ref List<string> texttosay, Player player)
	{
		texttosay = new List<string>();
		bool flag = true;
		int num = Game1.Rnd.Next(0, 8);
		if (flag)
		{
			switch (num)
			{
			case 0:
				texttosay.Add(Localization.GetText(1116));
				break;
			case 1:
				texttosay.Add(Localization.GetText(1117));
				break;
			case 2:
				texttosay.Add(Localization.GetText(1118));
				break;
			case 3:
				texttosay.Add(Localization.GetText(1119));
				break;
			case 4:
				texttosay.Add(Localization.GetText(1120));
				break;
			case 5:
				texttosay.Add(Localization.GetText(1121));
				break;
			case 6:
				texttosay.Add(Localization.GetText(1122));
				break;
			case 7:
				texttosay.Add(Localization.GetText(1123));
				break;
			default:
				texttosay.Add(Localization.GetText(1124));
				break;
			}
		}
		return texttosay.Count > 0;
	}
}
