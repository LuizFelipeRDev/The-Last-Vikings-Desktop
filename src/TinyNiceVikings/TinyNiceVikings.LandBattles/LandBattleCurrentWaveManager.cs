using Microsoft.Xna.Framework.Graphics;
using TinyNiceVikings.Economy;
using TinyNiceVikings.Game.GameUI.PauseScreen;
using TinyNiceVikings.HeroInfo;
using TinyNiceVikings.LandBattles.BattleBar;
using TinyNiceVikings.LandBattles.LandBattleCombat;
using TinyNiceVikings.LandBattles.LandBattleCombat.WorldScroll;
using TinyNiceVikings.LandBattles.LandBattleEnvironmentData;
using TinyNiceVikings.LandBattles.LandBattleStartScreen;
using TinyNiceVikings.LandBattles.LandBattleTutorials;
using TinyNiceVikings.LandBattles.LandBattleWorld;
using TinyNiceVikings.LandBattles.SiegeTower;
using TinyNiceVikings.LandBattles.SpecialAttack.SpecialButton;
using TinyNiceVikings.TownMenu;
using TinyNiceVikings.TownMenu.RoutePicker;
using TinyNiceVikings.TownMenu.World;

namespace TinyNiceVikings.LandBattles;

internal class LandBattleCurrentWaveManager
{
	private CombatManager combatmanager;

	private SiegeTowerManager siegetowermanager;

	private LandBattleStartScreenManager landbattlestartscreen;

	private LandBattleWorldManager landbattleworld;

	private LANDBATTLESTATE battlestate;

	private BattleBarManager battlebarmanager;

	private bool IsRunning_NotAttacking;

	private WorldCameraController worldcameracontroller;

	private PauseScreenManager pausemanager;

	private bool ThisWaveIsComplete_OrPlayerDead;

	private float WaveExitTime;

	private bool SiegeTowwerIsActive;

	private landBattkleTutorialManager landbattletutorialmanager;

	private bool IsExitingBackToMainMenu;

	public LandBattleCurrentWaveManager(Player player)
	{
		landbattletutorialmanager = new landBattkleTutorialManager(player);
		landbattletutorialmanager.ChecknewTutorial(player, FirstBarJustCameOn: false, DoNewSquad: false, LastEnemyJustKilled_GameComplete: false, LandBattleJustStarted_ShowingSiegeTower: true);
		ThisWaveIsComplete_OrPlayerDead = false;
		SiegeTowerManager.BlockLandBattleRaidButton = false;
		siegetowermanager = new SiegeTowerManager(player);
		SiegeTowwerIsActive = true;
		combatmanager = new CombatManager(player);
		landbattlestartscreen = new LandBattleStartScreenManager(player);
		worldcameracontroller = new WorldCameraController();
		battlestate = LANDBATTLESTATE.LandBattleWaitingToStart;
		landbattleworld = new LandBattleWorldManager((int)LandBattleLocationManager.LandBattleLocation, WaveWrapManager.CurrentWave, LandBattleManager.HorizonHeight);
		pausemanager = new PauseScreenManager();
		IsExitingBackToMainMenu = false;
	}

	public void StartNewWave_PostLevelZero(Player player)
	{
		combatmanager.StartNewRun(LandBattleLocationManager.CurrentStageInLandBattle, player);
		SiegeTowwerIsActive = false;
		landbattleworld = new LandBattleWorldManager((int)LandBattleLocationManager.LandBattleLocation, WaveWrapManager.CurrentWave, LandBattleManager.HorizonHeight);
		ThisWaveIsComplete_OrPlayerDead = false;
		worldcameracontroller.ResetForNextStageInExistingBattle();
	}

	public bool UpdateLandBattleCurrentWaveManager(float DeltaTime, Player player, ref HSData hsdata, LandBattleCameraManager lanbattlecameramanager)
	{
		if (battlestate == LANDBATTLESTATE.Battle)
		{
			pausemanager.UpdatePauseScreenManager(ref DeltaTime, player);
		}
		landbattletutorialmanager.UpdatelandBattkleTutorialManager(ref DeltaTime, player);
		bool result = false;
		landbattleworld.UpdateLandBattleWorldManager(DeltaTime);
		if (landbattlestartscreen.UpdateLandBattleStartScreenManager(DeltaTime, player) && battlestate == LANDBATTLESTATE.LandBattleWaitingToStart)
		{
			StaminaCosts staminaCosts = new StaminaCosts();
			int costForPlay = staminaCosts.GetCostForPlay(IsLandBattle: true, RouteSelectionManager.GetIndexForTown(), RouteSelectionManager.CurrentWave);
			if (player.stam.UseStamina(costForPlay))
			{
				// Spending stamina charges the Loot Cave, two spins per point.
				TunnelOfTimeDesktopRules.RechargeFromStamina(player, costForPlay);
				// Every ten stamina points bring the ghost merchant back.
				GhostMerchantDesktopRules.CreditStaminaSpent(player, costForPlay);
			}
			player.annalyicsSaveFlags.ClickedOnLandBattleGoToBattleSign();
			combatmanager.StartNewRun(LandBattleLocationManager.CurrentStageInLandBattle, player);
			battlestate = LANDBATTLESTATE.Battle;
			IsRunning_NotAttacking = true;
			battlebarmanager = new BattleBarManager(player);
			if (SiegeTowwerIsActive)
			{
				siegetowermanager.StartRaid();
				lanbattlecameramanager.PlayerStartedRun(player);
			}
		}
		if (SiegeTowwerIsActive)
		{
			siegetowermanager.UpdateSiegeTowerManager(DeltaTime, player, out var ClickedBack, ref hsdata);
			if (ClickedBack)
			{
				IsExitingBackToMainMenu = true;
				Game1.screenfade.BeginFade(FadeToBlack: true);
				MenuManager.BlockReturnFromRaid = true;
				Game1.nextgamestate = GameState.MenuSetUp;
			}
		}
		if (combatmanager != null)
		{
			combatmanager.UpdateCombatManager(DeltaTime, ref IsRunning_NotAttacking, out var ActivateBarNow, out var DeactivateBarNow, player, out var StartRunningAgainNow);
			if (ActivateBarNow || DeactivateBarNow || StartRunningAgainNow)
			{
				bool lastEnemyJustKilled_GameComplete = false;
				if (LandBattleLocationManager.IsFinalSquadInFanalSubLevel && StartRunningAgainNow)
				{
					lastEnemyJustKilled_GameComplete = true;
				}
				landbattletutorialmanager.ChecknewTutorial(player, ActivateBarNow, DeactivateBarNow, lastEnemyJustKilled_GameComplete, LandBattleJustStarted_ShowingSiegeTower: false);
			}
			if (AttackButtonManager_Internal.ButtonsJustScrolledOn_UsedForBringingOnValkyrie)
			{
				landbattletutorialmanager.ChecknewTutorial(player, FirstBarJustCameOn: false, DoNewSquad: false, LastEnemyJustKilled_GameComplete: false, LandBattleJustStarted_ShowingSiegeTower: true);
				worldcameracontroller.SetUpOnTutorial();
				AttackButtonManager_Internal.ButtonsJustScrolledOn_UsedForBringingOnValkyrie = false;
			}
			if (ActivateBarNow && LandBattleLocationManager.CurrentSquadIndex == 0)
			{
				battlebarmanager.ActivateOrResumeNewRun(player, StartRunningAgainNow, ThisWaveIsComplete_OrPlayerDead);
			}
			if (StartRunningAgainNow)
			{
				ThisWaveIsComplete_OrPlayerDead = worldcameracontroller.ResumeRun();
				battlebarmanager.ActivateOrResumeNewRun(player, StartRunningAgainNow, ThisWaveIsComplete_OrPlayerDead);
				combatmanager.ResumeRun(ThisWaveIsComplete_OrPlayerDead);
				if (ThisWaveIsComplete_OrPlayerDead)
				{
					WaveExitTime = 1.5f;
				}
				if (LandBattleLocationManager.GameIsOver)
				{
					ThisWaveIsComplete_OrPlayerDead = true;
					result = true;
				}
			}
			if (DeactivateBarNow)
			{
				worldcameracontroller.SetNextCombatPosition();
				combatmanager.DoNewSquad(player);
				battlebarmanager.SubRunComplete_DeactivateRowBar(player);
			}
		}
		if (battlestate == LANDBATTLESTATE.Battle)
		{
			worldcameracontroller.UpdateWorldCameraController(DeltaTime);
			if (battlebarmanager.UpdateBattleBarManager(DeltaTime, player))
			{
				combatmanager.ChainComplet();
			}
		}
		if (ThisWaveIsComplete_OrPlayerDead && WaveExitTime > 0f)
		{
			WaveExitTime -= DeltaTime;
			if (WaveExitTime <= 0f)
			{
				result = true;
			}
		}
		return result;
	}

	public void DrawLandBattleCurrentWaveManager(SpriteBatch pointspritebatch)
	{
		landbattleworld.DrawLandBattleWorldManager(pointspritebatch);
		if (SiegeTowwerIsActive)
		{
			siegetowermanager.DrawSiegeTowerManager(pointspritebatch);
		}
		if (combatmanager != null)
		{
			combatmanager.DrawCombatManager(pointspritebatch);
		}
		landbattlestartscreen.DrawLandBattleStartScreenManager(pointspritebatch);
		landbattleworld.PostDrawLandBattleWorldManager(pointspritebatch);
		if (battlestate == LANDBATTLESTATE.Battle)
		{
			battlebarmanager.DrawBattleBarManager(pointspritebatch);
		}
		if (siegetowermanager != null)
		{
			siegetowermanager.PostDrawSiegeTowerManager(pointspritebatch);
		}
		landbattletutorialmanager.DrawlandBattkleTutorialManager(pointspritebatch);
		if (battlestate == LANDBATTLESTATE.Battle)
		{
			pausemanager.DraePauseScreenManager(pointspritebatch);
		}
	}
}
