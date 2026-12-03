using System.Collections.Generic;
using SEngine.Localization;

namespace TinyNiceVikings.LandBattles.igc.IGCText;

internal class SecondTownForestBoss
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
				texttosay.Add(Localization.GetText(1031));
				break;
			case 1:
				texttosay.Add(Localization.GetText(1032));
				break;
			case 2:
				texttosay.Add(Localization.GetText(1033));
				break;
			case 3:
				texttosay.Add(Localization.GetText(1034));
				break;
			case 4:
				texttosay.Add(Localization.GetText(1035));
				break;
			case 5:
				texttosay.Add(Localization.GetText(1036));
				break;
			case 6:
				texttosay.Add(Localization.GetText(1037));
				break;
			case 7:
				texttosay.Add(Localization.GetText(1038));
				break;
			case 8:
				texttosay.Add(Localization.GetText(1039));
				break;
			case 9:
				texttosay.Add(Localization.GetText(1040));
				break;
			}
		}
		return texttosay.Count > 0;
	}
}
