using System.Collections.Generic;
using SEngine.Localization;

namespace TinyNiceVikings.LandBattles.igc.IGCText;

internal class RedSiegeTowerCommander
{
	internal static bool GetCutSceneDialogue(ref List<string> texttosay, Player player)
	{
		texttosay = new List<string>();
		bool flag = true;
		int num = Game1.Rnd.Next(0, 9);
		if (flag)
		{
			switch (num)
			{
			case 0:
				texttosay.Add(Localization.GetText(1046));
				break;
			case 1:
				texttosay.Add(Localization.GetText(1047));
				break;
			case 2:
				texttosay.Add(Localization.GetText(1048));
				break;
			case 3:
				texttosay.Add(Localization.GetText(1049));
				break;
			case 4:
				texttosay.Add(Localization.GetText(1050));
				break;
			case 5:
				texttosay.Add(Localization.GetText(1051));
				break;
			case 6:
				texttosay.Add(Localization.GetText(1052));
				break;
			case 7:
				texttosay.Add(Localization.GetText(1053));
				break;
			case 8:
				texttosay.Add(Localization.GetText(1054));
				break;
			}
		}
		return texttosay.Count > 0;
	}
}
