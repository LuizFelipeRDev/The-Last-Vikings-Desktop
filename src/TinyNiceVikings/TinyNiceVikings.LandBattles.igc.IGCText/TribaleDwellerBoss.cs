using System.Collections.Generic;
using SEngine.Localization;

namespace TinyNiceVikings.LandBattles.igc.IGCText;

internal class TribaleDwellerBoss
{
	internal static bool GetCutSceneDialogue(ref List<string> texttosay, Player player)
	{
		texttosay = new List<string>();
		bool flag = true;
		int num = Game1.Rnd.Next(0, 6);
		if (flag)
		{
			switch (num)
			{
			case 0:
				texttosay.Add(Localization.GetText(995));
				break;
			case 1:
				texttosay.Add(Localization.GetText(996));
				break;
			case 2:
				texttosay.Add(Localization.GetText(997));
				break;
			case 3:
				texttosay.Add(Localization.GetText(998));
				break;
			case 4:
				texttosay.Add(Localization.GetText(999));
				break;
			default:
				texttosay.Add(Localization.GetText(1000));
				break;
			}
		}
		return texttosay.Count > 0;
	}
}
