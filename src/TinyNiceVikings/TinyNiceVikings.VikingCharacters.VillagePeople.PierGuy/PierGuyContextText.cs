using SEngine.Localization;
using SEngine.Objects;

namespace TinyNiceVikings.VikingCharacters.VillagePeople.PierGuy;

internal class PierGuyContextText
{
	private static RandomizeRepeatLimiter randomizerForText;

	internal static string GetPlayerText0()
	{
		if (randomizerForText == null)
		{
			randomizerForText = new RandomizeRepeatLimiter(26, 26);
		}
		string result = "";
		switch (randomizerForText.GetNextIndex(Game1.Rnd))
		{
		case 0:
			result = Localization.GetText(2492);
			break;
		case 1:
			result = Localization.GetText(2493);
			break;
		case 2:
			result = Localization.GetText(2494);
			break;
		case 3:
			result = Localization.GetText(2495);
			break;
		case 4:
			result = Localization.GetText(2496);
			break;
		case 5:
			result = Localization.GetText(2497);
			break;
		case 6:
			result = Localization.GetText(2498);
			break;
		case 7:
			result = Localization.GetText(2499);
			break;
		case 8:
			result = Localization.GetText(2500);
			break;
		case 9:
			result = Localization.GetText(2501);
			break;
		case 10:
			result = Localization.GetText(2502);
			break;
		case 11:
			result = Localization.GetText(2503);
			break;
		case 12:
			result = Localization.GetText(2504);
			break;
		case 13:
			result = Localization.GetText(2505);
			break;
		case 14:
			result = Localization.GetText(2506);
			break;
		case 15:
			result = Localization.GetText(2507);
			break;
		case 16:
			result = Localization.GetText(2508);
			break;
		case 17:
			result = Localization.GetText(2509);
			break;
		case 18:
			result = Localization.GetText(2510);
			break;
		case 19:
			result = Localization.GetText(2511);
			break;
		case 20:
			result = Localization.GetText(2512);
			break;
		case 21:
			result = Localization.GetText(2513);
			break;
		case 22:
			result = Localization.GetText(2514);
			break;
		case 23:
			result = Localization.GetText(2515);
			break;
		case 24:
			result = Localization.GetText(2516);
			break;
		case 25:
			result = Localization.GetText(2517);
			break;
		}
		return result;
	}
}
