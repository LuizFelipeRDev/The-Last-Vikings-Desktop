using SEngine.Localization;
using SEngine.Objects;

namespace TinyNiceVikings.Vallhalla.VallhalaCharcters.VideoCheat;

internal class SquirrelGuyText
{
	private static RandomizeRepeatLimiter randomizerForPremiumSpend;

	internal static string GetTextForSquirrelGuyIntro()
	{
		if (randomizerForPremiumSpend == null)
		{
			randomizerForPremiumSpend = new RandomizeRepeatLimiter(10, 10);
		}
		string text = Localization.GetText(2199);
		switch (randomizerForPremiumSpend.GetNextIndex(Game1.Rnd))
		{
		case 0:
			text = Localization.GetText(2210);
			break;
		case 1:
			text = Localization.GetText(2211);
			break;
		case 2:
			text = Localization.GetText(2212);
			break;
		case 3:
			text = Localization.GetText(2213);
			break;
		case 4:
			text = Localization.GetText(2214);
			break;
		case 5:
			text = Localization.GetText(2215);
			break;
		case 6:
			text = Localization.GetText(2216);
			break;
		case 7:
			text = Localization.GetText(2217);
			break;
		case 8:
			text = Localization.GetText(2218);
			break;
		case 9:
			text = Localization.GetText(2219);
			break;
		}
		return text;
	}
}
