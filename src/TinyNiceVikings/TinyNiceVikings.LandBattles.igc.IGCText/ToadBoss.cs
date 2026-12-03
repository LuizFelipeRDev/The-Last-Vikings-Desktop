using System.Collections.Generic;
using SEngine.Localization;

namespace TinyNiceVikings.LandBattles.igc.IGCText;

internal class ToadBoss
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
				texttosay.Add(Localization.GetText(1001));
				texttosay.Add(Localization.GetText(1002));
				break;
			case 1:
				texttosay.Add(Localization.GetText(1003));
				break;
			case 2:
				texttosay.Add(Localization.GetText(1004));
				break;
			case 3:
				texttosay.Add(Localization.GetText(1005));
				break;
			case 4:
				texttosay.Add(Localization.GetText(1006));
				break;
			case 5:
				texttosay.Add(Localization.GetText(1007));
				break;
			case 6:
				texttosay.Add(Localization.GetText(1008));
				break;
			case 7:
				texttosay.Add(Localization.GetText(1009));
				break;
			case 8:
				texttosay.Add(Localization.GetText(1010));
				break;
			case 9:
				texttosay.Add(Localization.GetText(1011));
				break;
			}
		}
		return texttosay.Count > 0;
	}
}
