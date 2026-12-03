using System;
using System.Collections.Generic;
using SEngine.Localization;

namespace TinyNiceVikings.LandBattles.igc.IGCText;

internal class Ben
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
				texttosay.Add(Localization.GetText(1179));
				break;
			case 1:
				texttosay.Add(Localization.GetText(1180));
				break;
			case 2:
				texttosay.Add(Localization.GetText(1181));
				break;
			case 3:
				texttosay.Add(Localization.GetText(1182));
				break;
			default:
				texttosay.Add(Localization.GetText(1183));
				break;
			}
		}
		if (Game1.Rnd.Next(0, 50) == 0)
		{
			texttosay = new List<string>();
			texttosay.Add(Localization.GetText(1184));
		}
		if (DateTime.Now.Day == 18 && DateTime.Now.Month == 12 && DateTime.Now.Year == 2015)
		{
			texttosay = new List<string>();
			texttosay.Add(Localization.GetText(1185));
			texttosay.Add(Localization.GetText(1186));
			texttosay.Add(Localization.GetText(1187));
			texttosay.Add(Localization.GetText(1188));
			texttosay.Add(Localization.GetText(1189));
			texttosay.Add(Localization.GetText(1190));
		}
		return texttosay.Count > 0;
	}
}
