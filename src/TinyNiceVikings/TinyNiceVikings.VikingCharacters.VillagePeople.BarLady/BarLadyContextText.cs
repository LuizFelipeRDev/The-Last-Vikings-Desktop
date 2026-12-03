using SEngine.Localization;
using SEngine.Objects;

namespace TinyNiceVikings.VikingCharacters.VillagePeople.BarLady;

internal class BarLadyContextText
{
	private static RandomizeRepeatLimiter randomizerForText;

	internal static string GetPlayerText()
	{
		if (randomizerForText == null)
		{
			randomizerForText = new RandomizeRepeatLimiter(1, 1);
		}
		string result = "";
		if (randomizerForText.GetNextIndex(Game1.Rnd) == 0)
		{
			result = Localization.GetText(2611);
		}
		return result;
	}
}
