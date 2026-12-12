using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using SEngine;
using SEngine.Input;
using Spring.Comms;
using TinyNiceVikings.Audio;
using TinyNiceVikings.Events.CurrentEvent;
using TinyNiceVikings.Events.OfflineEvents;
using TinyNiceVikings.HeroInfo;
using TinyNiceVikings.Iap;
using TinyNiceVikings.MessageDisplaySystem;
using TinyNiceVikings.Network;
using TinyNiceVikings.Network.Messages.MessageTypes;
using TinyNiceVikings.PremiumCurrency;
using TinyNiceVikings.TownMenu.BoatYard;
using TinyNiceVikings.TownMenu.CampFire;
using TinyNiceVikings.TownMenu.CampFire.CampFireStatue;
using TinyNiceVikings.TownMenu.ConfirmQuitPanel;
using TinyNiceVikings.TownMenu.Dailies;
using TinyNiceVikings.TownMenu.MainMenu;
using TinyNiceVikings.TownMenu.MapViewer;
using TinyNiceVikings.TownMenu.MercenaryGacha;
using TinyNiceVikings.TownMenu.MessageDisplay;
using TinyNiceVikings.TownMenu.MissionDeatils;
using TinyNiceVikings.TownMenu.Options;
using TinyNiceVikings.TownMenu.Pier;
using TinyNiceVikings.TownMenu.Recruitment;
using TinyNiceVikings.TownMenu.ReturnFromRaid;
using TinyNiceVikings.TownMenu.RoutePicker;
using TinyNiceVikings.TownMenu.SeasonalEvents;
using TinyNiceVikings.TownMenu.ShortCuts;
using TinyNiceVikings.TownMenu.TitleScreen;
using TinyNiceVikings.TownMenu.UIComponents;
using TinyNiceVikings.TownMenu.Vault;
using TinyNiceVikings.TownMenu.World;
using TinyNiceVikings.TutorialSystem;
using TinyNiceVikings.TutorialSystem.TownMenuTutorial;
using TinyNiceVikings.VikingCharacters;
using TinyNiceVikings.VikingCharacters.CharacterManager.ShopKeepers;

namespace TinyNiceVikings.TownMenu;

internal class MenuManager
{
	private Vector2 BoatPositionInWorldSpace;

	internal static WorldManager_Menu worldmanager;

	private menuStateManager menustatemanager;

	private TitleScreenManager titlescreenmanager;

	private MainMenuManager mainmenumanager;

	private WorldCharacterManager worldcharactermanager;

	private PierManager piermanager;

	private RecruitmanetManager recruitmentmanager;

	private BoatYardManager boatyardmanager;

	private TownTutorialManager towntutorialmanager;

	private RouteSelectionManager routeselectionmanager;

	private MapViewManager mapviewmanager;

	private OptionsManager optionsmanager;

	internal static LootVaultManager lootvaultmanager;

	internal static VillagePeopleManager villagepeoplemanager;

	private MercenaryViewManager mercenaryviewmanager;

	private TownUIManager townuimanager;

	private ReturnFromRaidManager returnfromraidmanager;

	private MissionDetailsManager missiondetailsmanager;

	private DailiesManager dailiesmanager;

	private DuringMenuMessageDisplayManager messagedisplaypopup;

	internal static bool BlockReturnFromRaid;

	internal static bool ForceBackToRouteSelect = false;

	internal static bool QuickLinkActivated = false;

	private static ConfirmQuitPanelManager quitegamemanager;

	public MenuManager(TouchInput touchinput, Player player, EventHolder eventholder)
	{
		CheckCNY(player);
		if (quitegamemanager == null)
		{
			quitegamemanager = new ConfirmQuitPanelManager();
		}
		Player_SpringCentreManager.DoSignInCheck = true;
		player.checkInSystem.CheckForNewDay(player);
		messagedisplaypopup = new DuringMenuMessageDisplayManager();
		villagepeoplemanager = new VillagePeopleManager();
		towntutorialmanager = new TownTutorialManager();
		MenuCameraManager.SetZoomOriginForMenu();
		player.socialData.CheckHasAccountToRegisterWithServer();
		worldcharactermanager = new WorldCharacterManager(player);
		if (worldmanager == null)
		{
			worldmanager = new WorldManager_Menu(player);
		}
		else
		{
			worldmanager.ResetArmy(player);
		}
		if (player.petinventory.HasSomething(player) && player.petinventory.IsShopOpen(player))
		{
			HintManager.ShowHintAbovePetShop = true;
		}
		else
		{
			HintManager.ShowHintAbovePetShop = false;
		}
		Game1.ClsCLR.SetAllColours(0f, 0f, 0f);
		townuimanager = new TownUIManager(player);
		if (Game1.Previousnextgamestate == GameState.SplashScreen || Game1.Previousnextgamestate == GameState.IntroCutScene)
		{
			menuStateManager.menustate = MenuState.TitleSetUp;
			MusicManager.playsong(SongTitle.IntroTrack, ref Game1.MusicMngr, restart: false);
			MenuCameraManager.SetCameraForLogoScreen();
		}
		else
		{
			menuStateManager.menustate = MenuState.PierSetUp;
			MenuCameraManager.SetCameraForVikingsReturningToPier();
			if (RouteSelectionManager.currentlyselectedRoute == Route.Mercenaries || BlockReturnFromRaid)
			{
				BlockReturnFromRaid = false;
			}
			else
			{
				PierManager.ReturningFromRaid = true;
			}
			MusicManager.playsong(SongTitle.RandomMenu, ref Game1.MusicMngr, restart: true);
			player.SaveThisPlayer();
		}
		HintManager.CheckHints(player);
		Game1.gamestate = GameState.Menu;
		menustatemanager = new menuStateManager(touchinput, player);
		if (CampStatueChecker.CheckForNewStatueUpdate(player))
		{
			CampFireStatueManager.RebuildStatueNow = true;
		}
		if (Game1.iapmanager == null)
		{
			Game1.iapmanager = new IAPManager();
		}
		Game1.iapmanager.TryToGetUncosumedIAP_AndroidOnly();
		if (player.worldbossstatus != null)
		{
			player.worldbossstatus.CheckForDelete();
		}
	}

	private void CheckSongKran(Player player)
	{
		if (!GameFlags.UsingIdleGame || DateTime.Now.Month != 4 || DateTime.Now.Day >= 19 || DateTime.Now.Day > 8)
		{
		}
		if (GameFlags.IsSongkran && !GameFlags.HasShownSongkranMessage)
		{
			GameFlags.HasShownSongkranMessage = true;
			List<string> list = new List<string>();
			list.Add("IT'S TIME FOR SONGKRAN! THE MOST EPIC FESTIVAL OF THE THAI CALENDAR!");
			list.Add("CELEBRATE WITH US BY FINDING ALL THE BUCKETS OF WATER IN THE TOWN TO UNLOCK EXTRA REWARDS!");
			list.Add("THE MOON HAS ALWAYS BEEN IN THE SkY ABOVE OUR TOWN, BUT WITH THE THAI NEW YEAR UPON US, ODIN SAW FIT TO BRING THE SUN FOR THE NEXT TEN DAYS!");
			MessageBase_GeneralAnnouncement messageToAdd = new MessageBase_GeneralAnnouncement(list, "SONGKRAN FESTIVAL!");
			PendingMessages.AddNewmessage(messageToAdd, player);
		}
	}

	private void CheckCNY(Player player)
	{
		if (!GameFlags.UsingIdleGame || DateTime.Now.Month != 4 || DateTime.Now.Day >= 19 || DateTime.Now.Day > 8)
		{
		}
		if (GameFlags.IsCNY && !GameFlags.HasShownCNY && !GameFlags.IsValentines)
		{
			GameFlags.HasShownCNY = true;
			List<string> list = new List<string>();
			list.Add("IT'S CHINESE NEW YEAR!");
			list.Add("LET'S CELEBRATE THE YEAR OF THE ROOSTER TOGETHER!~~GONG XI FA CAI!");
			list.Add("TO CELEBRATE, WE ARE RUNNING SALES ON PREMIUM ITEMS!~~CHECK OUT THE STORE TO SEE THE CURRENT PRICES!");
			MessageBase_GeneralAnnouncement messageToAdd = new MessageBase_GeneralAnnouncement(list, "CHINESE NEW YEAR!");
			PendingMessages.AddNewmessage(messageToAdd, player);
		}
		if (GameFlags.IsCNYTwo && !GameFlags.HasShownCNY && !GameFlags.IsValentines)
		{
			GameFlags.HasShownCNY = true;
			List<string> list2 = new List<string>();
			list2.Add("IT'S CHINESE NEW YEAR!");
			list2.Add("LET'S CELEBRATE THE YEAR OF THE DOG TOGETHER!~~GONG XI FA CAI!");
			list2.Add("TO CELEBRATE, WE ARE RUNNING SALES ON PREMIUM ITEMS!~~CHECK OUT THE STORE TO SEE THE CURRENT PRICES!");
			MessageBase_GeneralAnnouncement messageToAdd2 = new MessageBase_GeneralAnnouncement(list2, "CHINESE NEW YEAR!");
			PendingMessages.AddNewmessage(messageToAdd2, player);
		}
		else if (!GameFlags.HasShownCNY && GameFlags.IsValentines)
		{
			GameFlags.HasShownCNY = true;
			List<string> list3 = new List<string>();
			list3.Add("HAPPY VALENTINES! Us VIKINGS LOVE VALENTINES!");
			list3.Add("HELP US CELEBRATE BY VISITING MARIA AND COLO TO COLLECT TOKENS FOR A NEW EXCLUSIVE PET, OR EXPLORE THE TOWN FOR SWEET SWEET CHOCOLATE! PREPARE TO FIRE ROSES AND HEARTS AT YOUR ENEMIES, AND DISCOVER THE EMOTIONAL SIDE OF THE TOWN'S INHABITANTS!");
			list3.Add("IF YOU WANT TO SEND A PERSONAL MESSAGE OF LOVE TO SOMEONE, EMAIL US THEIR FREIND CODE AND WHAT YOU WANT TO SAY, THEN WE WILL SEND THE MESSAGE TO THEM IN THE GAME ON THE 14TH! CONTACT US AT SUPPORT@SPRINGLOADEDSOFTWARE.COM");
			MessageBase_GeneralAnnouncement messageToAdd3 = new MessageBase_GeneralAnnouncement(list3, "Happy Valentines");
			PendingMessages.AddNewmessage(messageToAdd3, player);
		}
		else if (!GameFlags.HasShownEaster && GameFlags.IsEaster)
		{
			GameFlags.HasShownEaster = true;
			List<string> list4 = new List<string>();
			list4.Add("HAPPY EASTER");
			list4.Add("ITS THAT TIME OF YEAR WHEN WE EAT TO MUCH CHOCOLATE AND GO HUNTING FOR EGGS!");
			list4.Add("TO CELEBRATE THE OCCASION, OUR LAND WARRIORS HAVE BEEN GIVEN ANIMAL COMPANIONS!");
			MessageBase_GeneralAnnouncement messageToAdd4 = new MessageBase_GeneralAnnouncement(list4, "Happy Valentines");
			PendingMessages.AddNewmessage(messageToAdd4, player);
		}
	}

	public void UpdteMenuManager(ref float DeltaTime, ref Player player, PersistentNetworkManager persistentnetworkmanager, ref EventHolder eventholder, ref OfflineEventScheduler offlineeventscheduler, ref HSData hsdata)
	{
		quitegamemanager.UpdateConfirmQuitPanelManager(ref DeltaTime, player);
		if (QuickLinkActivated)
		{
			QuickLinkActivated = false;
			KillSechOnTownFolk.KillSpeech(mainmenumanager, piermanager, recruitmentmanager, boatyardmanager, optionsmanager, lootvaultmanager);
			if (piermanager != null)
			{
				piermanager.KillSpeech();
			}
		}
		if (menuStateManager.menustate != menuStateManager.lastmenustate && TownMenuTutorialChecker.CheckForTutorial(menuStateManager.menustate, player))
		{
			towntutorialmanager = new TownTutorialManager();
		}
		SeasonalReward.UpdateSeasonalReward(player, DeltaTime);
		if (towntutorialmanager != null)
		{
			towntutorialmanager.UpdateTownTutorialManager(DeltaTime, player.player.touchinput, player);
		}
		if (PendingMessages.WaitingToDisplayNormalPriorityMessage && !PendingMessages.WaitingToDisplayInstantlyImportantMessage && !DuringMenuMessageDisplayManager.MessagePopUpIsActive && !Game1.screenfade.FadeActive && !Game1.BlockTownMessages)
		{
			messagedisplaypopup.ActivateMessage(player, persistentnetworkmanager, hsdata);
		}
		if (DuringMenuMessageDisplayManager.MessagePopUpIsActive && messagedisplaypopup != null)
		{
			messagedisplaypopup.UpdateMessage(player, DeltaTime);
		}
		townuimanager.UpdateTownUIManager(ref DeltaTime, player);
		menustatemanager.UpdatemenuStateManager(player, DeltaTime);
		bool flag = false;
		worldmanager.UpdateWorldManager(DeltaTime, player);
		worldmanager.UpdateHeroManagerForArmy(worldcharactermanager.heromanager);
		if (menuStateManager.menustate == MenuState.TitleSetUp || menuStateManager.menustate == MenuState.Title)
		{
			if (menuStateManager.menustate == MenuState.TitleSetUp)
			{
				titlescreenmanager = new TitleScreenManager();
				flag = true;
				menuStateManager.menustate = MenuState.Title;
			}
			titlescreenmanager.UpdateTitleScreenManager(DeltaTime, player);
		}
		if (menuStateManager.menustate == MenuState.CampfireSetUp || menuStateManager.menustate == MenuState.CampFire)
		{
			if (menuStateManager.menustate == MenuState.CampfireSetUp)
			{
				mainmenumanager = new MainMenuManager(player);
				flag = true;
				ShortCutmanager.EnteredCampFireScreen();
			}
			mainmenumanager.UpdteMainMenuManager(DeltaTime, player, hsdata);
		}
		if (menuStateManager.menustate == MenuState.BoatYardSetUp || menuStateManager.menustate == MenuState.BoatYard)
		{
			if (menuStateManager.menustate == MenuState.BoatYardSetUp)
			{
				menuStateManager.menustate = MenuState.BoatYard;
				flag = true;
				boatyardmanager = new BoatYardManager(player);
			}
			boatyardmanager.UpdateBoatYardManager(player.player.touchinput, DeltaTime, player, worldcharactermanager.heromanager, worldcharactermanager);
		}
		if (menuStateManager.menustate == MenuState.Pier || menuStateManager.menustate == MenuState.PierSetUp)
		{
			if (menuStateManager.menustate == MenuState.PierSetUp)
			{
				menuStateManager.menustate = MenuState.Pier;
				flag = true;
				player.stam.GetCurrentStamina(QuickGet: false);
				piermanager = new PierManager(player);
				if (TownTutorialManager.activetowntutorial == ActiveTownTutorial.ShowMerchantForFirstTime)
				{
					towntutorialmanager = new TownTutorialManager();
				}
				worldmanager.townarmy.CanJumpIntoBoat = true;
				if (worldmanager.townarmy.aicontrollers.Count > 0 && worldmanager.townarmy.HeroOnBoard)
				{
					worldmanager.townarmy.HeroOnBoard = false;
					worldmanager.townarmy.aicontrollers.RemoveAt(0);
				}
			}
			bool PlayerInitiatedStart = false;
			bool flag2 = piermanager.UpdatePierManager(DeltaTime, player.player.touchinput, worldcharactermanager.heromanager, out PlayerInitiatedStart, ref BoatPositionInWorldSpace, player);
			if (PlayerInitiatedStart)
			{
				ShortCutmanager.InitiatedRaid();
				worldmanager.townarmy.StartLevel_PeopleJumpInToBoats(player, piermanager.boatmanager.boat);
			}
			if (flag2 && DepartureMapChecker.CheckForDisplayingDepartureMapChecker())
			{
				flag2 = false;
				menuStateManager.menustate = MenuState.RoutePickerSetUp;
				player.annalyicsSaveFlags.TappedRaid();
			}
			if (flag2 && !Game1.screenfade.FadeActive)
			{
				GoToGame(player, GoToLandBattleNow: false);
			}
			if (PierManager.ReturningFromRaid)
			{
				PierManager.ReturningFromRaid = false;
				menuStateManager.menustate = MenuState.ReturnFromRaidSetUp;
			}
		}
		if (menuStateManager.menustate == MenuState.ReturnFromRaidSetUp || menuStateManager.menustate == MenuState.ReturnFromRaid)
		{
			if (menuStateManager.menustate == MenuState.ReturnFromRaidSetUp)
			{
				menuStateManager.menustate = MenuState.ReturnFromRaid;
				returnfromraidmanager = new ReturnFromRaidManager(player);
			}
			if (returnfromraidmanager.UpdateReturnFromRaidManager(DeltaTime, player, worldcharactermanager, hsdata))
			{
				PierManager.ShowingPierFrechFromRaid = true;
				player.SaveThisPlayer();
				menuStateManager.menustate = MenuState.Pier;
				worldmanager.townarmy.CanJumpIntoBoat = true;
				if (worldmanager.townarmy.aicontrollers.Count > 0 && worldmanager.townarmy.HeroOnBoard && !worldmanager.townarmy.DontCullEric)
				{
					worldmanager.townarmy.HeroOnBoard = false;
					worldmanager.townarmy.aicontrollers.RemoveAt(0);
				}
				TownMenuTutorialChecker.CheckForPopUpTutorial(player);
			}
		}
		if (menuStateManager.menustate == MenuState.TownHub || menuStateManager.menustate == MenuState.TownHubSetUp)
		{
			if (menuStateManager.menustate == MenuState.TownHubSetUp)
			{
				menuStateManager.menustate = MenuState.TownHub;
				flag = true;
				recruitmentmanager = new RecruitmanetManager(player);
			}
			recruitmentmanager.UpdateRecruitmanetManager(player.player.touchinput, DeltaTime, player, worldcharactermanager.heromanager, worldmanager.townarmy, worldcharactermanager, worldmanager, ref hsdata);
		}
		if (menuStateManager.menustate == MenuState.OptionsSetUp || menuStateManager.menustate == MenuState.Options)
		{
			if (menuStateManager.menustate == MenuState.OptionsSetUp)
			{
				ShortCutmanager.EnterOptions();
				menuStateManager.menustate = MenuState.Options;
				flag = true;
				optionsmanager = new OptionsManager(player);
			}
			optionsmanager.UpdateOptionsManager(DeltaTime, ref player, worldcharactermanager.heromanager, worldmanager, persistentnetworkmanager);
		}
		if (menuStateManager.menustate == MenuState.RoutePickerSetUp || menuStateManager.menustate == MenuState.RoutePicker)
		{
			if (menuStateManager.menustate == MenuState.RoutePickerSetUp || ForceBackToRouteSelect)
			{
				if (ForceBackToRouteSelect)
				{
					ForceBackToRouteSelect = false;
					MenuCameraManager.SetZoomOriginForMenu();
					MenuCameraManager.SetCameraForVikingsReturningToPier();
					MenuCameraManager.ZoomOutForBoatLeavingForRaid(piermanager.boatmanager.boat);
				}
				worldcharactermanager.heromanager.StopTalking();
				routeselectionmanager = new RouteSelectionManager(player, ref eventholder);
				menuStateManager.menustate = MenuState.RoutePicker;
			}
			piermanager.UpdatePierManager(DeltaTime, player.player.touchinput, worldcharactermanager.heromanager, out var _, ref BoatPositionInWorldSpace, player);
			bool ForceNextState = false;
			bool ForceToFaceBookSignIn;
			bool flag3 = routeselectionmanager.UpdateRouteSelectionManager(DeltaTime, player.player.touchinput, player, ref ForceNextState, piermanager.boatmanager, out ForceToFaceBookSignIn, eventholder);
			if (ForceToFaceBookSignIn && SpringCommManager.Singleton.IsSessionConnected)
			{
				flag3 = false;
				TownShortcut_OverrideManager.ForceToThisMenuState = MenuState.Options;
				Sengine.TargetWorldOriginandScale.Z = 1f;
				TownShortcut_OverrideManager.ForceToFaceBook = true;
			}
			else if (ForceToFaceBookSignIn)
			{
				flag3 = false;
			}
			if (flag3 && routeselectionmanager.ExitingBackToPierView)
			{
				flag3 = false;
				piermanager.ResetFromRouteSelection(player, worldcharactermanager.heromanager);
				menuStateManager.menustate = MenuState.Pier;
			}
			if (ForceNextState)
			{
				flag3 = true;
			}
			if (flag3 && RouteSelectionManager.currentlyselectedRoute == Route.DailyCI)
			{
				flag3 = false;
				menuStateManager.menustate = MenuState.DailiesSetUp;
			}
			if (flag3 && RouteSelectionManager.currentlyselectedRoute == Route.Mission02)
			{
				flag3 = false;
				menuStateManager.menustate = MenuState.MissionDetailsViewSetUp;
			}
			if (flag3 && RouteSelectionManager.currentlyselectedRoute == Route.Mercenaries)
			{
				flag3 = false;
				menuStateManager.menustate = MenuState.MercenariesSetUp;
			}
			if (flag3 && RouteSelectionManager.currentlyselectedRoute == Route.SinglePlayerGame)
			{
				flag3 = false;
				menuStateManager.menustate = MenuState.MapViewSetUp;
			}
			if (flag3)
			{
				GoToGame(player, GoToLandBattleNow: false);
			}
		}
		if (menuStateManager.menustate == MenuState.MissionDetailsViewSetUp || menuStateManager.menustate == MenuState.MissionDetailsView)
		{
			if (menuStateManager.menustate == MenuState.MissionDetailsViewSetUp)
			{
				WaveWrapManager.SetWave(0);
				menuStateManager.menustate = MenuState.MissionDetailsView;
				missiondetailsmanager = new MissionDetailsManager();
			}
			if (missiondetailsmanager.UpdateMissionDetailsManager(DeltaTime, player))
			{
				menuStateManager.menustate = MenuState.RoutePickerSetUp;
			}
		}
		if (menuStateManager.menustate == MenuState.DailiesSetUp || menuStateManager.menustate == MenuState.Dailies)
		{
			if (menuStateManager.menustate == MenuState.DailiesSetUp)
			{
				WaveWrapManager.SetWave(0);
				dailiesmanager = new DailiesManager(player);
				menuStateManager.menustate = MenuState.Dailies;
			}
			if (dailiesmanager.UpdateDailiesManager(DeltaTime, player))
			{
				menuStateManager.menustate = MenuState.RoutePickerSetUp;
				ShortCutmanager.ExitDailyCheckIn(player);
				if (TownShortcut_OverrideManager.ForceOpenThisSubMenu == SHOPTYPE.DailyCheckIn)
				{
					TownShortcut_OverrideManager.ForceOpenThisSubMenu = SHOPTYPE.None;
				}
			}
		}
		if (menuStateManager.menustate == MenuState.MapView || menuStateManager.menustate == MenuState.MapViewSetUp)
		{
			if (menuStateManager.menustate == MenuState.MapViewSetUp)
			{
				mapviewmanager = new MapViewManager(player);
				menuStateManager.menustate = MenuState.MapView;
			}
			piermanager.UpdatePierManager(DeltaTime, player.player.touchinput, worldcharactermanager.heromanager, out var _, ref BoatPositionInWorldSpace, player);
			mapviewmanager.UpdateMapViewManager(DeltaTime, player, out var GoToGameNow, out var GoBackNow, out var GoToLandBattleNow, FlagSettings.UseNewMapScreenOverlaySummary, ref hsdata);
			if (GoToGameNow || GoToLandBattleNow)
			{
				GoToGame(player, GoToLandBattleNow);
			}
			else if (GoBackNow)
			{
				menuStateManager.menustate = MenuState.RoutePickerSetUp;
			}
		}
		bool flag4 = false;
		if (menuStateManager.menustate == MenuState.VaultSetUp || menuStateManager.menustate == MenuState.Vault)
		{
			if (menuStateManager.menustate == MenuState.VaultSetUp)
			{
				ShortCutmanager.EnterGhostVault();
				menuStateManager.menustate = MenuState.Vault;
				flag = true;
				if (lootvaultmanager == null)
				{
					lootvaultmanager = new LootVaultManager(player.inventory, player.stats, player);
					flag4 = true;
				}
				else
				{
					lootvaultmanager.SetUpResourcesTabInfo(player);
				}
				lootvaultmanager.LerpOnResourcesTab();
				ShortCutmanager.ReachedLootVault();
			}
			lootvaultmanager.UpdateLootVaultManager(DeltaTime, player);
		}
		if (lootvaultmanager != null)
		{
			if (!flag4 && LiveStats.PlayerHasEarnedOrUsedResources)
			{
				LiveStats.PlayerHasEarnedOrUsedResources = false;
				lootvaultmanager.InitLootLayoutManager(player.inventory);
				flag4 = true;
			}
			lootvaultmanager.UpdateGhostBank(DeltaTime, player);
		}
		if (menuStateManager.menustate == MenuState.Mercenaries || menuStateManager.menustate == MenuState.MercenariesSetUp)
		{
			if (menuStateManager.menustate == MenuState.MercenariesSetUp)
			{
				mercenaryviewmanager = new MercenaryViewManager(player);
				menuStateManager.menustate = MenuState.Mercenaries;
			}
			mercenaryviewmanager.UpdateMercenaryManager(DeltaTime, player);
		}
		if (flag)
		{
			worldcharactermanager.SetNewLocation(menuStateManager.menustate, player);
			KillSechOnTownFolk.KillSpeech(mainmenumanager, piermanager, recruitmentmanager, boatyardmanager, optionsmanager, lootvaultmanager);
		}
		worldcharactermanager.UpdateWorldCharacterManager(DeltaTime, player);
		if (player.inputmap.BackTapped && !PremiumCurrencyManager.PremiumOverlayactive)
		{
			player.inputmap.ConsumBackButton();
			ConfirmQuitPanelManager.ActivateQuitManager = true;
			player.player.touchinput.EmptyTouchInput(AlsoRemoveDrag: true);
		}
	}

	private void GoToGame(Player player, bool GoToLandBattleNow)
	{
		if (Game1.screenfade.FadeActive)
		{
			return;
		}
		TownUIManager.shortcuts.SetUpShortCutManagerOnStartingGameplay(player);
		Game1.screenfade.BeginFade(FadeToBlack: true);
		if (RouteSelectionManager.currentlyselectedRoute == Route.MultiPlayer)
		{
			Game1.nextgamestate = GameState.PVPRaidSetUp;
		}
		else if (RouteSelectionManager.currentlyselectedRoute == Route.WorldBoss)
		{
			Game1.nextgamestate = GameState.RaceModeSetUp;
		}
		else if (GoToLandBattleNow)
		{
			Game1.nextgamestate = GameState.LandBatttleSetUp;
			Game1.IsPlayingLandBattle = true;
			LiveStats.BarricadeJustDestroyed = false;
			if (TownTutorialManager.activetowntutorial == ActiveTownTutorial.GoToFirstLandBattle)
			{
				TownTutorialManager.DeactivateTutorial(player);
			}
		}
		else
		{
			Game1.nextgamestate = GameState.GameSetUp;
			Game1.IsPlayingLandBattle = false;
		}
	}

	public void DrawMenuManager(SpriteBatch pointspritebatch, Player player)
	{
		worldmanager.DrawWorldManager(pointspritebatch, BoatPositionInWorldSpace);
		if (menuStateManager.menustate == MenuState.Title)
		{
			titlescreenmanager.DrawTitleScreen(pointspritebatch);
		}
		if ((menuStateManager.menustate == MenuState.CampFire || menuStateManager.menustate == MenuState.Recruitment || menuStateManager.menustate == MenuState.BoatYard) && mainmenumanager != null)
		{
			mainmenumanager.DrawMainMenuManager(pointspritebatch);
		}
		if ((menuStateManager.menustate == MenuState.BoatYard || menuStateManager.menustate == MenuState.CampFire || menuStateManager.menustate == MenuState.Pier) && boatyardmanager != null)
		{
			boatyardmanager.DrawBoatYardManager(pointspritebatch);
		}
		if ((menuStateManager.menustate == MenuState.Pier || menuStateManager.menustate == MenuState.BoatYard || menuStateManager.menustate == MenuState.Mercenaries || menuStateManager.menustate == MenuState.ReturnFromRaid || menuStateManager.menustate == MenuState.MissionDetailsView) && piermanager != null)
		{
			piermanager.DrawPierManager(pointspritebatch);
		}
		if ((menuStateManager.menustate == MenuState.TownHub || menuStateManager.menustate == MenuState.CampFire || menuStateManager.menustate == MenuState.Options) && recruitmentmanager != null)
		{
			recruitmentmanager.DrawRecruitmanetManager(pointspritebatch, player);
		}
		if ((menuStateManager.menustate == MenuState.Options || menuStateManager.menustate == MenuState.TownHub || menuStateManager.menustate == MenuState.Vault) && optionsmanager != null)
		{
			optionsmanager.DrawOptionsManager(pointspritebatch);
		}
		if ((menuStateManager.menustate == MenuState.Vault || menuStateManager.menustate == MenuState.Options) && lootvaultmanager != null)
		{
			lootvaultmanager.DrawLootVaultManager(pointspritebatch);
		}
		if (menuStateManager.menustate == MenuState.Mercenaries)
		{
			mercenaryviewmanager.DrawMercenaryViewManager(pointspritebatch);
		}
		if (menuStateManager.menustate == MenuState.ReturnFromRaid)
		{
			returnfromraidmanager.DrawReturnFromRaidManager(pointspritebatch, player);
		}
		TownShopFocusManager.Draw(pointspritebatch, player);
		worldcharactermanager.DrawWorldCharacterManager(pointspritebatch);
		townuimanager.DrawTownUIManager(pointspritebatch);
		worldmanager.PostDrawWorld(pointspritebatch);
		menustatemanager.DrawmenuStateManager(pointspritebatch);
		towntutorialmanager.DrawTownTutorialManager(pointspritebatch);
		if (menuStateManager.menustate == MenuState.MissionDetailsView)
		{
			missiondetailsmanager.DrawMissionDetailsManager(pointspritebatch);
		}
		if (menuStateManager.menustate == MenuState.Dailies)
		{
			piermanager.DrawPierManager(pointspritebatch);
			dailiesmanager.DrawDailiesManager(pointspritebatch);
		}
		if (menuStateManager.menustate == MenuState.RoutePicker)
		{
			piermanager.DrawPierManager(pointspritebatch);
			routeselectionmanager.DrawRouteSelectionManager(pointspritebatch, player);
		}
		if (menuStateManager.menustate == MenuState.MapView)
		{
			piermanager.DrawPierManager(pointspritebatch);
			mapviewmanager.DrawMapViewManager(pointspritebatch, player, FlagSettings.UseNewMapScreenOverlaySummary);
		}
		if (MainMenuManager.merchantreveal != null)
		{
			MainMenuManager.merchantreveal.DrawTravellingMerchantRevealManager(pointspritebatch, mainmenumanager);
		}
		SeasonalReward.DrawReward(pointspritebatch);
		if (DuringMenuMessageDisplayManager.MessagePopUpIsActive)
		{
			messagedisplaypopup.DrawMessage(pointspritebatch);
		}
		quitegamemanager.DrawConfirmQuitPanelManager(pointspritebatch);
	}

	public void PostDrawMenuManager(SpriteBatch pointspritebatch, Player player)
	{
	}
}
