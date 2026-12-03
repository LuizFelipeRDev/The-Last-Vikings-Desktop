using SEngine.Localization;
using SEngine.Objects;

namespace TinyNiceVikings.TownMenu.MercenaryGacha.BoatScene;

internal class MercenaryTextData
{
	private static RandomizeRepeatLimiter randomizerForText;

	internal static string GetMainStringForBarryFirstUse(int TextIndex)
	{
		string text = Localization.GetText(2037);
		switch (TextIndex)
		{
		case 1:
			text = Localization.GetText(2038);
			break;
		case 2:
			text = Localization.GetText(2039);
			break;
		case 3:
			text = Localization.GetText(2040);
			break;
		case 4:
			text = Localization.GetText(2041);
			break;
		}
		return text;
	}

	internal static string GetTextForBoatIntro()
	{
		if (randomizerForText == null)
		{
			randomizerForText = new RandomizeRepeatLimiter(20, 20);
		}
		string result = " ";
		switch (randomizerForText.GetNextIndex(Game1.Rnd))
		{
		case 0:
			result = Localization.GetText(2042);
			break;
		case 1:
			result = Localization.GetText(2043);
			break;
		case 2:
			result = Localization.GetText(2044);
			break;
		case 3:
			result = Localization.GetText(2045);
			break;
		case 4:
			result = Localization.GetText(2046);
			break;
		case 5:
			result = Localization.GetText(2047);
			break;
		case 6:
			result = Localization.GetText(2048);
			break;
		case 7:
			result = Localization.GetText(2049);
			break;
		case 8:
			result = Localization.GetText(2050);
			break;
		case 9:
			result = Localization.GetText(2051);
			break;
		case 10:
			result = Localization.GetText(2052);
			break;
		case 11:
			result = Localization.GetText(2053);
			break;
		case 12:
			result = Localization.GetText(2054);
			break;
		case 13:
			result = Localization.GetText(2055);
			break;
		case 14:
			result = Localization.GetText(2056);
			break;
		case 15:
			result = Localization.GetText(2057);
			break;
		case 16:
			result = Localization.GetText(2058);
			break;
		case 17:
			result = Localization.GetText(2059);
			break;
		case 18:
			result = Localization.GetText(2060);
			break;
		case 19:
			result = Localization.GetText(2061);
			break;
		case 20:
			result = Localization.GetText(2062);
			break;
		}
		return result;
	}
}
