using System.Collections.Generic;
using SEngine.Localization;

namespace TinyNiceVikings.LandBattles.igc.IGCText;

internal class NatAndHrimFaxi
{
	internal static bool GetCutSceneDialogue(ref List<string> texttosay, Player player)
	{
		texttosay = new List<string>();
		bool flag = true;
		int num = Game1.Rnd.Next(0, 3);
		if (flag)
		{
			switch (num)
			{
			case 0:
				texttosay.Add(Localization.GetText(1075));
				break;
			case 1:
				texttosay.Add(Localization.GetText(1076));
				break;
			default:
				texttosay.Add(Localization.GetText(1077));
				break;
			}
		}
		if (Game1.Rnd.Next(0, 20) == 0)
		{
			texttosay = new List<string>();
			texttosay.Add(Localization.GetText(1078));
		}
		return texttosay.Count > 0;
	}
}
