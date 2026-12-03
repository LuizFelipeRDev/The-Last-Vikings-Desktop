using Microsoft.Xna.Framework.Graphics;
using TinyNiceVikings.Annalytics.gpgs;
using TinyNiceVikings.BeachBattle.BattleSimulator;
using TinyNiceVikings.BeachBattle.PVPBattleDisplay.PVP_LossHandler;
using TinyNiceVikings.Economy;
using TinyNiceVikings.Game.GameBoat.BoatArmy;
using TinyNiceVikings.Game.World.Data;
using TinyNiceVikings.Gashapon.GashaponCalculator;
using TinyNiceVikings.PVPRaid.Oponent;
using TinyNiceVikings.TownMenu.RoutePicker;

namespace TinyNiceVikings.BeachBattle.PVPBattleDisplay.ArmyBoatAndBattle;

internal class ArmyBoatAndBattleManager
{
	public bool BattleWasCompleted;

	public bool PlayerWonBattle;

	public bool WasADraw;

	public PVPBattleBoatManager boatmanager;

	public GachaGen gachagen;

	private BattleSimulatorManager battlesimulator;

	private float DEBUG_PLACEHOLDERTIMER;

	public int RemainingPlayerUnitsAlive;

	public int RemainingEnemyUnitsAlive;

	private PVPBattleBoatArmyManager pvpbattleboatarmymanager;

	public ArmyBoatAndBattleManager(Player player)
	{
		boatmanager = new PVPBattleBoatManager(player);
		BattleWasCompleted = false;
		battlesimulator = new BattleSimulatorManager();
		pvpbattleboatarmymanager = new PVPBattleBoatArmyManager(player, boatmanager.boatarrivalmanager.GetBoatFromArrival());
	}

	public void LaunchVikings()
	{
		pvpbattleboatarmymanager.LaunchVikings();
	}

	public void StartBattle(Player player)
	{
		DEBUG_PLACEHOLDERTIMER = 5f;
		gachagen = new GachaGen();
		gachagen.GeneratePVPGacha();
		PlayerBoatData mostRecentlySelectedBoatData = player.boatdatamanager.GetMostRecentlySelectedBoatData();
		player.playerarmy.FullyVallidatePVPArmyForPlayer(player, mostRecentlySelectedBoatData.SeatsBuilt, BoatCosts.GetMaximumSeatsForThisBoat(mostRecentlySelectedBoatData.ThisBoatType));
		if (player.playerpvpinfo.HasAlly)
		{
			player.playerarmy.PVParmy.AddPVP_Ally_ToPower(player.playerpvpinfo);
		}
		RaidCharacterManager.ArmyUnitsAtStartOfBattle = player.playerarmy.PVParmy.NumberOfStandardTroopsInArmy;
		Army pVPArmy = OponentManager.currentoponent.GetPVPArmy();
		PlayerWonBattle = battlesimulator.DoBattle(TownName.None, player.playerarmy.PVParmy, out WasADraw, out RemainingPlayerUnitsAlive, out RemainingEnemyUnitsAlive, pVPArmy, out var _, out var _);
		if (RouteSelectionManager.currentlyselectedRoute == Route.MultiPlayer)
		{
			player.pvp_ticketsystem.PVPBattleStarted_SetTime(PlayerWonButBotNothing: false, WasNemesis: false, WasADraw, player, IsPostBattle: false);
		}
		if (PlayerWonBattle && !WasADraw)
		{
			Gpgs_Battle.WonAPVPBattle(player);
		}
		if (WasADraw)
		{
			Gpgs_Battle.DrewAPVPBattle(player);
		}
		else if (!PlayerWonBattle)
		{
			Gpgs_Battle.LostAPVPBattle(player);
		}
		if (WasADraw)
		{
			PVPLossHandling.HandleDraw(player);
		}
		else if (!PlayerWonBattle)
		{
			PVPLossHandling.HandleLoss(player);
		}
		else
		{
			PVPLossHandling.HandleAllyVictory(player);
		}
		pvpbattleboatarmymanager.InitAttackParams(RemainingPlayerUnitsAlive, RemainingEnemyUnitsAlive, WasADraw, player);
		pvpbattleboatarmymanager.state = PVPArmyState.ATTACK;
	}

	public void StartCameraTransitionToBattleFieldFromSea(bool IsNemesis)
	{
		boatmanager.StartPVPBattle(IsNemesis);
	}

	public void UpdateBoatBattleManagerForNemesis(float DeltaTime)
	{
		boatmanager.UpdateNemesisBattleManager(DeltaTime);
	}

	public void UpdateArmyBoatAndBattleManager(float DeltaTime)
	{
		boatmanager.UpdatePVPBattleBoatManager(DeltaTime, out var isBoatDocked);
		if (isBoatDocked && pvpbattleboatarmymanager.state == PVPArmyState.WAITING_TO_JUMP_OUT_OF_BOAT_AND_ASSEMBLE)
		{
			pvpbattleboatarmymanager.state = PVPArmyState.JUMP_OUT_AND_ASSEMBLE_ARMY;
		}
		pvpbattleboatarmymanager.UpdatePVPBattleBoatArmyManager(DeltaTime);
		if (!BattleWasCompleted && pvpbattleboatarmymanager.state == PVPArmyState.RETURN_TO_BOAT)
		{
			BattleWasCompleted = true;
		}
	}

	public void DrawArmyBoatAndBattleManager(SpriteBatch pointspritebatch)
	{
		pvpbattleboatarmymanager.DrawPVPBattleBoatArmyManager(pointspritebatch);
		boatmanager.DrawPVPBattleBoatManager(pointspritebatch);
	}
}
