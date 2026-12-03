using System;
using Microsoft.Xna.Framework.Graphics;
using Spring.Comms;
using TinyNiceVikings.Annalytics.gpgs;
using TinyNiceVikings.Audio;
using TinyNiceVikings.BeachBattle;
using TinyNiceVikings.BeachBattle.PVPBattleDisplay.PVP_LossHandler;
using TinyNiceVikings.BeachBattle.PresetBeachEnvironment;
using TinyNiceVikings.Economy;
using TinyNiceVikings.Game.World.Data;
using TinyNiceVikings.HeroInfo;
using TinyNiceVikings.LootUsage;
using TinyNiceVikings.Network;
using TinyNiceVikings.Network.PVP_Manager.PVP_Events.PVPDataHandling;
using TinyNiceVikings.PVPRaid.BattleScreen;
using TinyNiceVikings.PVPRaid.BattleScreen.NemesisBattle;
using TinyNiceVikings.PVPRaid.Oponent;
using TinyNiceVikings.PVPRaid.OpponentPicker;
using TinyNiceVikings.PVPRaid.PVP_ArmyAssignmentScreen;
using TinyNiceVikings.TownMenu;

namespace TinyNiceVikings.PVPRaid;

internal class PVPRaidManager
{
	private PVPGameState pvpgamestate;

	internal static int PVP_AllyTax;

	private BattleScreenManager battlescreenmanager;

	private BeachEnvironmentManager beachenvironment;

	private bool Exiting;

	private BoatArrivalManager boatbattlearrivalmanager;

	private OpponentPickerManagee opponentpickermanager;

	private PreBattleMenuFlowManager prebattlemenuflow;

	private NemesisBattleManager Nemesisbattlemanager;

	private PVP_ArmyAssignmentManager pvpbarmyassignmentmanager;

	private bool HasSentResultToServer;

	public PVPRaidManager(Player player)
	{
		battlescreenmanager = new BattleScreenManager(player);
		prebattlemenuflow = new PreBattleMenuFlowManager();
		pvpgamestate = PVPGameState.ArmyAssignmentSetUp;
		Exiting = false;
		beachenvironment = new BeachEnvironmentManager();
		beachenvironment.SetUpLoot(OponentManager.currentoponent.OpponentInventory, player.stats, player);
		CheckForPresetEnvironment.SetUpPresetEnvironment(ref beachenvironment, TownName.None);
		PVP_RaidCameraManager.SetCameraForStartOfPVPOnOcean();
		boatbattlearrivalmanager = new BoatArrivalManager(player);
		HasSentResultToServer = false;
		TrophyCollection.NewRelicWasTakenThisRound = false;
		MusicManager.playsong(SongTitle.RandomBattleMusic, ref Game1.MusicMngr, restart: true);
	}

	public void UpdatePVPManager(float DeltaTime, Player player, PersistentNetworkManager persistentnetworkmanager, ref HSData hsdata)
	{
		if (pvpgamestate == PVPGameState.ArmyAssignmentSetUp || pvpgamestate == PVPGameState.ArmyAssignment)
		{
			if (pvpgamestate == PVPGameState.ArmyAssignmentSetUp)
			{
				pvpgamestate = PVPGameState.ArmyAssignment;
				pvpbarmyassignmentmanager = new PVP_ArmyAssignmentManager(player, IsBoatArmy: true, ref hsdata);
			}
			bool PressedBack = false;
			bool IsComplete_GoToNextPhase = false;
			pvpbarmyassignmentmanager.UpdatePVP_ArmyAssignmentManager(player, DeltaTime, hsdata, out PressedBack, out IsComplete_GoToNextPhase);
			if (PressedBack)
			{
				Game1.screenfade.BeginFade(FadeToBlack: true);
				Game1.nextgamestate = GameState.Menu;
				MenuManager.ForceBackToRouteSelect = true;
			}
			if (IsComplete_GoToNextPhase)
			{
				pvpgamestate = PVPGameState.PickOponentSetUp;
			}
		}
		if (pvpgamestate == PVPGameState.PickOponentSetUp || pvpgamestate == PVPGameState.PickOponent)
		{
			if (pvpgamestate == PVPGameState.PickOponentSetUp)
			{
				pvpgamestate = PVPGameState.PickOponent;
				opponentpickermanager = new OpponentPickerManagee(persistentnetworkmanager, player);
			}
			bool GoBackToArmySelect = false;
			bool GoBackDueToError;
			bool flag = opponentpickermanager.UpdateOpponentPickerManager(player, DeltaTime, persistentnetworkmanager, out GoBackDueToError, out GoBackToArmySelect);
			if (GoBackDueToError)
			{
				pvpgamestate = PVPGameState.PickOponentSetUp;
			}
			else if (GoBackToArmySelect)
			{
				pvpgamestate = PVPGameState.ArmyAssignmentSetUp;
			}
			else if (flag)
			{
				pvpgamestate = PVPGameState.ShowingBattleSetUp;
				Gpgs_Battle.StartedAPVPBattle(OponentManager.IsBattlingFriend, player);
				player.stats.PVPBattlesTotal++;
			}
		}
		if (pvpgamestate != PVPGameState.ShowingBattleSetUp || OponentManager.currentoponent.CheckForIsThisANemesisBattle(player.socialData.GetThisUID(SocialType.Vikings_UID, out var _)))
		{
		}
		if (pvpgamestate == PVPGameState.ShowingBattle || pvpgamestate == PVPGameState.ShowingBattleSetUp)
		{
			if (battlescreenmanager.IsNemesisBattle)
			{
				Nemesisbattlemanager.UpdateNemesisBattleManager(DeltaTime, battlescreenmanager.armyboatandbattlemanager, beachenvironment, player);
			}
			if (pvpgamestate == PVPGameState.ShowingBattleSetUp)
			{
				PlayerBoatData mostRecentlySelectedBoatData = player.boatdatamanager.GetMostRecentlySelectedBoatData();
				player.playerarmy.FullyVallidatePVPArmyForPlayer(player, mostRecentlySelectedBoatData.SeatsBuilt, BoatCosts.GetMaximumSeatsForThisBoat(mostRecentlySelectedBoatData.ThisBoatType));
				OponentManager.currentoponent.GetPVPArmy();
				battlescreenmanager.PlayerCompletedCharacterSelect_ActivateBoatNow(player);
				battlescreenmanager.StartBattle(player);
				if (battlescreenmanager.IsNemesisBattle)
				{
					player.pvp_ticketsystem.PVPBattleStarted_SetTime(PlayerWonButBotNothing: false, WasNemesis: true, WasDraw: false, player, IsPostBattle: true);
					Nemesisbattlemanager = new NemesisBattleManager(player);
					PVPLossHandling.HandleNemesis(player);
				}
				pvpgamestate = PVPGameState.ShowingBattle;
			}
			bool StartDetonatingLootNow;
			bool flag2 = battlescreenmanager.UpdatebattleScreenManager(DeltaTime, player, out StartDetonatingLootNow);
			if (battlescreenmanager.armyboatandbattlemanager.BattleWasCompleted && !HasSentResultToServer)
			{
				PVP_INVENTORYORDER inventoryorder_Atomic;
				PVP_INVENTORYORDER gachaGenToInventoryOrder = PVP_SeralizationHandler.GetGachaGenToInventoryOrder(battlescreenmanager.armyboatandbattlemanager.gachagen, out inventoryorder_Atomic);
				int offsetValueToHelpResetServer = 0;
				if (FlagSettings.UseServerBattleCounterCleanUp && OponentManager.currentoponent.ExtraValuesForServerScrewUpsWhereValueIsUnderZeroForBattleCount != null)
				{
					offsetValueToHelpResetServer = OponentManager.currentoponent.ExtraValuesForServerScrewUpsWhereValueIsUnderZeroForBattleCount[(int)inventoryorder_Atomic];
				}
				if (!battlescreenmanager.armyboatandbattlemanager.WasADraw)
				{
					PVP_AllyTax = 0;
					persistentnetworkmanager.networkpvpManager.UpdloadVictory_OrLoss(OponentManager.currentoponent.Viking_UID, inventoryorder_Atomic, battlescreenmanager.armyboatandbattlemanager.PlayerWonBattle, player.socialData.GetMainDisplayName(), player, battlescreenmanager.armyboatandbattlemanager.gachagen.PVPDropCount, offsetValueToHelpResetServer);
					if (battlescreenmanager.armyboatandbattlemanager.PlayerWonBattle)
					{
						int num = battlescreenmanager.armyboatandbattlemanager.gachagen.PVPDropCount;
						if (player.playerpvpinfo.HasAlly)
						{
							float num2 = 1f - Game1.PVP_AllyRed;
							if (num2 > 1f)
							{
								num2 = 0.3f;
							}
							num = (int)Math.Ceiling((float)num * num2);
							PVP_AllyTax = battlescreenmanager.armyboatandbattlemanager.gachagen.PVPDropCount - num;
						}
						player.inventory.GiveLootToPlayer(LootTypes.GetPVPDropToLootType(battlescreenmanager.armyboatandbattlemanager.gachagen.pvpdrop), num, player.pvp_ticketsystem, PCSource.Soft_PVP_Battle);
					}
				}
				else
				{
					player.playerpvpinfo.AddLocalBattleResult(OponentManager.currentoponent.Viking_UID, Win: false, Draw: true, Nemesis: false, OponentManager.currentoponent.DisplayName);
				}
				HasSentResultToServer = true;
			}
			if (StartDetonatingLootNow)
			{
				beachenvironment.lootvaultmanager.StartDetonationNow(battlescreenmanager.armyboatandbattlemanager.gachagen.pvpdrop, DeltaTime);
			}
			if (flag2 && !Exiting)
			{
				Game1.nextgamestate = GameState.MenuSetUp;
				Exiting = true;
				Game1.screenfade.BeginFade(FadeToBlack: true);
			}
		}
		else if (battlescreenmanager.BoatIsActive)
		{
			battlescreenmanager.armyboatandbattlemanager.UpdateArmyBoatAndBattleManager(DeltaTime);
		}
		beachenvironment.UpdateBeachEnvironmentManager(DeltaTime, player);
	}

	public void DrawPVPManager(SpriteBatch pointspritebatch)
	{
		beachenvironment.DrawBeachEnvironmentManager(pointspritebatch, IsWithBarricade: false);
		if (pvpgamestate == PVPGameState.PickOponent)
		{
			opponentpickermanager.DrawOpponentPickerManagee(pointspritebatch);
		}
		if (pvpgamestate == PVPGameState.ArmyAssignment)
		{
			pvpbarmyassignmentmanager.DrawPVP_ArmyAssignmentManager(pointspritebatch);
		}
		if (battlescreenmanager.IsNemesisBattle && Nemesisbattlemanager != null)
		{
			Nemesisbattlemanager.PreDrawNemesisBattleManager(pointspritebatch);
		}
		battlescreenmanager.DrawbattleScreenManager(pointspritebatch);
		if (battlescreenmanager.IsNemesisBattle && Nemesisbattlemanager != null)
		{
			Nemesisbattlemanager.DrawNemesisBattleManager(pointspritebatch);
		}
	}
}
