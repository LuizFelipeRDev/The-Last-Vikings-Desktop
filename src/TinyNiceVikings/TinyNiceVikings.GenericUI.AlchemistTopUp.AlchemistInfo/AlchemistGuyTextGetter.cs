using SEngine.Localization;
using SEngine.Objects;

namespace TinyNiceVikings.GenericUI.AlchemistTopUp.AlchemistInfo;

internal class AlchemistGuyTextGetter
{
	private static RandomizeRepeatLimiter randomizerForAlchemistText;

	private static RandomizeRepeatLimiter randomizerForAlchemistTextNotAfford;

	internal static string GetAlchemistSTringForInfo(bool CanAfford)
	{
		string text = Localization.GetText(438);
		if (randomizerForAlchemistText == null)
		{
			randomizerForAlchemistTextNotAfford = new RandomizeRepeatLimiter(5, 5);
			randomizerForAlchemistText = new RandomizeRepeatLimiter(5, 5);
		}
		if (CanAfford)
		{
			switch (randomizerForAlchemistText.GetNextIndex(Game1.Rnd))
			{
			case 1:
				text = Localization.GetText(439);
				break;
			case 2:
				text = Localization.GetText(440);
				break;
			case 3:
				text = Localization.GetText(441);
				break;
			case 4:
				text = Localization.GetText(442);
				break;
			}
		}
		else
		{
			switch (randomizerForAlchemistTextNotAfford.GetNextIndex(Game1.Rnd))
			{
			case 0:
				text = Localization.GetText(443);
				break;
			case 1:
				text = Localization.GetText(444);
				break;
			case 2:
				text = Localization.GetText(445);
				break;
			case 3:
				text = Localization.GetText(446);
				break;
			case 4:
				text = Localization.GetText(447);
				break;
			}
		}
		if (FlagSettings.LetAlchemistGetCHeaperOverTime)
		{
			text += Localization.GetText(448);
		}
		return text;
	}
}
