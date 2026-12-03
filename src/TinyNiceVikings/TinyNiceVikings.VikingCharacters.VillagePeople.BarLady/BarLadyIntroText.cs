using SEngine.Localization;
using SEngine.Objects;

namespace TinyNiceVikings.VikingCharacters.VillagePeople.BarLady;

internal class BarLadyIntroText
{
	private static RandomizeRepeatLimiter randomizerForText;

	private static RandomizeRepeatLimiter randomizerForClosed;

	internal static string GetClosedShopText()
	{
		if (randomizerForClosed == null)
		{
			randomizerForClosed = new RandomizeRepeatLimiter(5, 5);
		}
		string text = " ";
		return randomizerForClosed.GetNextIndex(Game1.Rnd) switch
		{
			0 => Localization.GetText(2596), 
			1 => Localization.GetText(2597), 
			2 => Localization.GetText(2598), 
			3 => Localization.GetText(2599), 
			_ => Localization.GetText(2600), 
		};
	}

	internal static string GetTextForBarLadyIntro()
	{
		if (randomizerForText == null)
		{
			randomizerForText = new RandomizeRepeatLimiter(10, 10);
		}
		string text = " ";
		text = randomizerForText.GetNextIndex(Game1.Rnd) switch
		{
			0 => Localization.GetText(2601), 
			1 => Localization.GetText(2602), 
			2 => Localization.GetText(2603), 
			3 => Localization.GetText(2604), 
			4 => Localization.GetText(2605), 
			5 => Localization.GetText(2606), 
			6 => Localization.GetText(2607), 
			7 => Localization.GetText(2608), 
			8 => Localization.GetText(2609), 
			_ => Localization.GetText(2610), 
		};
		if (GameFlags.IsValentines)
		{
			switch (Game1.Rnd.Next(0, 5))
			{
			case 0:
				text = "I love pets, pets are better than people right!?";
				break;
			case 1:
				text = "Animals are full of love all the time, they don't even care when it's valentines.";
				break;
			case 2:
				text = "I cook a special meal for my pets on Valentines to show them how much I care.";
				break;
			case 3:
				text = "Doves are apparently romantic, but I think the heart beater is the most romantic animal of all. I hope it isn't extinct in the future.";
				break;
			case 4:
				text = "I feel that the town is alive with good feelings this week. Why not share those feelings with the people you care about, and even those you don't.";
				break;
			}
		}
		return text;
	}
}
