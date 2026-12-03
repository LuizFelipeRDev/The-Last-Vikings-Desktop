using SEngine.Localization;
using SEngine.Objects;

namespace TinyNiceVikings.VikingCharacters.CharacterManager.ShopKeepers.BoatYard;

internal class BoatYardGuyContextText
{
	private static RandomizeRepeatLimiter randomizerForText;

	internal static string GetPlayerText0()
	{
		if (randomizerForText == null)
		{
			randomizerForText = new RandomizeRepeatLimiter(23, 23);
		}
		string result = "";
		switch (randomizerForText.GetNextIndex(Game1.Rnd))
		{
		case 0:
			result = "Hi There! I'd like to browse your shop.";
			break;
		case 1:
			result = "Sell me stuff!";
			break;
		case 2:
			result = "I am feeling nautical, perhaps I can afford something for my boat.";
			break;
		case 3:
			result = "Hello, I'd like to browse your Norse goods, not to be confused with Norse Gods.";
			break;
		case 4:
			result = "I would like to look at your inventory of things that are too expensive for me to buy.";
			break;
		case 5:
			result = "I want to buy things from you! I would rather steal them, but the game doesn't have an option for that";
			break;
		case 6:
			result = "Please sell me things!";
			break;
		case 7:
			result = "I wish my boat was better, perhaps you can sell me something?";
			break;
		case 8:
			result = "I want to browse your wares oh master boat builder of the viking age!";
			break;
		case 9:
			result = "I want to browse your shop, I probably won't buy anything, I just want to make you get out of your seat.";
			break;
		case 10:
			result = "You sell boats, I buy boats, what you got?";
			break;
		case 11:
			result = "If I had a better boat, I'd be able to sail further! can I look in your shop?";
			break;
		case 12:
			result = "Why are you the only boat store in town? I can't shop around for better deals, just you wait until the internet is invented, then you'll have to rethink your business model.";
			break;
		case 13:
			result = "I am ready to invest in a new upgrade for my attack vessel.";
			break;
		case 14:
			result = "I would like to purchase a boat upgrade, for my boat, to use for boating.";
			break;
		case 15:
			result = "Can you sell me something?";
			break;
		case 16:
			result = "Can I look at what you have?";
			break;
		case 17:
			result = "I want to buy stuff from you, because I always need more and more stuff.";
			break;
		case 18:
			result = "can I inspect your inventory?";
			break;
		case 19:
			result = "I would like to consider buying something from you.";
			break;
		case 20:
			result = "can I peek inside your shop?";
			break;
		case 21:
			result = "Can I look at the purchasing system user interface please?";
			break;
		case 22:
			result = "boats! boats! boats! what else do you have?";
			break;
		}
		return result;
	}

	internal static string GetHintText(ref int Index, Player player, ref bool ThisWasLastEntry)
	{
		string text = Localization.GetText(2589);
		if (Index == 1)
		{
			text = Localization.GetText(2590);
		}
		if (Index == 2)
		{
			text = Localization.GetText(2591);
		}
		if (Index == 3)
		{
			text = Localization.GetText(2592);
		}
		if (Index == 4)
		{
			text = Localization.GetText(2593);
		}
		if (Index == 5)
		{
			text = Localization.GetText(2594);
		}
		if (Index > 5)
		{
			ThisWasLastEntry = true;
			text = Localization.GetText(2595);
		}
		Index++;
		return text;
	}
}
