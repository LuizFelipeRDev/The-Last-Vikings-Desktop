using System.Collections.Generic;
using SEngine.Localization;

namespace TinyNiceVikings.LandBattles.igc.IGCText;

internal class CowWhisperer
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
				texttosay.Add(Localization.GetText(1147));
				break;
			case 1:
				texttosay.Add(Localization.GetText(1148));
				break;
			case 2:
				texttosay.Add(Localization.GetText(1149));
				break;
			case 3:
				texttosay.Add(Localization.GetText(1150));
				break;
			case 4:
				texttosay.Add(Localization.GetText(1151));
				break;
			case 5:
				texttosay.Add(Localization.GetText(1152));
				break;
			case 6:
				texttosay.Add(Localization.GetText(1153));
				break;
			case 7:
				texttosay.Add(Localization.GetText(1154));
				break;
			case 8:
				texttosay.Add(Localization.GetText(1155));
				break;
			case 9:
				texttosay.Add(Localization.GetText(1156));
				break;
			}
		}
		return texttosay.Count > 0;
	}
}
