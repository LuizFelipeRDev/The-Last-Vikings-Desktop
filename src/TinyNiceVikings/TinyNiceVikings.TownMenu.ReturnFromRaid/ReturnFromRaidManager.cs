using Microsoft.Xna.Framework.Graphics;
using TinyNiceVikings.Annalytics.Flurry;
using TinyNiceVikings.BeachBattle;
using TinyNiceVikings.Game;
using TinyNiceVikings.Game.GameBoat.BoatArmy;
using TinyNiceVikings.Game.Tutorial;
using TinyNiceVikings.HeroInfo;
using TinyNiceVikings.TownMenu.ReturnFromRaid.AdviceTip;
using TinyNiceVikings.TownMenu.ReturnFromRaid.EventResults;
using TinyNiceVikings.TownMenu.ReturnFromRaid.HeroXPView;
using TinyNiceVikings.TownMenu.ReturnFromRaid.LB_PowerUnlocked;
using TinyNiceVikings.TownMenu.ReturnFromRaid.NewHeroFoundView;
using TinyNiceVikings.TownMenu.ReturnFromRaid.NewRelicView;
using TinyNiceVikings.TownMenu.ReturnFromRaid.NewWeaponView;
using TinyNiceVikings.TownMenu.ReturnFromRaid.RecruitsLostOrGained;
using TinyNiceVikings.TownMenu.ReturnFromRaid.newSeatOrBoatAffordable;
using TinyNiceVikings.TownMenu.RoutePicker;
using TinyNiceVikings.TownMenu.UIComponents;
using TinyNiceVikings.TownMenu.World;
using TinyNiceVikings.VikingCharacters;
using TinyNiceVikings.VikingCharacters.VillagePeople.PierGuy;

namespace TinyNiceVikings.TownMenu.ReturnFromRaid;

internal class ReturnFromRaidManager
{
	private EventResultsManager eventresultsmanager;

	private LB_PowerReveal powerreveal;

	private RETURNFROMRAID_STATE returnfromraidstate;

	private NewRelicViewManager newrelicviewmanager;

	private NewWeaponViewManager newweaponmanager;

	private HeroXPViewManager heroxpviewmanager;

	private NewHeroFoundViewManager newheroviewmanager;

	private RecruitsLostOrGainedManager recruitslostmanager;

	private bool HasSetGameOverFlag;

	private NewSeatOrBoatAvailableManager newseatofBoatAvailableManager;

	private bool ForceExit;

	public ReturnFromRaidManager(Player player)
	{
		HasSetGameOverFlag = false;
		MenuPositionHandler.BlockMenuDrag = true;
		returnfromraidstate = RETURNFROMRAID_STATE.NewRelicSetUp;
		ForceExit = false;
		PierGuy.BlockTalking = true;
		if (RouteSelectionManager.currentlyselectedRoute == Route.SinglePlayerGame)
		{
			if (Game1.IsPlayingLandBattle)
			{
				OnEndStage.PlayerFinishedLandBattle();
				powerreveal = new LB_PowerReveal(player);
				if (powerreveal.WillShow)
				{
					returnfromraidstate = RETURNFROMRAID_STATE.Frame_NewLBPower;
				}
			}
			else
			{
				if (!GaneOverHandler.PlayerLostSinglePlayerGame)
				{
					player.annalyicsSaveFlags.WonSeaBattle(WaveWrapManager.CurrentWave, (int)BeachBattleManager.townnameUnderAttack, player);
				}
				OnEndStage.PlayerFinishedOceanStage(player);
			}
		}
		if (RouteSelectionManager.currentlyselectedRoute == Route.MultiPlayer)
		{
			OnFinishPVP.DoFinishPVP(player);
		}
		player.annalyicsSaveFlags.TappedLootComplete(player);
		if (GameTutorialChecker.GameTutorialState == GameTutorialState.SelectFirstPortToBattle)
		{
			GameTutorialChecker.DeactivateTutorial(player);
		}
		if (RouteSelectionManager.currentlyselectedRoute == Route.WorldBoss)
		{
			eventresultsmanager = new EventResultsManager(player);
			returnfromraidstate = RETURNFROMRAID_STATE.EventsResults;
		}
	}

	private void GoToNextStateFromnewRelic(Player player)
	{
		if (player.herostatusinfo.HasNewHeroToTransfer())
		{
			returnfromraidstate = RETURNFROMRAID_STATE.newHeroSetUp;
		}
		else if (player.inventory.weaponsInventory.DoesPlayerHaveWeaponToTranfer())
		{
			returnfromraidstate = RETURNFROMRAID_STATE.NewWeaponSetUp;
		}
		else
		{
			GoToNextStateFromNewHero(player);
		}
	}

	private void GoToNextStateFromNewHero(Player player)
	{
		bool flag = true;
		bool flag2 = false;
		if (RouteSelectionManager.currentlyselectedRoute == Route.MultiPlayer && ((!player.livestats.WasNemesisLoss && !player.livestats.WasPVPLoss) || player.livestats.WasPVPDraw))
		{
			flag2 = true;
		}
		if ((!flag2 && RaidCharacterManager.ArmyUnitsAtStartOfBattle != RaidCharacterManager.ArmyUnitsAlive) || RaidCharacterManager.RecruitGachaCount > 0 || flag)
		{
			returnfromraidstate = RETURNFROMRAID_STATE.RecruitsLostOrGained_SetUp;
		}
		else if (player.inventory.weaponsInventory.DoesPlayerHaveWeaponToTranfer())
		{
			returnfromraidstate = RETURNFROMRAID_STATE.NewWeaponSetUp;
		}
		else
		{
			returnfromraidstate = RETURNFROMRAID_STATE.HeroXPSetUp;
		}
	}

	private void GoToNextStateFromRecruits(Player player)
	{
		if (player.inventory.weaponsInventory.DoesPlayerHaveWeaponToTranfer())
		{
			returnfromraidstate = RETURNFROMRAID_STATE.NewWeaponSetUp;
		}
		else
		{
			returnfromraidstate = RETURNFROMRAID_STATE.HeroXPSetUp;
		}
	}

	private void GoToNextStateFromWeapon(Player player)
	{
		returnfromraidstate = RETURNFROMRAID_STATE.HeroXPSetUp;
	}

	private void GoToNextStateFromHeroXPView(Player player)
	{
		returnfromraidstate = RETURNFROMRAID_STATE.NewSeatorBoatAffordableSetUp;
		ForceExit = true;
	}

	private void GoToNextStateFromHBoatSeats(Player player)
	{
		returnfromraidstate = RETURNFROMRAID_STATE.NewSeatorBoatAffordableSetUp;
	}

	public bool UpdateReturnFromRaidManager(float DeltaTime, Player player, WorldCharacterManager worldcharactermanager, HSData hsdata)
	{
		bool flag = false;
		if (returnfromraidstate == RETURNFROMRAID_STATE.Frame_NewLBPower)
		{
			flag = powerreveal.UpdateLB_PowerReveal(DeltaTime, player);
			if (flag)
			{
				flag = false;
				returnfromraidstate = RETURNFROMRAID_STATE.NewRelicSetUp;
			}
		}
		if (returnfromraidstate == RETURNFROMRAID_STATE.EventsResults)
		{
			flag = eventresultsmanager.UpdateEventResultsManager(DeltaTime, player);
		}
		else if (GaneOverHandler.PlayerLostSinglePlayerGame && !HasSetGameOverFlag)
		{
			HasSetGameOverFlag = true;
			bool flag2 = false;
			if (RouteSelectionManager.currentlyselectedRoute == Route.MultiPlayer && ((!player.livestats.WasNemesisLoss && !player.livestats.WasPVPLoss) || player.livestats.WasPVPDraw))
			{
				flag2 = true;
			}
			if ((!flag2 && RaidCharacterManager.ArmyUnitsAtStartOfBattle != RaidCharacterManager.ArmyUnitsAlive) || RaidCharacterManager.RecruitGachaCount > 0)
			{
				returnfromraidstate = RETURNFROMRAID_STATE.RecruitsLostOrGained_SetUp;
			}
			else
			{
				ForceExit = true;
			}
		}
		if (!ForceExit && returnfromraidstate != RETURNFROMRAID_STATE.EventsResults)
		{
			if (returnfromraidstate == RETURNFROMRAID_STATE.NewRelicSetUp || returnfromraidstate == RETURNFROMRAID_STATE.newRelic)
			{
				if (returnfromraidstate == RETURNFROMRAID_STATE.NewRelicSetUp)
				{
					if (TrophyCollection.NewRelicWasTakenThisRound)
					{
						returnfromraidstate = RETURNFROMRAID_STATE.newRelic;
						newrelicviewmanager = new NewRelicViewManager(player);
					}
					else
					{
						GoToNextStateFromnewRelic(player);
					}
				}
				if (returnfromraidstate == RETURNFROMRAID_STATE.newRelic)
				{
					newrelicviewmanager.UpdateNewRelicViewManager(DeltaTime, out var IsComplete, player, ref hsdata);
					if (IsComplete)
					{
						player.trophy_andworldprogress.GiveRelicNow(WaveWrapManager.CurrentWave, player.stats);
						player.stam.VallidateGameStam(player);
						GoToNextStateFromnewRelic(player);
						player.annalyicsSaveFlags.ClickedThroughResultsScreen_Relic();
					}
				}
			}
			if (returnfromraidstate == RETURNFROMRAID_STATE.RecruitsLost || returnfromraidstate == RETURNFROMRAID_STATE.RecruitsLostOrGained_SetUp)
			{
				if (returnfromraidstate == RETURNFROMRAID_STATE.RecruitsLostOrGained_SetUp)
				{
					recruitslostmanager = new RecruitsLostOrGainedManager(player);
					returnfromraidstate = RETURNFROMRAID_STATE.RecruitsLost;
				}
				if (recruitslostmanager.UpdateRecruitsLostOrGainedManager(DeltaTime, player))
				{
					player.annalyicsSaveFlags.ClickedThroughResultsScreen_Army();
					if (GaneOverHandler.PlayerLostSinglePlayerGame)
					{
						ForceExit = true;
					}
					else
					{
						GoToNextStateFromRecruits(player);
					}
				}
			}
			if (returnfromraidstate == RETURNFROMRAID_STATE.NewWeaponSetUp || returnfromraidstate == RETURNFROMRAID_STATE.NewWeapon)
			{
				if (returnfromraidstate == RETURNFROMRAID_STATE.NewWeaponSetUp)
				{
					newweaponmanager = new NewWeaponViewManager(player);
					returnfromraidstate = RETURNFROMRAID_STATE.NewWeapon;
				}
				if (newweaponmanager.UpdateNewWeaponViewManager(DeltaTime, player))
				{
					player.inventory.weaponsInventory.ConfirmTransferWeaponsFromtempGachaListToPermanent(player);
					GoToNextStateFromWeapon(player);
				}
			}
			if (returnfromraidstate == RETURNFROMRAID_STATE.NewHero || returnfromraidstate == RETURNFROMRAID_STATE.newHeroSetUp)
			{
				if (returnfromraidstate == RETURNFROMRAID_STATE.newHeroSetUp)
				{
					newheroviewmanager = new NewHeroFoundViewManager(player, hsdata);
					returnfromraidstate = RETURNFROMRAID_STATE.NewHero;
				}
				if (newheroviewmanager.UpdateNewHeroFoundViewManager(DeltaTime, player))
				{
					GoToNextStateFromNewHero(player);
				}
			}
			if (returnfromraidstate == RETURNFROMRAID_STATE.HeroXPSetUp || returnfromraidstate == RETURNFROMRAID_STATE.HeroXP)
			{
				if (returnfromraidstate == RETURNFROMRAID_STATE.HeroXPSetUp)
				{
					if (RouteSelectionManager.currentlyselectedRoute == Route.MultiPlayer || RouteSelectionManager.currentlyselectedRoute == Route.Mercenaries || (RouteSelectionManager.currentlyselectedRoute == Route.SinglePlayerGame && Game1.IsPlayingLandBattle))
					{
						GoToNextStateFromHeroXPView(player);
					}
					else
					{
						heroxpviewmanager = new HeroXPViewManager(player);
						returnfromraidstate = RETURNFROMRAID_STATE.HeroXP;
					}
				}
				if (returnfromraidstate == RETURNFROMRAID_STATE.HeroXP && heroxpviewmanager.UpdateHeroXPViewManager(DeltaTime, player))
				{
					GoToNextStateFromHeroXPView(player);
					player.annalyicsSaveFlags.ClickedThroughResultsScreen_XP();
				}
			}
			if (returnfromraidstate == RETURNFROMRAID_STATE.NewSeatOrBoatAffordable || returnfromraidstate == RETURNFROMRAID_STATE.NewSeatorBoatAffordableSetUp)
			{
				if (returnfromraidstate == RETURNFROMRAID_STATE.NewSeatorBoatAffordableSetUp)
				{
					newseatofBoatAvailableManager = new NewSeatOrBoatAvailableManager();
				}
				if (!newseatofBoatAvailableManager.UpdatenewSeatOrBoatAvailableManager())
				{
				}
			}
		}
		player.inputmap.ConsumBackButton();
		if (flag || ForceExit)
		{
			MenuPositionHandler.BlockMenuDrag = false;
			flag = true;
			PierGuy.BlockTalking = false;
			worldcharactermanager.SetNewLocation(MenuState.PierAfterReturnFromBattle_UsedForSettingHeroLocationOnly, player);
			TownUIManager.shortcuts.SetUpShortCutManagerAfterRewards(player);
			AdviceTipManager.CheckMessages(player);
		}
		return flag;
	}

	public void DrawReturnFromRaidManager(SpriteBatch pointspritebatch, Player player)
	{
		switch (returnfromraidstate)
		{
		case RETURNFROMRAID_STATE.Frame_NewLBPower:
			powerreveal.DrawLB_PowerReveal(pointspritebatch);
			break;
		case RETURNFROMRAID_STATE.newRelic:
			newrelicviewmanager.DrawNewRelicViewManager(pointspritebatch, player);
			break;
		case RETURNFROMRAID_STATE.NewWeapon:
			newweaponmanager.DrawNewWeaponViewManager(pointspritebatch);
			break;
		case RETURNFROMRAID_STATE.HeroXP:
			heroxpviewmanager.DrawHeroXPViewManager(pointspritebatch);
			break;
		case RETURNFROMRAID_STATE.NewHero:
			newheroviewmanager.DrawNewHeroFoundViewManager(pointspritebatch);
			break;
		case RETURNFROMRAID_STATE.NewSeatOrBoatAffordable:
			newseatofBoatAvailableManager.DrawnewSeatOrBoatAvailableManager();
			break;
		case RETURNFROMRAID_STATE.RecruitsLost:
			recruitslostmanager.DrawRecruitsLostOrGainedManager(pointspritebatch);
			break;
		case RETURNFROMRAID_STATE.EventsResults:
			eventresultsmanager.DrawEventResultsManager(pointspritebatch);
			break;
		}
	}
}
