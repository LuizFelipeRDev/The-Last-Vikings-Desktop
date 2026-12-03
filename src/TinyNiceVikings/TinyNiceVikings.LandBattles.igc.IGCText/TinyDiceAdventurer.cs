using System.Collections.Generic;
using SEngine.Localization;

namespace TinyNiceVikings.LandBattles.igc.IGCText;

internal class TinyDiceAdventurer
{
	internal static bool GetCutSceneDialogue(ref List<string> texttosay, Player player)
	{
		texttosay = new List<string>();
		bool flag = true;
		int num = Game1.Rnd.Next(0, 7);
		if (flag)
		{
			switch (num)
			{
			case 0:
				texttosay.Add(Localization.GetText(1012));
				break;
			case 1:
				texttosay.Add(Localization.GetText(1013));
				break;
			case 2:
				texttosay.Add(Localization.GetText(1014));
				break;
			case 3:
				texttosay.Add(Localization.GetText(1015));
				break;
			case 4:
				texttosay.Add(Localization.GetText(1016));
				break;
			case 5:
				texttosay.Add(Localization.GetText(1017));
				break;
			default:
				texttosay.Add(Localization.GetText(1018));
				break;
			}
		}
		return texttosay.Count > 0;
	}
}
