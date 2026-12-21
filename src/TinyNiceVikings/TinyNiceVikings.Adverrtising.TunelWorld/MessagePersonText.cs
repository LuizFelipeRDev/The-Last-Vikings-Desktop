using SEngine.Localization;
using SEngine.Objects;
using SpringAdvert;

namespace TinyNiceVikings.Adverrtising.TunelWorld;

internal class MessagePersonText
{
	private static RandomizeRepeatLimiter randomizerForText;

	private static RandomizeRepeatLimiter randomizerForNoAdsText;

	internal static string GetMessagePersonIntroText()
	{
		if (randomizerForText == null)
		{
			randomizerForText = new RandomizeRepeatLimiter(16, 16);
			randomizerForNoAdsText = new RandomizeRepeatLimiter(11, 11);
		}
		if (AdvertManager.ThereAreVideoAdsToShow())
		{
			string text = Localization.GetText(25);
			switch (randomizerForText.GetNextIndex(Game1.Rnd))
			{
			case 0:
				text = Localization.GetText(26);
				break;
			case 1:
				text = Localization.GetText(27);
				break;
			case 2:
				text = Localization.GetText(28);
				break;
			case 3:
				text = Localization.GetText(29);
				break;
			case 4:
				text = Localization.GetText(30);
				break;
			case 5:
				text = Localization.GetText(31);
				break;
			case 6:
				text = Localization.GetText(32);
				break;
			case 7:
				text = Localization.GetText(33);
				break;
			case 8:
				text = Localization.GetText(34);
				break;
			case 9:
				text = Localization.GetText(35);
				break;
			case 10:
				text = Localization.GetText(36);
				break;
			case 11:
				text = Localization.GetText(37);
				break;
			case 12:
				text = Localization.GetText(38);
				break;
			case 13:
				text = Localization.GetText(39);
				break;
			case 14:
				text = Localization.GetText(40);
				break;
			}
			return text;
		}
		string text2 = Localization.GetText(41);
		switch (randomizerForNoAdsText.GetNextIndex(Game1.Rnd))
		{
		case 0:
			text2 = Localization.GetText(42);
			break;
		case 1:
			text2 = Localization.GetText(43);
			break;
		case 2:
			text2 = Localization.GetText(44);
			break;
		case 3:
			text2 = Localization.GetText(45);
			break;
		case 4:
			text2 = Localization.GetText(46);
			break;
		case 5:
			text2 = Localization.GetText(47);
			break;
		case 6:
			text2 = Localization.GetText(48);
			break;
		case 7:
			text2 = Localization.GetText(49);
			break;
		case 8:
			text2 = Localization.GetText(50);
			break;
		case 9:
			text2 = Localization.GetText(51);
			break;
		}
		return text2;
	}

	internal static string GetGoldModeIntroText()
	{
		return "NO ADVERTS IN THIS TIMELINE! SPEND " + TunnelOfTimeDesktopRules.SpinCostInGold + " GOLD AND I WILL SPIN THE TUNNEL OF TIME. EVERY " + TunnelOfTimeDesktopRules.SpinsPerHacksilverBonus + " SPINS EARNS YOU " + TunnelOfTimeDesktopRules.HacksilverBonusSmall + " TO " + TunnelOfTimeDesktopRules.HacksilverBonusLarge + " HACKSILVER. EVERY STAMINA POINT YOU SPEND ON A RAID EARNS ME ONE MORE SPIN, UP TO " + TunnelOfTimeDesktopRules.MaxChargedSpins + "!";
	}

	internal static string GetGoldModeRechargingText()
	{
		return "THE CAVE IS OUT OF SPINS! GO ON AN ADVENTURE AND SPEND SOME STAMINA. EVERY STAMINA POINT YOU SPEND EARNS ONE SPIN, UP TO " + TunnelOfTimeDesktopRules.MaxChargedSpins + ".";
	}
}
