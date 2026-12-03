using TinyNiceVikings.Game.Tutorial.TeachShooting;
using TinyNiceVikings.TownMenu.RoutePicker;

namespace TinyNiceVikings.Game.Tutorial;

internal class GameTutorialChecker
{
	internal static GameTutorialState GameTutorialState = GameTutorialState.None;

	internal static bool TutorialIsActive = false;

	internal static bool BlockEnemyProjectiles;

	internal static bool DisablePlayerFireButton;

	internal static void CheckGameTutorial(Player player)
	{
		if (!FlagSettings.SkipTutorial && RouteSelectionManager.currentlyselectedRoute != Route.WorldBoss)
		{
			TeachShootingManager.AllowFiring = false;
			BlockEnemyProjectiles = false;
			DisablePlayerFireButton = false;
			GameTutorialState = GameTutorialState.None;
			if (player.stats.TotalRaidsAttempted == 0)
			{
				BlockEnemyProjectiles = true;
				TutorialIsActive = true;
				GameTutorialState = GameTutorialState.TeachRowing;
				DisablePlayerFireButton = true;
			}
			else if (player.stats.TotalRaidsAttempted == 1)
			{
				TutorialIsActive = true;
				GameTutorialState = GameTutorialState.TeachShooting;
			}
			else if (player.stats.TotalRaidsAttempted > 1 && player.trophy_andworldprogress.trophiesandprogress_FullWave[0].FurthestPortReached < 1)
			{
				TutorialIsActive = true;
				GameTutorialState = GameTutorialState.TeachSkipFirstCheckPoint;
			}
		}
	}

	internal static void DeactivateTutorial(Player player)
	{
		switch (GameTutorialState)
		{
		case GameTutorialState.TeachRowing:
			GameTutorialState = GameTutorialState.SelectFirstPortToBattle;
			GameTutorialManager.ForceNew = true;
			player.annalyicsSaveFlags.HitFirstRowZoneInTutorial();
			break;
		case GameTutorialState.SelectFirstPortToBattle:
			GameTutorialState = GameTutorialState.None;
			TutorialIsActive = false;
			break;
		case GameTutorialState.TeachShooting:
			GameTutorialState = GameTutorialState.None;
			TutorialIsActive = false;
			break;
		}
	}
}
