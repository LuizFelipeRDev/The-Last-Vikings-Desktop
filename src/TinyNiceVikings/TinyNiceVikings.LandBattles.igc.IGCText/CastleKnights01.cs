using System;
using System.Collections.Generic;
using SEngine.Localization;

namespace TinyNiceVikings.LandBattles.igc.IGCText;

internal class CastleKnights01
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
				texttosay.Add(Localization.GetText(1157));
				break;
			case 1:
				texttosay.Add(Localization.GetText(1158));
				break;
			case 2:
				texttosay.Add(Localization.GetText(1159));
				break;
			case 3:
				texttosay.Add(Localization.GetText(1160));
				break;
			case 4:
				texttosay.Add(Localization.GetText(1161));
				break;
			default:
			{
				int hour = DateTime.Now.Hour;
				texttosay.Add(Localization.GetText(1162) + string.Format(Localization.GetText(1163), hour));
				break;
			}
			}
		}
		return texttosay.Count > 0;
	}
}
