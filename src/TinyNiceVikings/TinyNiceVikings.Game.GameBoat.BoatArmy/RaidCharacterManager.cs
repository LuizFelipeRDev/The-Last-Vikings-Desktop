using System.Collections.Generic;
using PixelCharacter;

namespace TinyNiceVikings.Game.GameBoat.BoatArmy;

internal static class RaidCharacterManager
{
	internal static int RecruitGachaCount = 0;

	internal static int ArmyUnitsAtStartOfBattle = 0;

	internal static int ArmyUnitsAlive = 0;

	internal static int VikingHeroesInLandBattle = 0;

	internal static int EntrieLandBattleArmySizeForPlayer_RunningCount;

	public static List<Character> RaidCharacters = new List<Character>();

	internal static List<int> LivingGuys_IndexFromArray;

	internal static void ResetAtStartOfRaid()
	{
		RecruitGachaCount = 0;
		ArmyUnitsAtStartOfBattle = 0;
		ArmyUnitsAlive = 0;
	}
}
