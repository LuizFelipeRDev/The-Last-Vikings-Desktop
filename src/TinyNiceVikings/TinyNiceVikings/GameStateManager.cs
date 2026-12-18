using Microsoft.Xna.Framework.Content;
using Microsoft.Xna.Framework.Graphics;
using TinyNiceVikings.Adverrtising;
using TinyNiceVikings.Adverts_Custom;
using TinyNiceVikings.Audio;
using TinyNiceVikings.BeachBattle;
using TinyNiceVikings.Events.CurrentEvent;
using TinyNiceVikings.Events.OfflineEvents;
using TinyNiceVikings.EvolutionState;
using TinyNiceVikings.ForegroundEffects;
using TinyNiceVikings.GenericUI;
using TinyNiceVikings.Game;
using TinyNiceVikings.HallOfLoot;
using TinyNiceVikings.HeroInfo;
using TinyNiceVikings.IntroCutScene;
using TinyNiceVikings.LandBattles;
using TinyNiceVikings.LandBattles.SiegeTower;
using TinyNiceVikings.LevelUpView;
using TinyNiceVikings.MessageDisplaySystem;
using TinyNiceVikings.Network;
using TinyNiceVikings.PCVersion;
using TinyNiceVikings.PVPRaid;
using TinyNiceVikings.PremiumCurrency;
using TinyNiceVikings.RaceMode;
using TinyNiceVikings.SmashFriendRelic;
using TinyNiceVikings.SplashScreen;
using TinyNiceVikings.TownMenu;
using TinyNiceVikings.TownMenu.MercenaryGacha.NewBlackHand;
using TinyNiceVikings.TownMenu.NewBoatReveal;
using TinyNiceVikings.TownMenu.ShortCuts;
using TinyNiceVikings.Utility;
using TinyNiceVikings.Vallhalla;
using TinyNiceVikings.Vallhalla.Cheat;
using TinyNiceVikings.WeaponMergeReveal;

namespace TinyNiceVikings;

internal class GameStateManager
{
	public PCVersionManager pcversionmanager;

	private HSData hsdata;

	private SmashFriendRelicManager smashfriendmanager;

	private HallOfLootManager halloflootmanager;

	private SplashManager splashmanager;

	private MenuManager menumanager;

	private GameManager gamemanager;

	private BeachBattleManager beachbattlemanager;

	private PremiumCurrencyManager premiumcurrencymanager;

	private PVPRaidManager pvpraidmanager;

	private RaceModeManager racemodemanager;

	private TunnelOfTimeManager tunneloftimemanager;

	private ForegroundEffectsManager foregroundfxmanager;

	private NewBoatRevealManager newboatrevealmanager;

	private VallhallaGameOverManager vallhalla_gameovermanager;

	private ValhallaCheatManager valhallacheatmanager;

	private WeaponMergeRevealManager mergeresultreveal;

	private LevelUpViewManager levelupviewmanager;

	private MessageDisplayManager messagedisplaymanager;

	private NewBlackHandManager BlackHandGachaManager;

	private LandBattleManager landbattlemanager;

	private IntroCutSceneManager introcutscenemanager;

	private EvolutionStateManager evolutionmanager;

	private Advert_CustomManager cutomeadvertsmanager;

	private void Function5(float DeltaTime, ref Player[] players, ref ContentManager Content, ref PersistentNetworkManager persistentnetworkmanager)
	{
		if (Game1.gamestate == GameState.SplashScreen || Game1.gamestate == GameState.SplashSetUp)
		{
			SubFunction51(DeltaTime, ref players, ref Content, ref persistentnetworkmanager);
			return;
		}
		if (Game1.gamestate == GameState.IntroCutSceneSetUp || Game1.gamestate == GameState.IntroCutScene)
		{
			SubFunction52(players, DeltaTime);
			return;
		}
		SubFunction53(players, DeltaTime);
		SubFunction53_2(players, DeltaTime);
	}

	private void SubFunction51(float DeltaTime, ref Player[] players, ref ContentManager contentmanager, ref PersistentNetworkManager persistentnetworkmanager)
	{
		if (players == null)
		{
			players = new Player[1];
			players[0] = new Player(0);
		}
		if (Game1.gamestate == GameState.SplashSetUp)
		{
			ShortCutmanager.ResetFlags();
			SiegeTowerManager.BlockLandBattleRaidButton = false;
			ShortCutmanager.lastshortcutpressed = SHORTCUT.None;
			splashmanager = new SplashManager();
			premiumcurrencymanager = new PremiumCurrencyManager();
			foregroundfxmanager = new ForegroundEffectsManager();
		}
		SubFunction51B(DeltaTime, ref players, contentmanager, ref persistentnetworkmanager);
	}

	private void SubFunction51B(float DeltaTime, ref Player[] players, ContentManager contentmanager, ref PersistentNetworkManager persistentnetworkmanager)
	{
		splashmanager.UpdateSplashManager(ref players, contentmanager, DeltaTime, ref persistentnetworkmanager);
	}

	private void SubFunction52(Player[] players, float DeltaTime)
	{
		if (Game1.gamestate == GameState.IntroCutSceneSetUp)
		{
			introcutscenemanager = new IntroCutSceneManager(players[0]);
			if (FlagSettings.ControllerSupport || FlagSettings.MouseSupport)
			{
				pcversionmanager = new PCVersionManager();
			}
		}
		if (introcutscenemanager.UpdateIntroCutSceneManager(DeltaTime, players[0]))
		{
			hsdata = new HSData();
		}
	}

	private void SubFunction53(Player[] players, float DeltaTime)
	{
		if (premiumcurrencymanager != null)
		{
			premiumcurrencymanager.UpdatePremiumCurrencyManager(DeltaTime, players[0]);
		}
	}

	private void SubFunction53_2(Player[] players, float DeltaTime)
	{
		if (foregroundfxmanager != null)
		{
			foregroundfxmanager.Update(DeltaTime);
		}
	}

	private void Function6(Player[] players, float DeltaTime, ref EventHolder eventholder, ref PersistentNetworkManager persistentnetworkmanager, ref OfflineEventScheduler offlineeventscheduler)
	{
		if ((Game1.gamestate == GameState.MenuSetUp || Game1.gamestate == GameState.Menu) && Game1.gamestate == GameState.MenuSetUp)
		{
			menumanager = new MenuManager(players[0].player.touchinput, players[0], eventholder);
			if (!players[0].receipts.RecieptsNeedVallidation)
			{
			}
		}
	}

	private void Function6b(Player[] players, float DeltaTime, ref EventHolder eventholder, ref PersistentNetworkManager persistentnetworkmanager, ref OfflineEventScheduler offlineeventscheduler)
	{
		if (Game1.gamestate == GameState.Menu)
		{
			if (menumanager == null)
			{
				menumanager = new MenuManager(players[0].player.touchinput, players[0], eventholder);
			}
			menumanager.UpdteMenuManager(ref DeltaTime, ref players[0], persistentnetworkmanager, ref eventholder, ref offlineeventscheduler, ref hsdata);
		}
	}

	private void Function7(Player[] players, float DeltaTime, ref PersistentNetworkManager persistentnetworkmanager, ref EventHolder eventholder, ContentManager Content)
	{
		if (Game1.gamestate == GameState.GameSetUp || Game1.gamestate == GameState.Game)
		{
			if (Game1.gamestate == GameState.GameSetUp)
			{
				gamemanager = new GameManager(players[0], ref eventholder, Content);
			}
			gamemanager.UpdateUpdateGameManager(DeltaTime, players[0], ref eventholder);
		}
		if (Game1.gamestate == GameState.LandBatttleSetUp || Game1.gamestate == GameState.LandBattle)
		{
			if (Game1.gamestate == GameState.LandBatttleSetUp)
			{
				landbattlemanager = new LandBattleManager(players[0]);
				Game1.gamestate = GameState.LandBattle;
			}
			landbattlemanager.UpdateLandBattleManager(DeltaTime, players[0], ref hsdata);
		}
		if (Game1.gamestate == GameState.Battle || Game1.gamestate == GameState.BattleSetUp)
		{
			if (Game1.gamestate == GameState.BattleSetUp)
			{
				beachbattlemanager = new BeachBattleManager(players[0]);
			}
			beachbattlemanager.UpdateBeachBattleManager(DeltaTime, players[0]);
		}
		if (Game1.gamestate == GameState.HallOfLootSetUp || Game1.gamestate == GameState.HallOfLoot)
		{
			if (Game1.gamestate == GameState.HallOfLootSetUp)
			{
				halloflootmanager = new HallOfLootManager(players[0]);
				Game1.gamestate = GameState.HallOfLoot;
			}
			halloflootmanager.UpdateHallOfLootManager(DeltaTime);
		}
		if (Game1.gamestate == GameState.PVPRaid || Game1.gamestate == GameState.PVPRaidSetUp)
		{
			if (Game1.gamestate == GameState.PVPRaidSetUp)
			{
				pvpraidmanager = new PVPRaidManager(players[0]);
				Game1.gamestate = GameState.PVPRaid;
			}
			pvpraidmanager.UpdatePVPManager(DeltaTime, players[0], persistentnetworkmanager, ref hsdata);
		}
		if (Game1.gamestate == GameState.RaceMode || Game1.gamestate == GameState.RaceModeSetUp)
		{
			if (Game1.gamestate == GameState.RaceModeSetUp)
			{
				racemodemanager = new RaceModeManager(players[0], eventholder);
			}
			racemodemanager.UpdateRaceModeManager(DeltaTime, players[0], eventholder);
		}
		if (Game1.gamestate == GameState.AdvertisingSetUp || Game1.gamestate == GameState.Advertising)
		{
			if (Game1.gamestate == GameState.AdvertisingSetUp)
			{
				tunneloftimemanager = new TunnelOfTimeManager();
			}
			tunneloftimemanager.UpdateTunnelOfTimeManager(DeltaTime, players[0]);
		}
		if (Game1.gamestate == GameState.BoatRevalSetUp || Game1.gamestate == GameState.BoatReveal)
		{
			if (Game1.gamestate == GameState.BoatRevalSetUp)
			{
				newboatrevealmanager = new NewBoatRevealManager(players[0]);
			}
			newboatrevealmanager.UpdateNewBoatRevealManager(DeltaTime, players[0]);
		}
		if (Game1.gamestate == GameState.Vallhalla_GameOverSetUp || Game1.gamestate == GameState.Vallhalla_GameOver)
		{
			if (Game1.gamestate == GameState.Vallhalla_GameOverSetUp)
			{
				vallhalla_gameovermanager = new VallhallaGameOverManager(players[0]);
			}
			vallhalla_gameovermanager.UpdateVallhallaGameOverManager(DeltaTime, players[0]);
		}
		if (Game1.gamestate == GameState.MergeResultRevealSetUp || Game1.gamestate == GameState.MergeResultReveal)
		{
			if (Game1.gamestate == GameState.MergeResultRevealSetUp)
			{
				mergeresultreveal = new WeaponMergeRevealManager(players[0]);
				Game1.gamestate = GameState.MergeResultReveal;
			}
			mergeresultreveal.UpdateWeaponMergeManager(players[0], DeltaTime);
		}
		if (Game1.gamestate == GameState.Valhalla_CheatSetUp || Game1.gamestate == GameState.Valhalla_Cheat)
		{
			if (Game1.gamestate == GameState.Valhalla_CheatSetUp)
			{
				valhallacheatmanager = new ValhallaCheatManager(players[0]);
			}
			valhallacheatmanager.UpdayteValhallaCheatManager(players[0]);
		}
		if (Game1.gamestate == GameState.LevelUpHeroViewSetUp || Game1.gamestate == GameState.LevelUpHeroView)
		{
			if (Game1.gamestate == GameState.LevelUpHeroViewSetUp)
			{
				Game1.gamestate = GameState.LevelUpHeroView;
				levelupviewmanager = new LevelUpViewManager(players[0]);
			}
			levelupviewmanager.UpdateLevelUpViewManager(players[0], DeltaTime);
		}
		if (Game1.gamestate == GameState.Evolution || Game1.gamestate == GameState.EvolutionSetUp)
		{
			if (Game1.gamestate == GameState.EvolutionSetUp)
			{
				Game1.gamestate = GameState.Evolution;
				evolutionmanager = new EvolutionStateManager();
			}
			evolutionmanager.UpdateEvolutionStateManager(DeltaTime, players[0]);
		}
		if (Game1.gamestate == GameState.MessageDisplaySystemSetUp || Game1.gamestate == GameState.MessageDisplaySystem)
		{
			if (Game1.gamestate == GameState.MessageDisplaySystemSetUp)
			{
				Game1.gamestate = GameState.MessageDisplaySystem;
				messagedisplaymanager = new MessageDisplayManager();
			}
			messagedisplaymanager.UpdateMessageDisplayManager(DeltaTime, players[0]);
		}
		if (Game1.gamestate == GameState.RelicSmashSetUp || Game1.gamestate == GameState.RelicSmash)
		{
			if (Game1.gamestate == GameState.RelicSmashSetUp)
			{
				smashfriendmanager = new SmashFriendRelicManager(players[0]);
				Game1.gamestate = GameState.RelicSmash;
			}
			smashfriendmanager.UpdateSmashFriendRelicManager(DeltaTime, players[0]);
		}
		if ((Game1.gamestate != GameState.BlackHandGachaScreen && Game1.gamestate != GameState.BlackHandGachaScreenSetUp) || Game1.gamestate == GameState.BlackHandGachaScreenSetUp)
		{
		}
		if (Game1.gamestate == GameState.CustomeAdvertsSetUp || Game1.gamestate == GameState.CustomAdverts)
		{
			if (Game1.gamestate == GameState.CustomeAdvertsSetUp)
			{
				Game1.gamestate = GameState.CustomAdverts;
				cutomeadvertsmanager = new Advert_CustomManager(Content);
			}
			cutomeadvertsmanager.UpdateAdvert_CustomManager(DeltaTime, players[0]);
		}
	}

	public void UpdateGameStateManager(float DeltaTime, ref Player[] players, ContentManager Content, ref PersistentNetworkManager persistentnetworkmanager, ref EventHolder eventholder, ref OfflineEventScheduler offlineeventscheduler)
	{
		KeyboardFocusManager.BeginFrame(DeltaTime);
		Game1.purchaseoverlay.UpdatePurchaseOverlay(players[0], DeltaTime);
		Game1.screenfade.UpdateScreenFade(DeltaTime);
		if (Game1.screenfade.FadeToBlackComplete)
		{
			if (Game1.gamestate == GameState.MergeResultReveal && Game1.nextgamestate == GameState.Menu)
			{
				MusicManager.playsong(SongTitle.RandomMenu, ref Game1.MusicMngr, restart: true);
			}
			if (Game1.gamestate == GameState.LevelUpHeroView && Game1.nextgamestate == GameState.Menu)
			{
				MusicManager.playsong(SongTitle.RandomMenu, ref Game1.MusicMngr, restart: true);
			}
			Game1.Previousnextgamestate = Game1.gamestate;
			if (Game1.gamestate != Game1.nextgamestate)
			{
				GetScreenStateAsString.SetScreenView();
			}
			Game1.gamestate = Game1.nextgamestate;
			Game1.screenfade.BeginFade(FadeToBlack: false);
		}
		if (Game1.messagesystem != null)
		{
			Game1.messagesystem.UpdateMessageSystem(players[0]);
		}
		if (Game1.gamestate != GameState.SplashScreen && Game1.gamestate != GameState.Game && Game1.gamestate != GameState.GameSetUp && Game1.gamestate != GameState.SplashSetUp && PendingMessages.WaitingToDisplayInstantlyImportantMessage && Game1.nextgamestate != GameState.MessageDisplaySystemSetUp && !Game1.screenfade.FadeToBlackComplete)
		{
			Game1.screenfade.BeginFade(FadeToBlack: true);
			Game1.nextgamestate = GameState.MessageDisplaySystemSetUp;
		}
		Function5(DeltaTime, ref players, ref Content, ref persistentnetworkmanager);
		Function6(players, DeltaTime, ref eventholder, ref persistentnetworkmanager, ref offlineeventscheduler);
		Function6b(players, DeltaTime, ref eventholder, ref persistentnetworkmanager, ref offlineeventscheduler);
		Function7(players, DeltaTime, ref persistentnetworkmanager, ref eventholder, Content);
	}

	public void DrawGameStateManager(SpriteBatch pointspritebatch, SpriteBatch bilinearspritebatch, SpriteBatch frontlayerpointspritebatch, Player player)
	{
		if (Game1.gamestate == GameState.SplashScreen)
		{
			splashmanager.DrawSplashManager(pointspritebatch);
		}
		else if (Game1.gamestate == GameState.IntroCutScene)
		{
			introcutscenemanager.DrawIntroCutSceneManager(pointspritebatch);
		}
		else if (Game1.gamestate == GameState.Menu)
		{
			menumanager.DrawMenuManager(pointspritebatch, player);
		}
		else if (Game1.gamestate == GameState.Game)
		{
			gamemanager.DrawGameManager(pointspritebatch, bilinearspritebatch, frontlayerpointspritebatch);
		}
		else if (Game1.gamestate == GameState.LandBattle)
		{
			landbattlemanager.DrawLandBattleManager(pointspritebatch);
		}
		else if (Game1.gamestate == GameState.Battle)
		{
			beachbattlemanager.DrawBeachBattleManager(pointspritebatch);
		}
		else if (Game1.gamestate == GameState.HallOfLoot)
		{
			halloflootmanager.DrawHallOfLootManager(pointspritebatch);
		}
		else if (Game1.gamestate == GameState.PVPRaid)
		{
			pvpraidmanager.DrawPVPManager(pointspritebatch);
		}
		else if (Game1.gamestate == GameState.RaceMode)
		{
			racemodemanager.DrawRaceModeManager(pointspritebatch);
		}
		else if (Game1.gamestate == GameState.Advertising)
		{
			tunneloftimemanager.DrawTunnelOfTimeManager(pointspritebatch);
		}
		else if (Game1.gamestate == GameState.BoatReveal)
		{
			newboatrevealmanager.DrawNewBoatRevealManager(pointspritebatch);
		}
		else if (Game1.gamestate == GameState.Vallhalla_GameOver)
		{
			vallhalla_gameovermanager.DrawVallhallaGameOverManager(pointspritebatch);
		}
		else if (Game1.gamestate == GameState.MergeResultReveal)
		{
			mergeresultreveal.DrawWeaponMergeManager(pointspritebatch);
		}
		else if (Game1.gamestate == GameState.Valhalla_Cheat)
		{
			valhallacheatmanager.DrawValhallaCheatManager(pointspritebatch);
		}
		else if (Game1.gamestate == GameState.LevelUpHeroView)
		{
			levelupviewmanager.DrawLevelUpViewManager(pointspritebatch);
		}
		else if (Game1.gamestate == GameState.Evolution)
		{
			evolutionmanager.DrawEvolutionStateManager(pointspritebatch);
		}
		else if (Game1.gamestate == GameState.MessageDisplaySystem)
		{
			messagedisplaymanager.DrawMessageDisplayManager(pointspritebatch);
		}
		else if (Game1.gamestate == GameState.RelicSmash)
		{
			smashfriendmanager.DrawSmashFriendRelicManager(pointspritebatch);
		}
		else if (Game1.gamestate != GameState.BlackHandGachaScreenSetUp)
		{
		}
		if (Game1.gamestate == GameState.CustomAdverts)
		{
			cutomeadvertsmanager.DrawAdvert_CustomManager(pointspritebatch);
		}
		if (premiumcurrencymanager == null)
		{
			premiumcurrencymanager = new PremiumCurrencyManager();
		}
		premiumcurrencymanager.DrawPremiumCurrencyManager(pointspritebatch);
		KeyboardFocusManager.Draw(pointspritebatch);
		foregroundfxmanager.Draw(pointspritebatch);
		player.DrawEveryFrame(pointspritebatch);
		Game1.screenfade.DrawFade(pointspritebatch, AssetContainer.SpriteSheet);
		Game1.purchaseoverlay.DrawPurchaseOverlay(pointspritebatch);
		if (pcversionmanager != null)
		{
			pcversionmanager.DrawPCVersionManager(pointspritebatch, player);
		}
	}
}
