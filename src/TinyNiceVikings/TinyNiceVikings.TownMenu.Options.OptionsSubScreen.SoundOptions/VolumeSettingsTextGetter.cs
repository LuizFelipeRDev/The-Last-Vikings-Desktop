using SEngine.Localization;
using SEngine.Objects;

namespace TinyNiceVikings.TownMenu.Options.OptionsSubScreen.SoundOptions;

internal class VolumeSettingsTextGetter
{
	private static RandomizeRepeatLimiter randomizerForAliveText;

	internal static string GetVolumeSettings()
	{
		if (randomizerForAliveText == null)
		{
			randomizerForAliveText = new RandomizeRepeatLimiter(10, 10);
		}
		string text = Localization.GetText(1614);
		switch (randomizerForAliveText.GetNextIndex(Game1.Rnd))
		{
		case 0:
			text = Localization.GetText(1615);
			break;
		case 1:
			text = Localization.GetText(1616);
			break;
		case 2:
			text = Localization.GetText(1617);
			break;
		case 3:
			text = Localization.GetText(1618);
			break;
		case 4:
			text = Localization.GetText(1619);
			break;
		case 5:
			text = Localization.GetText(1620);
			break;
		case 6:
			text = Localization.GetText(1621);
			break;
		case 7:
			text = Localization.GetText(1622);
			break;
		case 8:
			text = Localization.GetText(1623);
			break;
		}
		return text;
	}
}
