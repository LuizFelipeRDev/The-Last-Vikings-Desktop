using System.Collections.Generic;
using SEngine.Localization;

namespace TinyNiceVikings.LandBattles.igc.IGCText;

internal class FirstBoss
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
				texttosay.Add(Localization.GetText(1125));
				break;
			case 1:
				texttosay.Add(Localization.GetText(1126));
				break;
			case 2:
				texttosay.Add(Localization.GetText(1127));
				break;
			case 3:
				texttosay.Add(Localization.GetText(1128));
				break;
			case 4:
				texttosay.Add(Localization.GetText(1129));
				break;
			case 5:
				texttosay.Add(Localization.GetText(1130));
				break;
			case 6:
				texttosay.Add(Localization.GetText(1131));
				break;
			case 7:
				texttosay.Add(Localization.GetText(1132));
				break;
			case 8:
				texttosay.Add(Localization.GetText(1133));
				break;
			case 9:
				texttosay.Add(Localization.GetText(1134));
				break;
			}
		}
		return texttosay.Count > 0;
	}
}
