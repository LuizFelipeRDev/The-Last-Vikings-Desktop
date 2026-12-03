using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using TinyNiceVikings.Audio;
using TinyNiceVikings.BeachBattle.BattleSimulator;
using TinyNiceVikings.BeachBattle.PVPBattleDisplay.AttackHUD;
using TinyNiceVikings.Game.GameBoat.BoatArmy;
using TinyNiceVikings.Gashapon.GashaponCalculator;
using TinyNiceVikings.LandBattles.ArmyAndHud;
using TinyNiceVikings.LandBattles.LandBattleCombat;
using TinyNiceVikings.LandBattles.LandBattleEnvironmentData;
using TinyNiceVikings.LandBattles.RevisedBattleController;
using TinyNiceVikings.LandBattles.SpecialAttack;
using TinyNiceVikings.LandBattles.igc;

namespace TinyNiceVikings.LandBattles.VsHUD;

internal class landbattlevsHudManager
{
	private BossLogo bosslogo;

	private AttackHUDManager hudmanager;

	private BattleSimulatorManager battlesimulator;

	public int PlayerUnitsRemaining;

	public int EnemyUnitsRemaining;

	public bool WasDraw;

	internal static bool WasVictory;

	private GachaGen gachagen;

	private WaveDisplay wavedisplay;

	private EnemySubSquads enemysquaddisplay;

	private bool StartedBossMusic;

	public LandBattleHistoryContainer_ForSpecials battlehistoryholder;

	public bool PlayerShouldLoseGame_SetOnLoss_ButUnsetOnSPecial;

	public landbattlevsHudManager()
	{
		WasVictory = true;
		wavedisplay = new WaveDisplay();
		gachagen = new GachaGen();
	}

	public void StartedWave(int Stage)
	{
		wavedisplay.StartedWave(Stage);
		enemysquaddisplay = new EnemySubSquads();
	}

	public void StartNewBattle(Player player, PlayerArmyHolder playerarmyholder, EnemyArmyManager enemyarmy, LB_HealthBars lbhealthbarmanager, RevisedBattleHandler revisedbattlehandler, SpecialAttackManager specialattackmanager)
	{
		battlesimulator = new BattleSimulatorManager();
		battlehistoryholder = new LandBattleHistoryContainer_ForSpecials();
		PlayerUnitsRemaining = playerarmyholder.CurrentPlayerLandBattleArmy.LANDBATTLE_TotalUnits_IncludingHeroes;
		EnemyUnitsRemaining = 0;
		WasDraw = false;
		StartedBossMusic = false;
		playerarmyholder.SetBuffArmy(player);
		float RamainingPlayerARmyAsPercent;
		float RemainingEnemyArmyAsPercent;
		if (!FlagSettings.BlockNewLandBattleModifierBubbles)
		{
			battlehistoryholder.StartNeBattle();
			WasVictory = battlehistoryholder.DoBattle(LandBattleLocationManager.LandBattleLocation, playerarmyholder.CurrentPlayerLandBattleArmyWithBuffs, out WasDraw, out PlayerUnitsRemaining, out EnemyUnitsRemaining, enemyarmy.EnemySquadArmy, out RamainingPlayerARmyAsPercent, out RemainingEnemyArmyAsPercent, playerarmyholder);
		}
		else
		{
			WasVictory = battlesimulator.DoBattle(LandBattleLocationManager.LandBattleLocation, playerarmyholder.CurrentPlayerLandBattleArmyWithBuffs, out WasDraw, out PlayerUnitsRemaining, out EnemyUnitsRemaining, enemyarmy.EnemySquadArmy, out RamainingPlayerARmyAsPercent, out RemainingEnemyArmyAsPercent, IsLandBattle: true);
		}
		revisedbattlehandler.SetUpBattle(PlayerUnitsRemaining, EnemyUnitsRemaining, playerarmyholder.CurrentPlayerLandBattleArmyWithBuffs.LANDBATTLE_TotalUnits_IncludingHeroes, enemyarmy.EnemySquadArmy.LANDBATTLE_TotalUnits_IncludingHeroes);
		lbhealthbarmanager.StartBattle(playerarmyholder.CurrentPlayerLandBattleArmy_AtStartOfGame.PVP_PrimaryUnit, playerarmyholder.CurrentPlayerLandBattleArmy.PVP_PrimaryUnit, RemainingEnemyArmyAsPercent, RamainingPlayerARmyAsPercent, revisedbattlehandler.EnemiesKilledCounter, revisedbattlehandler.PlayersKilledCounter, playerarmyholder.playerarmysizeatStartOfGame_Plus_newRecruits, enemyarmy.EnemySquadArmy.LANDBATTLE_TotalUnits_IncludingHeroes);
		if (WasDraw)
		{
			WasDraw = false;
			WasVictory = false;
			RamainingPlayerARmyAsPercent = 0f;
			PlayerUnitsRemaining = 0;
		}
		if (!WasVictory)
		{
			LandBattleLocationManager.PlayerLostGame = true;
			RaidCharacterManager.ArmyUnitsAlive = 0;
		}
		else
		{
			if (PlayerUnitsRemaining == 0)
			{
				PlayerUnitsRemaining = 1;
			}
			RaidCharacterManager.ArmyUnitsAlive = PlayerUnitsRemaining - RaidCharacterManager.VikingHeroesInLandBattle;
			if (RaidCharacterManager.ArmyUnitsAlive < 0)
			{
				RaidCharacterManager.ArmyUnitsAlive = 0;
			}
		}
		Army army = new Army();
		army.PVP_PrimaryUnit = new GenericAttackUnit();
		if (playerarmyholder.CurrentPlayerLandBattleArmyWithBuffs.PVP_PrimaryUnit.AttackDmg > playerarmyholder.CurrentPlayerLandBattleArmy.PVP_PrimaryUnit.AttackDmg)
		{
			army.PVP_PrimaryUnit.AttackDmg = playerarmyholder.CurrentPlayerLandBattleArmyWithBuffs.PVP_PrimaryUnit.AttackDmg;
		}
		if (playerarmyholder.CurrentPlayerLandBattleArmyWithBuffs.PVP_PrimaryUnit.Evade > playerarmyholder.CurrentPlayerLandBattleArmy.PVP_PrimaryUnit.Evade)
		{
			army.PVP_PrimaryUnit.Evade = playerarmyholder.CurrentPlayerLandBattleArmyWithBuffs.PVP_PrimaryUnit.Evade;
		}
		if (playerarmyholder.CurrentPlayerLandBattleArmyWithBuffs.PVP_PrimaryUnit.Critical > playerarmyholder.CurrentPlayerLandBattleArmy.PVP_PrimaryUnit.Critical)
		{
			army.PVP_PrimaryUnit.Critical = playerarmyholder.CurrentPlayerLandBattleArmyWithBuffs.PVP_PrimaryUnit.Critical;
		}
		hudmanager = new AttackHUDManager(player, _IsLandBattle: true, playerarmyholder.CurrentPlayerLandBattleArmy, enemyarmy.EnemySquadArmy, army);
		hudmanager.OverridePlayerArmyText(playerarmyholder.CurrentPlayerLandBattleArmyWithBuffs.PVP_PrimaryUnit, army.PVP_PrimaryUnit.AttackDmg > 0f, army.PVP_PrimaryUnit.Critical > 0f, army.PVP_PrimaryUnit.Evade > 0f, playerarmyholder.CurrentPlayerLandBattleArmy.PVP_PrimaryUnit);
		playerarmyholder.SetCharactersForDeath_UsingBattlePercent(RamainingPlayerARmyAsPercent, PlayerUnitsRemaining, player);
		if (LandBattleLocationManager.IsFinalSquadInFanalSubLevel)
		{
			bosslogo = new BossLogo();
		}
	}

	public void ReduceTroopCount(int NumberToRecuce, bool ReducePlayerCount)
	{
		hudmanager.ReduceTroopCount(NumberToRecuce, ReducePlayerCount);
	}

	public void UpdatelandbattleHUDManager(float DeltaTime, Player player, out bool StartFightNow, bool FightComplete, out bool FullyExitNow, out bool StartDetonatingLootNow)
	{
		StartFightNow = false;
		FullyExitNow = false;
		StartDetonatingLootNow = false;
		if (hudmanager != null)
		{
			hudmanager.UpdateAttackHUDManager(DeltaTime, out StartFightNow, FightComplete, WasVictory, WasDraw, player, out FullyExitNow, out StartDetonatingLootNow, gachagen, IsForLandBattle: true);
		}
		wavedisplay.UpdateWaveDisplay(DeltaTime);
		if (enemysquaddisplay != null)
		{
			enemysquaddisplay.UpdateEnemySubSquads(DeltaTime);
		}
		if (FightComplete)
		{
			enemysquaddisplay.PlayerJustKilledSquad();
		}
		if (bosslogo != null && !IGCManager.IGC_IsActive)
		{
			if (!StartedBossMusic)
			{
				MusicManager.playsong(SongTitle.Boss, ref Game1.MusicMngr, restart: true);
				StartedBossMusic = true;
			}
			bosslogo.UpdateBossLogo(DeltaTime, StartFightNow);
		}
	}

	public void DrawlandbattlevsHudManager(SpriteBatch pointspritebatch)
	{
		if (hudmanager != null)
		{
			hudmanager.DrawAttackHUDManager(pointspritebatch, new Vector2(0f, SpecialAttackManager.SpecialAttackLerperForAllUI * -400f));
		}
		wavedisplay.DrawWaveDisplay(pointspritebatch);
		if (enemysquaddisplay != null)
		{
			enemysquaddisplay.DrawEnemySubSquads(pointspritebatch, new Vector2(0f, SpecialAttackManager.SpecialAttackLerperForAllUI * 400f));
		}
		if (bosslogo != null)
		{
			bosslogo.DrawBossLogo(pointspritebatch);
		}
	}
}
