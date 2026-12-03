using TinyNiceVikings.Economy;
using TinyNiceVikings.LandBattles.BattleStart;
using TinyNiceVikings.LandBattles.LandBattleEnvironmentData;
using TinyNiceVikings.LandBattles.SpecialAttack.SpecialButton;

namespace TinyNiceVikings.LandBattles.LandBattleTutorials;

internal class LandTutorialChecker
{
	internal static NEWTUTORIALS landbattletutorialtyoe = NEWTUTORIALS.None;

	internal static void RrsetAtBattleStart(Player player)
	{
		BattleButton_Obj.BlockTapper = false;
		if (player.stats.NEWTUTORIALS_Shown[6])
		{
			if (!player.stats.NEWTUTORIALS_Shown[3])
			{
				player.stats.NEWTUTORIALS_Shown[6] = false;
				player.stats.NEWTUTORIALS_Shown[3] = false;
			}
		}
		else
		{
			player.stats.NEWTUTORIALS_Shown[3] = false;
		}
	}

	internal static bool CheckLandTutorial(Player player, bool FirstBarJustCameOn, bool DoNewSquad, bool LastEnemyJustKilled_GameComplete, bool LandBattleJustStarted_ShowingSiegeTower)
	{
		bool result = false;
		if (!FlagSettings.SkipTutorial)
		{
			if (!player.stats.NEWTUTORIALS_Shown[20] || player.stats.LandBattlesWon == 0)
			{
				if (LandBattleJustStarted_ShowingSiegeTower && !player.stats.NEWTUTORIALS_Shown[6])
				{
					landbattletutorialtyoe = NEWTUTORIALS.LandBattle_FirstPlay_GiveBigArmy;
					result = true;
					landBattkleTutorialManager.BattleBarContentsModifierIsActive = true;
					landBattkleTutorialManager.BlockAllButAttackInLandBattleBar = true;
					landBattkleTutorialManager.BlockRunTimer_ForEndlessnessForTutorial = true;
					landBattkleTutorialManager.BlockRowBarScrollingComponentFromScrollingOnToSCreen = true;
					landBattkleTutorialManager.BlockRowBarFromScrolling = true;
					player.stats.NEWTUTORIALS_Shown[6] = true;
				}
				else if (FirstBarJustCameOn && !player.stats.NEWTUTORIALS_Shown[2])
				{
					landbattletutorialtyoe = NEWTUTORIALS.ShownPlayerHowToPlayLandBattle;
					result = true;
					player.stats.NEWTUTORIALS_Shown[2] = true;
				}
				else if (DoNewSquad && !player.stats.NEWTUTORIALS_Shown[3])
				{
					landbattletutorialtyoe = NEWTUTORIALS.LandBattleEnemyArmyAppeared;
					result = true;
					player.stats.NEWTUTORIALS_Shown[3] = true;
				}
				else if (!player.stats.NEWTUTORIALS_Shown[18] && LandBattleLocationManager.CurrentStageInLandBattle == 1)
				{
					landBattkleTutorialManager.BlockAllButAttackInLandBattleBar = false;
					landBattkleTutorialManager.BattleBarContentsModifierIsActive = false;
					player.stats.NEWTUTORIALS_Shown[18] = true;
					landBattkleTutorialManager.BlockRowBarFromScrolling = true;
					player.stats.NEWTUTORIALS_Shown[18] = true;
					landBattkleTutorialManager.BlockRunTimer_ForEndlessnessForTutorial = true;
				}
				else if (!player.stats.NEWTUTORIALS_Shown[19] && AttackButtonManager_Internal.ButtonsJustScrolledOn_UsedForBringingOnValkyrie)
				{
					landBattkleTutorialManager.BlockRowBarFromScrolling = false;
					landbattletutorialtyoe = NEWTUTORIALS.ShownFirstIntroForLandBattleChains;
					result = true;
					landBattkleTutorialManager.BlockSpecialAttackButton = true;
					TutorialForcedItems.SpecialFlagForTutorial_LandBattle_BlockChains = false;
				}
				else if (DoNewSquad && !player.stats.NEWTUTORIALS_Shown[20] && LandBattleLocationManager.CurrentStageInLandBattle == 1)
				{
					landbattletutorialtyoe = NEWTUTORIALS.ForcedPlayerToTapSpecialAttackButton;
					result = true;
					player.stats.NEWTUTORIALS_Shown[20] = true;
				}
				else if (LastEnemyJustKilled_GameComplete && !player.stats.NEWTUTORIALS_Shown[4])
				{
					landbattletutorialtyoe = NEWTUTORIALS.LandBattleFirstBattleIsWon;
					result = true;
					player.stats.NEWTUTORIALS_Shown[4] = true;
				}
			}
			else if (player.stats.LandBattlesWon > 0 && LandBattleJustStarted_ShowingSiegeTower && !player.stats.NEWTUTORIALS_Shown[5])
			{
				landbattletutorialtyoe = NEWTUTORIALS.LandBattleShowSiegeTowerManageInfo;
				result = true;
				player.stats.NEWTUTORIALS_Shown[5] = true;
			}
		}
		return result;
	}
}
