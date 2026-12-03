using SEngine.Objects;

namespace TinyNiceVikings.LandBattles.LandBattleCombat;

internal class NewVikingTextGetter
{
	private static RandomizeRepeatLimiter randomizerForSpawnText;

	internal static string GetnewVikingSpawnedIntroString()
	{
		string result = "!";
		if (randomizerForSpawnText == null)
		{
			randomizerForSpawnText = new RandomizeRepeatLimiter(11, 11);
		}
		switch (randomizerForSpawnText.GetNextIndex(Game1.Rnd))
		{
		case 0:
			result = "  !  ";
			break;
		case 1:
			result = " **#! ";
			break;
		case 2:
			result = "War!";
			break;
		case 3:
			result = " Hi! ";
			break;
		case 4:
			result = " GO! ";
			break;
		case 5:
			result = " Yes ";
			break;
		case 6:
			result = "READY!";
			break;
		case 7:
			result = "  ?  ";
			break;
		case 8:
			result = "  :)  ";
			break;
		case 9:
			result = "  :(  ";
			break;
		case 10:
			result = "  :O(  ";
			break;
		case 11:
			result = "Zerg!";
			break;
		}
		return result;
	}
}
