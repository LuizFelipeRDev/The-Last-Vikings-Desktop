using System.Collections.Generic;
using SEngine.Localization;

namespace TinyNiceVikings.LandBattles.igc.IGCText;

internal class Odysseus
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
				texttosay.Add(Localization.GetText(1055));
				break;
			case 1:
				texttosay.Add(Localization.GetText(1056));
				break;
			case 2:
				texttosay.Add(Localization.GetText(1057));
				break;
			case 3:
				texttosay.Add(Localization.GetText(1058));
				break;
			case 4:
				texttosay.Add(Localization.GetText(1059));
				break;
			case 5:
				texttosay.Add(Localization.GetText(1060));
				break;
			case 6:
				texttosay.Add(Localization.GetText(1061));
				break;
			case 7:
				texttosay.Add(Localization.GetText(1062));
				break;
			case 8:
				texttosay.Add(Localization.GetText(1063));
				break;
			case 9:
				texttosay.Add(Localization.GetText(1064));
				texttosay.Add(Localization.GetText(1065));
				break;
			}
		}
		return texttosay.Count > 0;
	}
}
