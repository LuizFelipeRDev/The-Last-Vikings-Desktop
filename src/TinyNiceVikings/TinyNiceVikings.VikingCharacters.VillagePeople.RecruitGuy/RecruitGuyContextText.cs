using SEngine.Objects;

namespace TinyNiceVikings.VikingCharacters.VillagePeople.RecruitGuy;

internal class RecruitGuyContextText
{
	private static RandomizeRepeatLimiter randomizerForText;

	internal static string GetPlayerText0()
	{
		if (randomizerForText == null)
		{
			randomizerForText = new RandomizeRepeatLimiter(1, 1);
		}
		string result = "";
		if (randomizerForText.GetNextIndex(Game1.Rnd) == 0)
		{
			result = "Hi There! I'd like to browse your shop.";
		}
		return result;
	}
}
