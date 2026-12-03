using SEngine.Localization;
using SEngine.Objects;

namespace TinyNiceVikings.TownMenu.NewBoatReveal;

internal class BoatManText
{
	private static RandomizeRepeatLimiter randomizerForNewBoatText;

	private static RandomizeRepeatLimiter randomizerForLastSeatBuilt;

	private static RandomizeRepeatLimiter randomizerForNewSeatText;

	internal static string GetTextForBoatBuilder(bool IsNewBoat, bool IsLastSeat, Player player)
	{
		if (randomizerForNewSeatText == null)
		{
			randomizerForNewBoatText = new RandomizeRepeatLimiter(12, 12);
			randomizerForLastSeatBuilt = new RandomizeRepeatLimiter(10, 10);
			randomizerForNewSeatText = new RandomizeRepeatLimiter(10, 10);
		}
		string text = Localization.GetText(1833);
		if (IsNewBoat)
		{
			switch (randomizerForNewBoatText.GetNextIndex(Game1.Rnd))
			{
			case 0:
				text = Localization.GetText(1834);
				break;
			case 1:
				text = Localization.GetText(1835);
				break;
			case 2:
				text = Localization.GetText(1836);
				break;
			case 3:
				text = Localization.GetText(1837);
				break;
			case 4:
				text = Localization.GetText(1838);
				break;
			case 5:
				text = Localization.GetText(1839);
				break;
			case 6:
				text = Localization.GetText(1840);
				break;
			case 7:
				text = Localization.GetText(1841);
				break;
			case 8:
				text = Localization.GetText(1842);
				break;
			case 9:
				text = Localization.GetText(1843);
				break;
			case 10:
				text = Localization.GetText(1844);
				break;
			case 11:
				text = Localization.GetText(1845);
				break;
			}
			if (player.boatdatamanager.playerboatdata[2].SeatsBuilt == 0)
			{
				text = Localization.GetText(1846);
			}
		}
		else if (IsLastSeat)
		{
			switch (randomizerForLastSeatBuilt.GetNextIndex(Game1.Rnd))
			{
			case 0:
				text = Localization.GetText(1847);
				break;
			case 1:
				text = Localization.GetText(1848);
				break;
			case 2:
				text = Localization.GetText(1849);
				break;
			case 3:
				text = Localization.GetText(1850);
				break;
			case 4:
				text = Localization.GetText(1851);
				break;
			case 5:
				text = Localization.GetText(1852);
				break;
			case 6:
				text = Localization.GetText(1853);
				break;
			case 7:
				text = Localization.GetText(1854);
				break;
			case 8:
				text = Localization.GetText(1855);
				break;
			case 9:
				text = Localization.GetText(1856);
				break;
			}
			if (player.stats.TotalRaidsAttempted == 1)
			{
				text = Localization.GetText(1857);
			}
		}
		else
		{
			switch (randomizerForNewSeatText.GetNextIndex(Game1.Rnd))
			{
			case 0:
				text = Localization.GetText(1858);
				break;
			case 1:
				text = Localization.GetText(1859);
				break;
			case 2:
				text = Localization.GetText(1860);
				break;
			case 3:
				text = Localization.GetText(1861);
				break;
			case 4:
				text = Localization.GetText(1862);
				break;
			case 5:
				text = Localization.GetText(1863);
				break;
			case 6:
				text = Localization.GetText(1864);
				break;
			case 7:
				text = Localization.GetText(1865);
				break;
			case 8:
				text = Localization.GetText(1866);
				break;
			case 9:
				text = Localization.GetText(1867);
				break;
			}
		}
		return text;
	}
}
