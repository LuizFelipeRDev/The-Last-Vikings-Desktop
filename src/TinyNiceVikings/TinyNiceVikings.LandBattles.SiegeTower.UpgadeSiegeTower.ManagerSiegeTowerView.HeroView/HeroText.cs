using SEngine.Localization;
using SEngine.Objects;

namespace TinyNiceVikings.LandBattles.SiegeTower.UpgadeSiegeTower.ManagerSiegeTowerView.HeroView;

internal class HeroText
{
	private static RandomizeRepeatLimiter randomizerForIntro;

	private static RandomizeRepeatLimiter randomizerForPurchase;

	private static RandomizeRepeatLimiter randomizerForSubPurchase;

	internal static string GetIntroText(Player player)
	{
		bool flag = false;
		if (randomizerForIntro == null)
		{
			flag = true;
			randomizerForIntro = new RandomizeRepeatLimiter(5, 5);
		}
		string text = Localization.GetText(744);
		int nextIndex = randomizerForIntro.GetNextIndex(Game1.Rnd);
		nextIndex = player.siegetowerstatus.GetHeroQuartersUpgradePurchased();
		switch (nextIndex % 20)
		{
		case 0:
			text = Localization.GetText(848);
			break;
		case 1:
			text = Localization.GetText(849);
			break;
		case 2:
			text = Localization.GetText(850);
			break;
		case 3:
			text = Localization.GetText(851);
			break;
		case 4:
			text = Localization.GetText(852);
			break;
		case 5:
			text = Localization.GetText(853);
			break;
		case 6:
			text = Localization.GetText(854);
			break;
		case 7:
			text = Localization.GetText(855);
			break;
		case 8:
			text = Localization.GetText(856);
			break;
		case 9:
			text = Localization.GetText(857);
			break;
		case 10:
			text = Localization.GetText(858);
			break;
		case 11:
			text = Localization.GetText(859);
			break;
		case 12:
			text = Localization.GetText(860);
			break;
		case 13:
			text = Localization.GetText(861);
			break;
		case 14:
			text = Localization.GetText(862);
			break;
		case 15:
			text = Localization.GetText(863);
			break;
		case 16:
			text = Localization.GetText(864);
			break;
		case 17:
			text = Localization.GetText(865);
			break;
		case 18:
			text = Localization.GetText(866);
			break;
		case 19:
			text = Localization.GetText(867);
			break;
		}
		if (flag)
		{
			text = Localization.GetText(868);
		}
		return text;
	}

	internal static string getPurchasedText(bool WasUpgrade)
	{
		if (randomizerForPurchase == null)
		{
			randomizerForPurchase = new RandomizeRepeatLimiter(5, 5);
			randomizerForSubPurchase = new RandomizeRepeatLimiter(5, 5);
		}
		string text = Localization.GetText(744);
		if (WasUpgrade)
		{
			switch (randomizerForPurchase.GetNextIndex(Game1.Rnd))
			{
			case 0:
				text = Localization.GetText(869);
				break;
			case 1:
				text = Localization.GetText(870);
				break;
			case 2:
				text = Localization.GetText(871);
				break;
			case 3:
				text = Localization.GetText(872);
				break;
			case 4:
				text = Localization.GetText(873);
				break;
			}
		}
		else
		{
			switch (randomizerForSubPurchase.GetNextIndex(Game1.Rnd))
			{
			case 0:
				text = Localization.GetText(874);
				break;
			case 1:
				text = Localization.GetText(875);
				break;
			case 2:
				text = Localization.GetText(876);
				break;
			case 3:
				text = Localization.GetText(877);
				break;
			case 4:
				text = Localization.GetText(878);
				break;
			}
		}
		return text;
	}
}
