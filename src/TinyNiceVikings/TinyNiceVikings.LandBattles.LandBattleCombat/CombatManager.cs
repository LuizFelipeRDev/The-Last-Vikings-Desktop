using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using PixelCharacter;
using TinyNiceVikings.Audio;
using TinyNiceVikings.BeachBattle.PVPBattleDisplay.ArmyBoatAndBattle;
using TinyNiceVikings.Economy;
using TinyNiceVikings.Game.GameBoat.BoatArmy;
using TinyNiceVikings.Game.GameBoat.BoatArmy.Behavior;
using TinyNiceVikings.Game.PlayerProjectileSystem;
using TinyNiceVikings.LandBattles.ArmyAndHud;
using TinyNiceVikings.LandBattles.BattleBar.BattleBarIcons;
using TinyNiceVikings.LandBattles.LandBattleEnvironmentData;
using TinyNiceVikings.LandBattles.LandBattleTutorials;
using TinyNiceVikings.LandBattles.RevisedBattleController;
using TinyNiceVikings.LandBattles.SpecialAttack;
using TinyNiceVikings.LandBattles.VsHUD;
using TinyNiceVikings.LandBattles.igc;
using TinyNiceVikings.TownMenu.RoutePicker;

namespace TinyNiceVikings.LandBattles.LandBattleCombat;

internal class CombatManager
{
	private bool GameOverHasBeenPlayed;

	private AttackingGroupController playerAttackingGroupController;

	private AttackingGroupController enemyAttackingGroupController;

	private PlayerArmyController playerarmycontroller;

	private EnemyArmyManager enemyarmy;

	private int SquadIndex;

	private landbattlevsHudManager vsHud;

	public PlayerArmyHolder playerarmyholder;

	private ProjectileManager Playerprojectilemanager;

	private List<FallFromBoatController> fallfromboatcontrollers;

	private LB_HealthBars lbhealthbarmanager;

	private COMBATSTATE combatstate;

	private bool PlayerSideBattleComplete;

	private bool EnemySideBattleComplete;

	private RevisedBattleHandler revisedbattlehandler;

	internal static bool PurchasedAnUpgradeInTheSuegeTower_ResetArmy = false;

	public SpecialAttackManager specialattackmanager;

	public CombatManager(Player player)
	{
		GameOverHasBeenPlayed = false;
		lbhealthbarmanager = new LB_HealthBars();
		CurrentBattleIconStatus.Reset();
		combatstate = COMBATSTATE.Running;
		playerarmycontroller = new PlayerArmyController(player);
		enemyarmy = new EnemyArmyManager();
		vsHud = new landbattlevsHudManager();
		playerarmyholder = new PlayerArmyHolder(player);
		Playerprojectilemanager = new ProjectileManager(player);
		fallfromboatcontrollers = new List<FallFromBoatController>();
		revisedbattlehandler = new RevisedBattleHandler();
	}

	public void StartNewRun(int Stage, Player player)
	{
		vsHud.StartedWave(Stage);
		if (LandTutorialChecker.landbattletutorialtyoe == NEWTUTORIALS.LandBattle_FirstPlay_GiveBigArmy)
		{
			TutorialForcedItems.SpecialFlagForTutorial_LandBattle_BlockChains = true;
		}
		else
		{
			TutorialForcedItems.SpecialFlagForTutorial_LandBattle_BlockChains = false;
		}
		if (Stage == 0)
		{
			if (PurchasedAnUpgradeInTheSuegeTower_ResetArmy)
			{
				playerarmyholder = new PlayerArmyHolder(player);
				PurchasedAnUpgradeInTheSuegeTower_ResetArmy = false;
			}
			specialattackmanager = new SpecialAttackManager(player);
			specialattackmanager.StartGame();
			playerarmycontroller = new PlayerArmyController(player);
			RaidCharacterManager.ArmyUnitsAtStartOfBattle = playerarmycontroller.NormalVikingsInPlayerArmy;
			RaidCharacterManager.VikingHeroesInLandBattle = player.herostatusinfo.HeroesForLandBattles.Count;
			RaidCharacterManager.EntrieLandBattleArmySizeForPlayer_RunningCount = playerarmycontroller.NormalVikingsInPlayerArmy + player.herostatusinfo.HeroesForLandBattles.Count;
		}
		else
		{
			PlayerSideBattleComplete = false;
			EnemySideBattleComplete = false;
			playerarmycontroller.StartnewStageInExistingLevel();
			enemyarmy = new EnemyArmyManager();
			combatstate = COMBATSTATE.Running;
			fallfromboatcontrollers = new List<FallFromBoatController>();
		}
		playerarmycontroller.StartRun();
	}

	public void ResumeRun(bool WaveIsComplete)
	{
		playerarmycontroller.ResumeRun(WaveIsComplete);
		PlayerSideBattleComplete = false;
		EnemySideBattleComplete = false;
		combatstate = COMBATSTATE.Running_ExcludesRunBeforeFirstBattle;
	}

	public void AddNewVikingToArmyFromSpecial()
	{
	}

	public void DoNewSquad(Player player)
	{
		enemyarmy.MakeNewEnemy(player);
		playerarmycontroller.VallidateUnitCount(playerAttackingGroupController, playerarmyholder);
		vsHud.StartNewBattle(player, playerarmyholder, enemyarmy, lbhealthbarmanager, revisedbattlehandler, specialattackmanager);
		int guarnteedNumberOfMissesBeforeEachtHit = 0;
		if (LandBattleLocationManager.IsFinalSquadInFanalSubLevel)
		{
			guarnteedNumberOfMissesBeforeEachtHit = ((player.trophy_andworldprogress.trophiesandprogress_FullWave[RouteSelectionManager.CurrentWave].relicstatuses[RouteSelectionManager.GetIndexForTown()].ThisTownStatus != TOWNSTATUS.NeverTaken) ? 2 : 5);
		}
		playerAttackingGroupController = new AttackingGroupController(playerarmycontroller.Playerarmy.MobGuys, enemyarmy.mobcontroller.MobGuys, vsHud.EnemyUnitsRemaining, LandBattleLocationManager.IsFinalSquadInFanalSubLevel, guarnteedNumberOfMissesBeforeEachtHit);
		playerAttackingGroupController.PopulateWeaponList(player.inventory.weaponsInventory.CurrelyEquippedWeaponIndexes);
		enemyAttackingGroupController = new AttackingGroupController(enemyarmy.mobcontroller.MobGuys, playerarmycontroller.Playerarmy.MobGuys, vsHud.PlayerUnitsRemaining, LandBattleLocationManager.IsFinalSquadInFanalSubLevel, guarnteedNumberOfMissesBeforeEachtHit);
		enemyAttackingGroupController.PopulateWeaponList(enemyarmy.WeaponsHeldByThisSquad);
		specialattackmanager.PlayerArmySetUp(playerAttackingGroupController);
	}

	public void ChainComplet()
	{
		specialattackmanager.ChainComplete();
	}

	public void StartBattleNow_HasToBeCalledAfterDoNewSquad()
	{
		playerAttackingGroupController.StartAttack();
		enemyAttackingGroupController.StartAttack();
		specialattackmanager.ArmiesStartedFiringNow();
	}

	public void UpdateCombatManager(float DeltaTime, ref bool IsRunning_NotAttacking, out bool ActivateBarNow, out bool DeactivateBarNow, Player player, out bool StartRunningAgainNow)
	{
		playerarmycontroller.UpdatePlayerArmyController(DeltaTime, out ActivateBarNow, out DeactivateBarNow);
		lbhealthbarmanager.UpdateLB_HealthBars(DeltaTime, ActivateBarNow, DeactivateBarNow);
		enemyarmy.UpdateEnemyArmyManager(DeltaTime, player);
		bool StartFightNow = false;
		if (!IGCManager.IGC_IsActive)
		{
			UpdateHUD(DeltaTime, player, out StartFightNow, out StartRunningAgainNow);
		}
		else
		{
			StartFightNow = false;
			StartRunningAgainNow = false;
		}
		if (TryToStartBattle(StartFightNow))
		{
		}
		if (!landBattkleTutorialManager.BlockFiringProjectiles_AndDoNotStartBattle)
		{
			UpdateBattleIfFighting(DeltaTime, revisedbattlehandler);
		}
		if (specialattackmanager != null)
		{
			specialattackmanager.UpdateSpecialAttackManager(DeltaTime, player, vsHud.battlehistoryholder, combatstate, playerAttackingGroupController);
		}
		if (StartRunningAgainNow)
		{
			BattleComplete(vsHud.battlehistoryholder, playerarmycontroller.GetNumberOfAliveCharacters());
		}
	}

	public void BattleComplete(LandBattleHistoryContainer_ForSpecials battlehistoryholder, int NumberOfCharactersAliveAtEnd)
	{
		specialattackmanager.BattleComplete(battlehistoryholder, playerarmyholder, NumberOfCharactersAliveAtEnd, lbhealthbarmanager);
	}

	private void UpdateHUD(float DeltaTime, Player player, out bool StartFightNow, out bool HUDHasFullyExited_StartNextBattlePhaseOrExit)
	{
		vsHud.UpdatelandbattleHUDManager(DeltaTime, player, out StartFightNow, PlayerSideBattleComplete && EnemySideBattleComplete, out var _, out HUDHasFullyExited_StartNextBattlePhaseOrExit);
		if (HUDHasFullyExited_StartNextBattlePhaseOrExit && !LandBattleLocationManager.SetGameOver())
		{
		}
	}

	private bool TryToStartBattle(bool StartFightNow)
	{
		bool result = false;
		if (StartFightNow)
		{
			PlayerSideBattleComplete = false;
			EnemySideBattleComplete = false;
			StartBattleNow_HasToBeCalledAfterDoNewSquad();
			combatstate = COMBATSTATE.Fighting;
			lbhealthbarmanager.StartFiring();
			result = true;
		}
		return result;
	}

	private void UpdateBattleIfFighting(float DeltaTime, RevisedBattleHandler revisedbattlehandler)
	{
		if (combatstate == COMBATSTATE.Fighting)
		{
			bool flag = false;
			bool flag2 = false;
			List<Character> deathTargets;
			List<Character> deathTargets2;
			if (FlagSettings.UseNewLandBattleSimulator)
			{
				int enemiesSetToDie = 0;
				int playerarmyunitssettodie = 0;
				bool flag3 = revisedbattlehandler.UpdateBattle(playerAttackingGroupController, enemyAttackingGroupController, DeltaTime, out deathTargets, out deathTargets2, out enemiesSetToDie, out playerarmyunitssettodie, SpecialAttackManager.SpecialAttackIsActive, fallfromboatcontrollers);
				lbhealthbarmanager.DoDamage(deathTargets.Count, deathTargets2.Count, revisedbattlehandler.PlayerArmyIsDead, revisedbattlehandler.EnemyArmyIsDead);
				if (deathTargets.Count > 0)
				{
					vsHud.ReduceTroopCount(deathTargets.Count, ReducePlayerCount: false);
				}
				if (deathTargets2.Count > 0)
				{
					vsHud.ReduceTroopCount(deathTargets2.Count, ReducePlayerCount: true);
				}
				if (flag3)
				{
					if (revisedbattlehandler.PlayerArmyIsDead && !GameOverHasBeenPlayed)
					{
						lbhealthbarmanager.SetPlayerDead();
						GameOverHasBeenPlayed = true;
						MusicManager.playsong(SongTitle.GameOver, ref Game1.MusicMngr, restart: true, Looping: false);
						SoundEffectsManager.PlaySpecificSound(SoundEffectType.MissBoatBar);
					}
					PlayerSideBattleComplete = true;
					EnemySideBattleComplete = true;
				}
			}
			else
			{
				flag = playerAttackingGroupController.UpdateAttackingGroupController(DeltaTime, out deathTargets);
				if (deathTargets.Count > 0)
				{
					vsHud.ReduceTroopCount(deathTargets.Count, ReducePlayerCount: false);
				}
				flag2 = enemyAttackingGroupController.UpdateAttackingGroupController(DeltaTime, out deathTargets2, IsEnemyAttackingPlayer_DuringLandbattle: true, ThisArmyWon: false, UseThisArmyWonToDoubleCheck: false, enemyarmy.landbattleenemyExtras);
				if (deathTargets2.Count > 0)
				{
					vsHud.ReduceTroopCount(deathTargets2.Count, ReducePlayerCount: true);
				}
			}
			if (flag)
			{
				PlayerSideBattleComplete = true;
			}
			if (flag2)
			{
				EnemySideBattleComplete = true;
			}
			foreach (Character item in deathTargets)
			{
				FallFromBoatController fallFromBoatController = new FallFromBoatController(item, 60f);
				fallFromBoatController.START_TRAIL_COLOR = Color.OrangeRed;
				fallFromBoatController.FallOffBoat();
				fallfromboatcontrollers.Add(fallFromBoatController);
				item.bActive = false;
				item.SetAllColours(0.5f, 0.5f, 0.5f);
				_ = item.DrawRect;
				if (true && (item.DrawRect.Width > 40 || item.DrawRect.Height > 40))
				{
					item.SetAlpha(AlphaTargetOnly: true, 0.6f, 1f, 0f);
				}
			}
			foreach (Character item2 in deathTargets2)
			{
				FallFromBoatController fallFromBoatController2 = new FallFromBoatController(item2, 60f);
				fallFromBoatController2.START_TRAIL_COLOR = Color.OrangeRed;
				fallFromBoatController2.FallOffBoat();
				fallfromboatcontrollers.Add(fallFromBoatController2);
				item2.bActive = false;
				item2.SetAllColours(0.5f, 0.5f, 0.5f);
				_ = item2.DrawRect;
				if (true && item2.DrawRect.Width <= 20 && item2.DrawRect.Height <= 20)
				{
				}
			}
		}
		for (int i = 0; i < fallfromboatcontrollers.Count; i++)
		{
			fallfromboatcontrollers[i].UpdateFallFromBoatController(DeltaTime);
		}
	}

	public void DrawCombatManager(SpriteBatch pointspritebatch)
	{
		if (specialattackmanager != null)
		{
			specialattackmanager.DrawSpecialAttackManagerBehindCharacters(pointspritebatch);
		}
		enemyarmy.DrawEnemyArmyManager(pointspritebatch);
		playerarmycontroller.DrawPlayerArmyController(pointspritebatch);
		lbhealthbarmanager.DrawHealthBars(pointspritebatch);
		vsHud.DrawlandbattlevsHudManager(pointspritebatch);
		if (playerAttackingGroupController != null && !SpecialAttackManager.SpecialAttackIsActive)
		{
			playerAttackingGroupController.DrawAttackingGroupController(pointspritebatch);
		}
		if (enemyAttackingGroupController != null && !SpecialAttackManager.SpecialAttackIsActive)
		{
			enemyAttackingGroupController.DrawAttackingGroupController(pointspritebatch);
		}
		for (int i = 0; i < fallfromboatcontrollers.Count; i++)
		{
			fallfromboatcontrollers[i].DrawTrailAndCharacter(pointspritebatch, AssetContainer.CreepSheet);
		}
		if (specialattackmanager != null)
		{
			specialattackmanager.DrawSpecialAttackManager(pointspritebatch);
		}
	}
}
