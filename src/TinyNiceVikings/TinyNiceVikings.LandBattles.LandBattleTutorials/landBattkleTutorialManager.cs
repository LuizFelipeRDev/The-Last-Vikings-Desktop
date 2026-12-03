using Microsoft.Xna.Framework.Graphics;

namespace TinyNiceVikings.LandBattles.LandBattleTutorials;

internal class landBattkleTutorialManager
{
	internal static bool TutorialActive;

	private DoubleTutorial_FirstOne doubletutorial_firstplay;

	private BattleTutorial battletutorial;

	private BaseTutorial basetutorial;

	internal static bool BattleBarContentsModifierIsActive = false;

	internal static bool BlockAllButAttackInLandBattleBar = false;

	internal static bool BlockRowBarScrollingComponentFromScrollingOnToSCreen = false;

	internal static bool BlockRunTimer_ForEndlessnessForTutorial = false;

	internal static bool BlockFiringProjectiles_AndDoNotStartBattle = false;

	internal static bool BlockRowBarFromScrolling = false;

	internal static bool ShowFlashingManaBar = false;

	internal static bool ShowTapIconHintForSpecialAttackButtons = false;

	internal static bool BlockSpecialAttackButton = false;

	internal static bool SpecialAttackIconWasJustTapped = false;

	internal static bool SpecialFlagForShowingNewTutorialsToOldPlayers = false;

	public landBattkleTutorialManager(Player player)
	{
		TutorialActive = false;
	}

	public void ChecknewTutorial(Player player, bool FirstBarJustCameOn, bool DoNewSquad, bool LastEnemyJustKilled_GameComplete, bool LandBattleJustStarted_ShowingSiegeTower)
	{
		if (!TutorialActive)
		{
			TutorialActive = LandTutorialChecker.CheckLandTutorial(player, FirstBarJustCameOn, DoNewSquad, LastEnemyJustKilled_GameComplete, LandBattleJustStarted_ShowingSiegeTower);
		}
		if (TutorialActive)
		{
			if (LandTutorialChecker.landbattletutorialtyoe == NEWTUTORIALS.LandBattle_FirstPlay_GiveBigArmy)
			{
				basetutorial = new BaseTutorial(player);
			}
			else if (LandTutorialChecker.landbattletutorialtyoe == NEWTUTORIALS.ShownPlayerHowToPlayLandBattle)
			{
				doubletutorial_firstplay = new DoubleTutorial_FirstOne(player);
			}
			else if (LandTutorialChecker.landbattletutorialtyoe == NEWTUTORIALS.LandBattleEnemyArmyAppeared)
			{
				battletutorial = new BattleTutorial(player);
			}
			else if (LandTutorialChecker.landbattletutorialtyoe == NEWTUTORIALS.LandBattleFirstBattleIsWon)
			{
				basetutorial = new BaseTutorial(player);
			}
			else if (LandTutorialChecker.landbattletutorialtyoe == NEWTUTORIALS.LandBattleShowSiegeTowerManageInfo)
			{
				basetutorial = new BaseTutorial(player);
			}
			else if (LandTutorialChecker.landbattletutorialtyoe == NEWTUTORIALS.ShownFirstIntroForLandBattleChains)
			{
				basetutorial = new BaseTutorial(player);
			}
			else if (LandTutorialChecker.landbattletutorialtyoe == NEWTUTORIALS.ForcedPlayerToTapSpecialAttackButton)
			{
				basetutorial = new BaseTutorial(player);
			}
		}
	}

	public void UpdatelandBattkleTutorialManager(ref float DeltaTime, Player player)
	{
		if (!TutorialActive)
		{
			return;
		}
		if (LandTutorialChecker.landbattletutorialtyoe == NEWTUTORIALS.ShownPlayerHowToPlayLandBattle)
		{
			if (doubletutorial_firstplay != null && doubletutorial_firstplay.UpdateDoubleTutorial_FirstOne(ref DeltaTime, player))
			{
				BlockRowBarScrollingComponentFromScrollingOnToSCreen = false;
				BlockRunTimer_ForEndlessnessForTutorial = false;
				TutorialActive = false;
			}
		}
		else if (LandTutorialChecker.landbattletutorialtyoe == NEWTUTORIALS.LandBattleEnemyArmyAppeared)
		{
			if (battletutorial != null && battletutorial.UpdateBattleTutorial(ref DeltaTime, player))
			{
				TutorialActive = false;
			}
		}
		else if (LandTutorialChecker.landbattletutorialtyoe == NEWTUTORIALS.ForcedPlayerToTapSpecialAttackButton)
		{
			if (basetutorial != null && basetutorial.UpdateBaseTutorial(ref DeltaTime, player))
			{
				TutorialActive = false;
			}
		}
		else if (LandTutorialChecker.landbattletutorialtyoe == NEWTUTORIALS.ShownFirstIntroForLandBattleChains)
		{
			if (basetutorial != null && basetutorial.UpdateBaseTutorial(ref DeltaTime, player))
			{
				TutorialActive = false;
			}
		}
		else if ((LandTutorialChecker.landbattletutorialtyoe == NEWTUTORIALS.LandBattleFirstBattleIsWon || LandTutorialChecker.landbattletutorialtyoe == NEWTUTORIALS.LandBattleShowSiegeTowerManageInfo || LandTutorialChecker.landbattletutorialtyoe == NEWTUTORIALS.LandBattle_FirstPlay_GiveBigArmy) && basetutorial != null && basetutorial.UpdateBaseTutorial(ref DeltaTime, player))
		{
			TutorialActive = false;
		}
	}

	public void DrawlandBattkleTutorialManager(SpriteBatch pointspritebatch)
	{
		if (!TutorialActive)
		{
			return;
		}
		if (LandTutorialChecker.landbattletutorialtyoe == NEWTUTORIALS.ShownPlayerHowToPlayLandBattle)
		{
			if (doubletutorial_firstplay != null)
			{
				doubletutorial_firstplay.DrawDoubleTutorial_FirstOne(pointspritebatch);
			}
		}
		else if (LandTutorialChecker.landbattletutorialtyoe == NEWTUTORIALS.LandBattleEnemyArmyAppeared)
		{
			if (battletutorial != null)
			{
				battletutorial.DrawBattleTutorial(pointspritebatch);
			}
		}
		else if ((LandTutorialChecker.landbattletutorialtyoe == NEWTUTORIALS.LandBattleFirstBattleIsWon || LandTutorialChecker.landbattletutorialtyoe == NEWTUTORIALS.LandBattleShowSiegeTowerManageInfo || LandTutorialChecker.landbattletutorialtyoe == NEWTUTORIALS.LandBattle_FirstPlay_GiveBigArmy || LandTutorialChecker.landbattletutorialtyoe == NEWTUTORIALS.ShownFirstIntroForLandBattleChains || LandTutorialChecker.landbattletutorialtyoe == NEWTUTORIALS.ForcedPlayerToTapSpecialAttackButton) && basetutorial != null)
		{
			basetutorial.DrawBaseTutorial(pointspritebatch);
		}
	}
}
