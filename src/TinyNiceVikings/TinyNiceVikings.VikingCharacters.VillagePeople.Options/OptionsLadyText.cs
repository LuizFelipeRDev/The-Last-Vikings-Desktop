using SEngine.Localization;
using SEngine.Objects;

namespace TinyNiceVikings.VikingCharacters.VillagePeople.Options;

internal class OptionsLadyText
{
	private static RandomizeRepeatLimiter randomizerForText;

	internal static string GetPlayerTextforOptionsLady()
	{
		if (randomizerForText == null)
		{
			randomizerForText = new RandomizeRepeatLimiter(1, 1);
		}
		string result = "";
		if (randomizerForText.GetNextIndex(Game1.Rnd) == 0)
		{
			result = Localization.GetText(2542);
		}
		return result;
	}
}
