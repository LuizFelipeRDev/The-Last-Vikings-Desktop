using System.Collections.Generic;
using SEngine.Localization;

namespace TinyNiceVikings.LandBattles.igc.IGCText;

internal class DwarfKnightBoss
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
				texttosay.Add(Localization.GetText(1135));
				break;
			case 1:
				texttosay.Add(Localization.GetText(1136));
				break;
			case 2:
				texttosay.Add(Localization.GetText(1137));
				texttosay.Add(Localization.GetText(1138));
				texttosay.Add(Localization.GetText(1139));
				texttosay.Add(Localization.GetText(1140));
				texttosay.Add(Localization.GetText(1141));
				texttosay.Add(Localization.GetText(1142));
				texttosay.Add(Localization.GetText(1143));
				break;
			case 3:
				texttosay.Add(Localization.GetText(1144));
				break;
			case 4:
				texttosay.Add(Localization.GetText(1145));
				break;
			default:
				texttosay.Add(Localization.GetText(1146));
				break;
			}
		}
		return texttosay.Count > 0;
	}
}
