using System.Collections.Generic;
using SEngine.Localization;

namespace TinyNiceVikings.LandBattles.igc.IGCText;

internal class PlantationOwner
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
				texttosay.Add(Localization.GetText(2750));
				break;
			case 1:
				texttosay.Add(Localization.GetText(2751));
				texttosay.Add(Localization.GetText(2752));
				break;
			case 2:
				texttosay.Add(Localization.GetText(2753));
				break;
			case 3:
				texttosay.Add(Localization.GetText(2754));
				break;
			case 4:
				texttosay.Add(Localization.GetText(2755));
				break;
			}
		}
		return texttosay.Count > 0;
	}
}
