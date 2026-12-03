using SEngine.Localization;

namespace TinyNiceVikings.VikingCharacters.VillagePeople.TreasureTrackerGirl;

internal class TreasureTrackerIntroText
{
	internal static string GetIntroText(Player player)
	{
		string result = Localization.GetText(2329);
		if (player.stats.MariaTreasureTaken < 3)
		{
			switch (player.stats.MariaTreasureTaken)
			{
			case 0:
				result = Localization.GetText(2330);
				break;
			case 1:
				result = Localization.GetText(2331);
				break;
			case 2:
				result = Localization.GetText(2332);
				break;
			}
		}
		else
		{
			switch (Game1.Rnd.Next(0, 5))
			{
			case 0:
				result = Localization.GetText(2333);
				break;
			case 1:
				result = Localization.GetText(2334);
				break;
			case 2:
				result = Localization.GetText(2335);
				break;
			case 3:
				result = Localization.GetText(2336);
				break;
			case 4:
				result = Localization.GetText(2337);
				break;
			}
			if (GameFlags.IsValentines)
			{
				switch (Game1.Rnd.Next(0, 3))
				{
				case 0:
					result = "Happy Valentines! me and colo got you something special.";
					break;
				case 1:
					result = "I love Colo, but we wanted to give you something extra special this valentines!";
					break;
				case 2:
					result = "I have Colo to hug, I think you need a new pet! we have special tokens for you for this whole festive period!";
					break;
				}
			}
		}
		return result;
	}

	internal static string GetPostIntroText(Player player)
	{
		string text = Localization.GetText(2338);
		if (player.stats.MariaTreasureTaken < 3)
		{
			switch (player.stats.MariaTreasureTaken)
			{
			case 0:
				text = Localization.GetText(2339);
				break;
			case 1:
				text = Localization.GetText(2340);
				break;
			case 2:
				text = Localization.GetText(2341);
				break;
			}
		}
		else
		{
			switch (Game1.Rnd.Next(0, 5))
			{
			case 0:
				text = Localization.GetText(2342);
				break;
			case 1:
				text = Localization.GetText(2343);
				break;
			case 2:
				text = Localization.GetText(2344);
				break;
			case 3:
				text = Localization.GetText(2345);
				break;
			case 4:
				text = Localization.GetText(2346);
				break;
			}
		}
		return text;
	}
}
