using Microsoft.Xna.Framework.Graphics;
using SEngine;
using TinyNiceVikings.Audio;
using TinyNiceVikings.Game.World.Data;
using TinyNiceVikings.HeroInfo;
using TinyNiceVikings.LandBattles.Gacha;
using TinyNiceVikings.LandBattles.LandBattleEnvironmentData;
using TinyNiceVikings.LandBattles.LandBattleTutorials;
using TinyNiceVikings.TownMenu.RoutePicker;

namespace TinyNiceVikings.LandBattles;

internal class LandBattleManager
{
	private LandBattleCurrentWaveManager landbattlewavemanager;

	internal static float HorizonHeight;

	private bool WaitingForFadeToCompleteNowThatSubLevelIsDone;

	private LANDBATTLESTATE battlestate;

	private bool HasDoneResultsForStats;

	private LandBattleCameraManager lanbattlecameramanager;

	private ScreenFade screenfade;

	private LandBattleGachaManager landbattlegacha;

	private bool ShowingGacha;

	public LandBattleManager(Player player)
	{
		lanbattlecameramanager = new LandBattleCameraManager();
		HasDoneResultsForStats = false;
		TrophyCollection.NewRelicWasTakenThisRound = false;
		screenfade = new ScreenFade(Game1.WHitePixelRect);
		WaitingForFadeToCompleteNowThatSubLevelIsDone = false;
		HorizonHeight = 0f;
		if (landBattkleTutorialManager.SpecialFlagForShowingNewTutorialsToOldPlayers)
		{
			RouteSelectionManager.CurrentWave = 0;
			if (RouteSelectionManager.GetIndexForTown() > 3)
			{
				RouteSelectionManager.SetIndexForTown(0);
			}
		}
		LandBattleLocationManager.StartNewLandBattleFromStart((TownName)RouteSelectionManager.GetIndexForTown());
		StartNewStageInLevel(player);
		ShowingGacha = false;
	}

	private void StartNewStageInLevel(Player player)
	{
		lanbattlecameramanager = new LandBattleCameraManager();
		if (LandBattleLocationManager.CurrentStageInLandBattle == 0)
		{
			if (RouteSelectionManager.GetIndexForTown() == 10)
			{
				MusicManager.playsong(SongTitle.Spooky, ref Game1.MusicMngr, restart: true);
			}
			else
			{
				MusicManager.playsong(SongTitle.RandomBattleMusic, ref Game1.MusicMngr, restart: true);
			}
			landbattlewavemanager = new LandBattleCurrentWaveManager(player);
		}
		else
		{
			landbattlewavemanager.StartNewWave_PostLevelZero(player);
			lanbattlecameramanager.PlayerStartedRun(player);
		}
		if (LandBattleLocationManager.CurrentStageInLandBattle != 0)
		{
			screenfade.BeginFade(FadeToBlack: false);
		}
	}

	public void UpdateLandBattleManager(float DeltaTime, Player player, ref HSData hsdata)
	{
		screenfade.UpdateScreenFade(DeltaTime);
		lanbattlecameramanager.UpdateCameraManager(DeltaTime);
		if (landbattlewavemanager.UpdateLandBattleCurrentWaveManager(DeltaTime, player, ref hsdata, lanbattlecameramanager) && !ShowingGacha)
		{
			if (LandBattleLocationManager.GameIsOver)
			{
				if (!HasDoneResultsForStats)
				{
					HasDoneResultsForStats = true;
					player.stats.JustFinishedLandBattle(LandBattleLocationManager.PlayerLostGame, player, RouteSelectionManager.CurrentWave, RouteSelectionManager.GetIndexForTown());
					player.trophy_andworldprogress.PlayerJustCompletedThisLandBattle(RouteSelectionManager.CurrentWave, RouteSelectionManager.GetIndexForTown(), LandBattleLocationManager.PlayerLostGame);
					if (!LandBattleLocationManager.PlayerLostGame)
					{
						ShowingGacha = true;
						landbattlegacha = new LandBattleGachaManager(player);
					}
					else
					{
						TryExit();
					}
				}
			}
			else
			{
				WaitingForFadeToCompleteNowThatSubLevelIsDone = true;
				screenfade.BeginFade(FadeToBlack: true);
			}
		}
		if (ShowingGacha && !landBattkleTutorialManager.TutorialActive && landbattlegacha.UpdateLandBattleGachaManager(DeltaTime, player))
		{
			if (landBattkleTutorialManager.SpecialFlagForShowingNewTutorialsToOldPlayers)
			{
				landBattkleTutorialManager.SpecialFlagForShowingNewTutorialsToOldPlayers = false;
			}
			TryExit();
		}
		if (WaitingForFadeToCompleteNowThatSubLevelIsDone && screenfade.FadeToBlackComplete)
		{
			LandBattleLocationManager.StartNewZoneInExistingLandbattle();
			StartNewStageInLevel(player);
		}
	}

	private void TryExit()
	{
		if (Game1.nextgamestate != GameState.MenuSetUp)
		{
			Game1.nextgamestate = GameState.MenuSetUp;
			Game1.screenfade.BeginFade(FadeToBlack: true);
		}
	}

	public void DrawLandBattleManager(SpriteBatch pointspritebatch)
	{
		landbattlewavemanager.DrawLandBattleCurrentWaveManager(pointspritebatch);
		screenfade.DrawFade(pointspritebatch, AssetContainer.SpriteSheet);
		if (ShowingGacha && !landBattkleTutorialManager.TutorialActive)
		{
			landbattlegacha.DrawLandBattleGachaManager(pointspritebatch);
		}
	}
}
