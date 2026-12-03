using SEngine.Localization;
using SEngine.Objects;

namespace TinyNiceVikings.LandBattles.SiegeTower.UpgadeSiegeTower.ManagerSiegeTowerView.StrategistView;

internal class StartegicText
{
	private static RandomizeRepeatLimiter randomizerForIntro;

	private static RandomizeRepeatLimiter randomizerForPurchase;

	private static RandomizeRepeatLimiter randomizerForSubPurchase;

	internal static string GetIntroText()
	{
		bool flag = false;
		if (randomizerForIntro == null)
		{
			flag = true;
			randomizerForIntro = new RandomizeRepeatLimiter(10, 10);
		}
		string text = Localization.GetText(744);
		switch (randomizerForIntro.GetNextIndex(Game1.Rnd))
		{
		case 0:
			text = Localization.GetText(772);
			break;
		case 1:
			text = Localization.GetText(773);
			break;
		case 2:
			text = Localization.GetText(774);
			break;
		case 3:
			text = Localization.GetText(775);
			break;
		case 4:
			text = Localization.GetText(776);
			break;
		case 5:
			text = Localization.GetText(777);
			break;
		case 6:
			text = Localization.GetText(778);
			break;
		case 7:
			text = Localization.GetText(779);
			break;
		case 8:
			text = Localization.GetText(780);
			break;
		case 9:
			text = Localization.GetText(781);
			break;
		case 10:
			text = Localization.GetText(782);
			break;
		}
		if (flag)
		{
			text = Localization.GetText(783);
		}
		return text;
	}

	internal static string getPurchasedText(bool WasUpgrade, Player player)
	{
		if (randomizerForPurchase == null)
		{
			randomizerForPurchase = new RandomizeRepeatLimiter(6, 6);
			randomizerForSubPurchase = new RandomizeRepeatLimiter(10, 10);
		}
		string result = Localization.GetText(744);
		if (WasUpgrade)
		{
			switch (randomizerForPurchase.GetNextIndex(Game1.Rnd))
			{
			case 0:
				result = Localization.GetText(784);
				break;
			case 1:
				result = Localization.GetText(785);
				break;
			case 2:
				result = Localization.GetText(786);
				break;
			case 3:
				result = Localization.GetText(787);
				break;
			case 4:
				result = Localization.GetText(788);
				break;
			case 5:
				result = Localization.GetText(789);
				break;
			}
		}
		else
		{
			switch (randomizerForSubPurchase.GetNextIndex(Game1.Rnd))
			{
			case 0:
				result = Localization.GetText(790);
				break;
			case 1:
				result = Localization.GetText(791);
				break;
			case 2:
				result = Localization.GetText(792);
				break;
			case 3:
				result = Localization.GetText(793);
				break;
			case 4:
				result = Localization.GetText(794);
				break;
			case 5:
				result = Localization.GetText(795);
				break;
			case 6:
			{
				string arg = Localization.GetText(796);
				if (player.socialData.DisplayNameHasBeenSet)
				{
					arg = player.socialData.GetMainDisplayName();
				}
				result = string.Format(Localization.GetText(797), arg);
				break;
			}
			case 7:
			{
				string text = "";
				if (player.friendslist.friends.Count > 0)
				{
					text = player.friendslist.friends[Game1.Rnd.Next(0, player.friendslist.friends.Count)].CurrentDisplayName;
					result = Localization.GetText(799) + string.Format(Localization.GetText(800), text);
				}
				else
				{
					result = Localization.GetText(801);
				}
				break;
			}
			case 8:
				result = Localization.GetText(801);
				break;
			case 9:
				result = Localization.GetText(802);
				break;
			}
		}
		return result;
	}
}
