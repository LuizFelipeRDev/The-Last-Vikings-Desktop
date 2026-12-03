using System.Collections.Generic;
using SEngine.Localization;

namespace TinyNiceVikings.LandBattles.igc.IGCText;

internal class MooseBoss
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
				texttosay.Add(Localization.GetText(1079));
				break;
			case 1:
				texttosay.Add(Localization.GetText(1080));
				break;
			case 2:
				texttosay.Add(Localization.GetText(1081));
				break;
			case 3:
				texttosay.Add(Localization.GetText(1082));
				texttosay.Add(Localization.GetText(1083));
				break;
			case 4:
				texttosay.Add(Localization.GetText(1084));
				break;
			default:
				texttosay.Add(Localization.GetText(1085));
				break;
			}
		}
		if (Game1.Rnd.Next(0, 50) == 0)
		{
			texttosay = new List<string>();
			texttosay.Add(Localization.GetText(1086));
		}
		else if (Game1.Rnd.Next(0, 80) == 0)
		{
			texttosay = new List<string>();
			texttosay.Add(Localization.GetText(1087));
		}
		return texttosay.Count > 0;
	}
}
