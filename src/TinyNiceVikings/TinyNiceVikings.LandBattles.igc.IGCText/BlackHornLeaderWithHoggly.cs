using System.Collections.Generic;
using SEngine.Localization;

namespace TinyNiceVikings.LandBattles.igc.IGCText;

internal class BlackHornLeaderWithHoggly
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
				texttosay.Add(Localization.GetText(1174));
				break;
			case 1:
				texttosay.Add(Localization.GetText(1175));
				break;
			case 2:
				texttosay.Add(Localization.GetText(1176));
				break;
			case 3:
				texttosay.Add(Localization.GetText(1177));
				break;
			default:
				texttosay.Add(Localization.GetText(1178));
				break;
			}
		}
		return texttosay.Count > 0;
	}
}
