using System.Collections.Generic;
using SEngine.Localization;

namespace TinyNiceVikings.LandBattles.igc.IGCText;

internal class Yeti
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
				texttosay.Add(Localization.GetText(965));
				break;
			case 1:
				texttosay.Add(Localization.GetText(966));
				break;
			case 2:
				texttosay.Add(Localization.GetText(967));
				break;
			case 3:
				texttosay.Add(Localization.GetText(968));
				break;
			case 4:
				texttosay.Add(Localization.GetText(969));
				break;
			default:
				texttosay.Add(Localization.GetText(970));
				break;
			}
		}
		if (Game1.Rnd.Next(0, 60) == 0)
		{
			texttosay = new List<string>();
			texttosay.Add(Localization.GetText(971));
			texttosay.Add(Localization.GetText(972));
		}
		return texttosay.Count > 0;
	}
}
