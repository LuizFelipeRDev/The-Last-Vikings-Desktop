using SEngine.Localization;
using SEngine.Objects;
using TinyNiceVikings.HeroInfo;

namespace TinyNiceVikings.TownMenu.Recruitment.Heroes.HeroDetailView;

internal class DeadHeroData
{
	private static RandomizeRepeatLimiter randomizerForText;

	internal static string GetDeatHearoString(HEROTYPE herotype)
	{
		if (randomizerForText == null)
		{
			randomizerForText = new RandomizeRepeatLimiter(4, 4);
		}
		string heroTypeToString = HeroNames.GetHeroTypeToString(herotype);
		string result = "";
		switch (randomizerForText.GetNextIndex(Game1.Rnd))
		{
		case 0:
			result = string.Format(Localization.GetText(1573), heroTypeToString);
			break;
		case 1:
			result = string.Format(Localization.GetText(1574), heroTypeToString);
			break;
		case 2:
			result = string.Format(Localization.GetText(1575), heroTypeToString);
			break;
		case 3:
			result = string.Format(Localization.GetText(1576), heroTypeToString);
			break;
		}
		return result;
	}

	internal static string GetUndiscoveredHeroString(HEROTYPE herotype)
	{
		return Localization.GetText(1577);
	}
}
