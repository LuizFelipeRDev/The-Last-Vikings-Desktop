using System.Collections.Generic;
using TinyNiceVikings.Game.World.Data;
using TinyNiceVikings.HeroInfo.HeroSpecials;
using TinyNiceVikings.LandBattles.LandBattleEnvironmentData.LayoutData;

namespace TinyNiceVikings.LandBattles.LandBattleEnvironmentData;

internal class LandBattleLocationManager
{
	internal static TownName LandBattleLocation;

	internal static int CurrentSquadIndex;

	internal static int TotalSquadsInThisStage;

	internal static List<HeroSkillPrimaryType> SquadPrimaryPowers;

	internal static int CurrentStageInLandBattle;

	internal static LandBattleEnvironmentList Currentlandbattledata;

	internal static int TotalSubLevelsInThisStage;

	internal static bool GameIsOver;

	internal static bool PlayerLostGame;

	internal static bool IsFinalSquadInFanalSubLevel;

	internal static void StartNewLandBattleFromStart(TownName townname)
	{
		IsFinalSquadInFanalSubLevel = false;
		GameIsOver = false;
		PlayerLostGame = false;
		LandBattleLocation = townname;
		CurrentStageInLandBattle = -1;
		StartNewZoneInExistingLandbattle();
		IsFinalSquadInFanalSubLevel = false;
	}

	internal static bool SetGameOver()
	{
		if (PlayerLostGame)
		{
			GameIsOver = true;
		}
		else if (IsFinalSquadInFanalSubLevel)
		{
			GameIsOver = true;
		}
		return GameIsOver;
	}

	internal static void StartNewZoneInExistingLandbattle(bool AutomaticallyIncrementCurrentStage = true)
	{
		if (AutomaticallyIncrementCurrentStage)
		{
			CurrentStageInLandBattle++;
		}
		CurrentSquadIndex = 0;
		Currentlandbattledata = LandBattleLayouts.GetThisEnvironment(LandBattleLocation, CurrentStageInLandBattle);
	}

	internal static void SquadJustSpawned_IncrementReadyForNextOne()
	{
		CurrentSquadIndex++;
	}
}
