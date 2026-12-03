using SEngine.Localization;
using SEngine.Objects;

namespace TinyNiceVikings.TownMenu.Dailies.InternetMessage;

internal class NoInternetText
{
	private static RandomizeRepeatLimiter randomizerForDeathText;

	internal static string GetNoInternetTextGetter()
	{
		if (randomizerForDeathText == null)
		{
			randomizerForDeathText = new RandomizeRepeatLimiter(5, 5);
		}
		int nextIndex = randomizerForDeathText.GetNextIndex(Game1.Rnd);
		string text = Localization.GetText(2142);
		switch (nextIndex)
		{
		case 0:
			text = Localization.GetText(2143);
			break;
		case 1:
			text = Localization.GetText(2144);
			break;
		case 2:
			text = Localization.GetText(2145);
			break;
		case 3:
			text = Localization.GetText(2146);
			break;
		case 4:
			text = Localization.GetText(2147);
			break;
		}
		return text;
	}
}
