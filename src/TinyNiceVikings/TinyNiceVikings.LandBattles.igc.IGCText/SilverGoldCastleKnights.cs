using System.Collections.Generic;
using SEngine.Localization;

namespace TinyNiceVikings.LandBattles.igc.IGCText;

internal class SilverGoldCastleKnights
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
				texttosay.Add(Localization.GetText(1025));
				break;
			case 1:
				texttosay.Add(Localization.GetText(1026));
				break;
			case 2:
				texttosay.Add(Localization.GetText(1027));
				break;
			case 3:
				texttosay.Add(Localization.GetText(1028));
				break;
			case 4:
				texttosay.Add(Localization.GetText(1029));
				break;
			default:
				texttosay.Add(Localization.GetText(1030));
				break;
			}
		}
		return texttosay.Count > 0;
	}
}
