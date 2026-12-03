using SEngine.Localization;
using SEngine.Objects;

namespace TinyNiceVikings.LandBattles.SiegeTower.UpgadeSiegeTower.ManagerSiegeTowerView.TrainingView;

internal class TrainingViewTextGetter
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
			text = Localization.GetText(745);
			break;
		case 1:
			text = Localization.GetText(746);
			break;
		case 2:
			text = Localization.GetText(747);
			break;
		case 3:
			text = Localization.GetText(748);
			break;
		case 4:
			text = Localization.GetText(749);
			break;
		case 5:
			text = Localization.GetText(750);
			break;
		case 6:
			text = Localization.GetText(751);
			break;
		case 7:
			text = Localization.GetText(752);
			break;
		case 8:
			text = Localization.GetText(753);
			break;
		case 9:
			text = Localization.GetText(754);
			break;
		}
		if (Game1.Rnd.Next(0, 100) == 0)
		{
			text = Localization.GetText(755);
		}
		if (flag)
		{
			text = Localization.GetText(756);
		}
		return text;
	}

	internal static string getPurchasedText(bool WasUpgrade)
	{
		if (randomizerForPurchase == null)
		{
			randomizerForPurchase = new RandomizeRepeatLimiter(5, 5);
			randomizerForSubPurchase = new RandomizeRepeatLimiter(10, 10);
		}
		string text = Localization.GetText(744);
		if (WasUpgrade)
		{
			switch (randomizerForPurchase.GetNextIndex(Game1.Rnd))
			{
			case 0:
				text = Localization.GetText(757);
				break;
			case 1:
				text = Localization.GetText(758);
				break;
			case 2:
				text = Localization.GetText(759);
				break;
			case 3:
				text = Localization.GetText(760);
				break;
			case 4:
				text = Localization.GetText(761);
				break;
			}
		}
		else
		{
			switch (randomizerForSubPurchase.GetNextIndex(Game1.Rnd))
			{
			case 0:
				text = Localization.GetText(762);
				break;
			case 1:
				text = Localization.GetText(763);
				break;
			case 2:
				text = Localization.GetText(764);
				break;
			case 3:
				text = Localization.GetText(765);
				break;
			case 4:
				text = Localization.GetText(766);
				break;
			case 5:
				text = Localization.GetText(767);
				break;
			case 6:
				text = Localization.GetText(768);
				break;
			case 7:
				text = Localization.GetText(769);
				break;
			case 8:
				text = Localization.GetText(770);
				break;
			case 9:
				text = Localization.GetText(771);
				break;
			}
		}
		return text;
	}
}
