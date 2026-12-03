using System.Collections.Generic;
using SEngine.Localization;

namespace TinyNiceVikings.LandBattles.igc.IGCText;

internal class GiantQueenBee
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
				texttosay.Add(Localization.GetText(1109));
				break;
			case 1:
				texttosay.Add(Localization.GetText(1110));
				break;
			case 2:
				texttosay.Add(Localization.GetText(1111));
				break;
			case 3:
				texttosay.Add(Localization.GetText(1112));
				break;
			case 4:
				texttosay.Add(Localization.GetText(1113));
				break;
			default:
				texttosay.Add(Localization.GetText(1114));
				break;
			}
		}
		if (Game1.Rnd.Next(0, 50) == 0)
		{
			texttosay = new List<string>();
			texttosay.Add(Localization.GetText(1115));
		}
		return texttosay.Count > 0;
	}
}
