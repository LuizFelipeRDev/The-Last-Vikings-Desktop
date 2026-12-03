using System.Collections.Generic;
using SEngine.Localization;

namespace TinyNiceVikings.LandBattles.igc.IGCText;

internal class AntHillBoss
{
	internal static bool GetCutSceneDialogue(ref List<string> texttosay, Player player)
	{
		texttosay = new List<string>();
		bool flag = true;
		int num = Game1.Rnd.Next(0, 8);
		if (flag)
		{
			switch (num)
			{
			case 0:
				texttosay.Add(Localization.GetText(1191));
				break;
			case 1:
				texttosay.Add(Localization.GetText(1192));
				break;
			case 2:
				texttosay.Add(Localization.GetText(1193));
				break;
			case 3:
				texttosay.Add(Localization.GetText(1194));
				break;
			case 4:
				texttosay.Add(Localization.GetText(1195));
				break;
			case 5:
				texttosay.Add(Localization.GetText(1196));
				break;
			case 6:
				texttosay.Add(Localization.GetText(1197));
				break;
			case 7:
				texttosay.Add(Localization.GetText(1198));
				break;
			}
		}
		if (Game1.Rnd.Next(0, 30) == 0)
		{
			texttosay = new List<string>();
			texttosay.Add(Localization.GetText(1199));
			texttosay.Add(Localization.GetText(1200));
			texttosay.Add(Localization.GetText(1201));
			texttosay.Add(Localization.GetText(1202));
		}
		return texttosay.Count > 0;
	}
}
