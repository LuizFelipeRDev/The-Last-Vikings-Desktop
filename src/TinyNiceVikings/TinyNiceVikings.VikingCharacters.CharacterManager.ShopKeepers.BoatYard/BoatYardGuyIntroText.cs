using SEngine.Localization;
using SEngine.Objects;

namespace TinyNiceVikings.VikingCharacters.CharacterManager.ShopKeepers.BoatYard;

internal class BoatYardGuyIntroText
{
	private static RandomizeRepeatLimiter randomizerForIntroText;

	internal static string GetClosedShopText()
	{
		return Localization.GetText(2543);
	}

	internal static string GetMainIntroText(Player player)
	{
		string result = "";
		if (randomizerForIntroText == null)
		{
			randomizerForIntroText = new RandomizeRepeatLimiter(20, 20);
		}
		if (player.stats.TotalRaidsAttempted < 10 && randomizerForIntroText.Age.Length > 10)
		{
			randomizerForIntroText = new RandomizeRepeatLimiter(8, 8);
		}
		switch (randomizerForIntroText.GetNextIndex(Game1.Rnd))
		{
		case 0:
			result = Localization.GetText(2544);
			break;
		case 1:
			result = Localization.GetText(2545);
			break;
		case 2:
			result = Localization.GetText(2546);
			break;
		case 3:
			result = Localization.GetText(2547);
			break;
		case 4:
			result = Localization.GetText(2548);
			break;
		case 5:
			result = Localization.GetText(2549);
			break;
		case 6:
			result = Localization.GetText(2550);
			break;
		case 7:
			result = Localization.GetText(2551);
			break;
		case 8:
			result = Localization.GetText(2552);
			break;
		case 9:
			result = Localization.GetText(2553);
			break;
		case 10:
			result = Localization.GetText(2554);
			break;
		case 11:
			result = Localization.GetText(2555);
			break;
		case 12:
			result = Localization.GetText(2556);
			break;
		case 13:
			result = Localization.GetText(2557);
			break;
		case 14:
			result = Localization.GetText(2558);
			break;
		case 15:
			result = Localization.GetText(2559);
			break;
		case 16:
			result = Localization.GetText(2560);
			break;
		case 17:
			result = Localization.GetText(2561);
			break;
		case 18:
			result = Localization.GetText(2562);
			break;
		case 19:
			result = Localization.GetText(2563);
			break;
		}
		if (GameFlags.IsValentines)
		{
			switch (Game1.Rnd.Next(0, 6))
			{
			case 0:
				result = "I have been building boats for as long as I can remember, but I often wish I could find someone who shares my love for boat building! we could make beautiful boats together.";
				break;
			case 1:
				result = "Do you have a special someone? If so why not skip a raid and take them out on a sunset cruise in one of my boats! I like to think that my boats can be used for more than just raiding towns.";
				break;
			case 2:
				result = "I think boats are as beautiful as the most beautiful people in the world. While everyone seems to think I should share my life with another person, I am pretty OK devoting my life to perfecting my boat crafting! Love doesn't always have to be for a person, so long as we feel passion in our lives.";
				break;
			case 3:
				result = "Love is in every boat I make, I want my customers to feel the care and affection I put into each ship I make. Without that passion what would be the point?";
				break;
			case 4:
				result = "The trees seem to have regrown as cherry blossoms, which is great. I will cut some down and make better boats than ever! cherry is a beautiful wood to work with.";
				break;
			case 5:
				result = "I feel like the boats I make represent one of life's many journeys. I quite like taking journeys alone because people can't accept my possibly overbearing love for boat making.";
				break;
			}
		}
		if (player.stats.TotalRaidsAttempted == 1 && player.boatdatamanager.playerboatdata[0].SeatsBuilt == 1)
		{
			result = Localization.GetText(2564);
		}
		if (player.stats.TotalRaidsAttempted == 1 && player.boatdatamanager.playerboatdata[0].SeatsBuilt == 2)
		{
			result = Localization.GetText(2565);
		}
		return result;
	}
}
