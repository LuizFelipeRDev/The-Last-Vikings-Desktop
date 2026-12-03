using SEngine.Localization;
using SEngine.Objects;

namespace TinyNiceVikings.VikingCharacters.VillagePeople.Options;

internal class OptionsLadyIntroText
{
	private static RandomizeRepeatLimiter randomizerForIntroText;

	internal static string GetOptionsLadyIntroText(Player player)
	{
		string result = "";
		if (randomizerForIntroText == null)
		{
			randomizerForIntroText = new RandomizeRepeatLimiter(10, 10);
		}
		switch (randomizerForIntroText.GetNextIndex(Game1.Rnd))
		{
		case 0:
			result = Localization.GetText(2519);
			break;
		case 1:
			result = Localization.GetText(2520);
			break;
		case 2:
			result = Localization.GetText(2521);
			break;
		case 3:
			result = Localization.GetText(2522);
			break;
		case 4:
			result = Localization.GetText(2523);
			break;
		case 5:
			result = Localization.GetText(2524);
			break;
		case 6:
			result = Localization.GetText(2525);
			break;
		case 7:
			result = Localization.GetText(2526);
			break;
		case 8:
			result = Localization.GetText(2527);
			break;
		case 9:
			result = Localization.GetText(2528);
			break;
		case 10:
			result = Localization.GetText(2529);
			break;
		case 11:
			result = Localization.GetText(2530);
			break;
		case 12:
			result = Localization.GetText(2531);
			break;
		case 13:
			result = Localization.GetText(2532);
			break;
		case 14:
			result = Localization.GetText(2533);
			break;
		case 15:
			result = Localization.GetText(2534);
			break;
		case 16:
			result = Localization.GetText(2535);
			break;
		case 17:
			result = Localization.GetText(2536);
			break;
		case 18:
			result = Localization.GetText(2537);
			break;
		case 19:
			result = Localization.GetText(2538);
			break;
		}
		if (player.stats.TotalVideoViews < 1)
		{
			switch (Game1.Rnd.Next(0, 3))
			{
			case 0:
				result = Localization.GetText(2539);
				break;
			case 1:
				result = Localization.GetText(2540);
				break;
			case 2:
				result = Localization.GetText(2541);
				break;
			}
		}
		if (GameFlags.IsValentines)
		{
			switch (Game1.Rnd.Next(0, 5))
			{
			case 0:
				result = "I have wings, but I am not a cupid. If I had arrows, I would use them to crush my enemies rather than spread a message of love.";
				break;
			case 1:
				result = "It's valentines, I wonder if I will get any cards? I don't really care either way.";
				break;
			case 2:
				result = "If people give me gifts for valentines, I tend to destroy them as a symbol of how powerful my emotions are.";
				break;
			case 3:
				result = "Because there are not very many women in this game, I tend to get overloaded with valentines gifts. You would hope that the raids would increase our gender diversity.";
				break;
			case 4:
				result = "Valentines day is almost upon us, being able to fly is a pretty good way of avoiding some of the weird guys that come after me.";
				break;
			}
		}
		return result;
	}
}
