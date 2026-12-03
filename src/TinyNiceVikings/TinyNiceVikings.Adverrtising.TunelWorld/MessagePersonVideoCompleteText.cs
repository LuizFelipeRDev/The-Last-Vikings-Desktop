using SEngine.Localization;
using SEngine.Objects;
using SpringAdvert;

namespace TinyNiceVikings.Adverrtising.TunelWorld;

internal class MessagePersonVideoCompleteText
{
	private static RandomizeRepeatLimiter randomizerForText;

	private static RandomizeRepeatLimiter randomizerForErrorText;

	internal static string GetMessagePersonVideoComplete()
	{
		if (randomizerForText == null)
		{
			randomizerForText = new RandomizeRepeatLimiter(10, 10);
			randomizerForErrorText = new RandomizeRepeatLimiter(5, 5);
		}
		if (AdvertManager.GetAdvertResult() == AdvertResult.CompletedSuccessfully)
		{
			string text = Localization.GetText(8);
			switch (randomizerForText.GetNextIndex(Game1.Rnd))
			{
			case 0:
				text = Localization.GetText(9);
				break;
			case 1:
				text = Localization.GetText(10);
				break;
			case 2:
				text = Localization.GetText(11);
				break;
			case 3:
				text = Localization.GetText(12);
				break;
			case 4:
				text = Localization.GetText(13);
				break;
			case 5:
				text = Localization.GetText(14);
				break;
			case 6:
				text = Localization.GetText(15);
				break;
			case 7:
				text = Localization.GetText(16);
				break;
			case 8:
				text = Localization.GetText(17);
				break;
			}
			return text;
		}
		string text2 = Localization.GetText(18);
		switch (randomizerForErrorText.GetNextIndex(Game1.Rnd))
		{
		case 0:
			text2 = Localization.GetText(19);
			break;
		case 1:
			text2 = Localization.GetText(20);
			break;
		case 2:
			text2 = Localization.GetText(21);
			break;
		case 3:
			text2 = Localization.GetText(22);
			break;
		case 4:
			text2 = Localization.GetText(23);
			break;
		}
		return text2;
	}
}
