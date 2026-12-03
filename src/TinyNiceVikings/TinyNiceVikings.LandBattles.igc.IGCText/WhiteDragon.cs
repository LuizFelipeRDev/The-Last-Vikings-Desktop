using System.Collections.Generic;
using SEngine.Localization;

namespace TinyNiceVikings.LandBattles.igc.IGCText;

internal class WhiteDragon
{
	internal static bool GetCutSceneDialogue(ref List<string> texttosay, Player player)
	{
		texttosay = new List<string>();
		bool flag = true;
		int num = Game1.Rnd.Next(0, 20);
		if (flag)
		{
			switch (num)
			{
			case 0:
				texttosay.Add(Localization.GetText(973));
				break;
			case 1:
				texttosay.Add(Localization.GetText(974));
				break;
			case 2:
				texttosay.Add(Localization.GetText(975));
				break;
			}
		}
		return texttosay.Count > 0;
	}
}
