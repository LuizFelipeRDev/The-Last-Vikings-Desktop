using Microsoft.Xna.Framework.Content;
using Microsoft.Xna.Framework.Graphics;
using TinyNiceVikings.Audio;
using TinyNiceVikings.BeachBattle;
using TinyNiceVikings.Events.CurrentEvent;
using TinyNiceVikings.Game.AttackButton;
using TinyNiceVikings.Game.Camera;
using TinyNiceVikings.Game.Colossus;
using TinyNiceVikings.Game.EnemyAttacks;
using TinyNiceVikings.Game.EnemyAttacks.EnemyVehicles.Bosses;
using TinyNiceVikings.Game.EnemyAttacks.Projectiles;
using TinyNiceVikings.Game.EventStuff;
using TinyNiceVikings.Game.Events;
using TinyNiceVikings.Game.GameBoat;
using TinyNiceVikings.Game.GameUI;
using TinyNiceVikings.Game.GameUI.PauseScreen;
using TinyNiceVikings.Game.HeroSpecials;
using TinyNiceVikings.Game.NewWave;
using TinyNiceVikings.Game.ParticleSystems;
using TinyNiceVikings.Game.PlayerProjectileSystem;
using TinyNiceVikings.Game.PlayerProjectileSystem.Criticals;
using TinyNiceVikings.Game.RowBar;
using TinyNiceVikings.Game.RowBar.Balancing;
using TinyNiceVikings.Game.SocialGameStatus;
using TinyNiceVikings.Game.Swipe;
using TinyNiceVikings.Game.TownAttackIcon;
using TinyNiceVikings.Game.Tutorial;
using TinyNiceVikings.Game.World;
using TinyNiceVikings.Pets;
using TinyNiceVikings.TownMenu.MapViewer.PhoenixBar;
using TinyNiceVikings.TownMenu.RoutePicker;
using TinyNiceVikings.TownMenu.World;

namespace TinyNiceVikings.Game;

internal class GameManager
{
	private WorldManager worldmanager;

	private SwipeManager swipemanager;

	private GameBoatManager Dragongameboat;

	private GameCameraManager gamecameramanager;

	private RevisedCameraManager revisedcameramanager;

	private TownAttackIconManager townattackiconmanger;

	private RowBarManager rowbarmanager;

	private EnemyAttackManager enemyattackmanager;

	private ProjectileManager Playerprojectilemanager;

	private AttackButtonManager attackbuttonmanager;

	private ingame_BoatManager ingameboatmanager;

	private GaneOverHandler gameovermanager;

	private GameUIManager uimanager;

	internal static CriticalManager criticalmanager;

	private GameTutorialManager gametutorialmanager;

	private HeroSpecialsManager herospecialsmanager;

	private NewWaveTransitionManager newwavedisplaymessage;

	private PauseScreenManager pausemanager;

	internal static Friends_ScoresBeaten freidsbeaten;

	private EventStuffManager eventstuffmanager;

	private InGamePetManager petmanager;

	private bool WillUseSaviourPet;

	private ColosusManager colosusmanager;

	private PhoenixSpawnScreen phoenixspecialscreen;

	private BossManager bossmanager;

	private bool IsEventMode;

	public GameManager(Player player, ref EventHolder eventholder, ContentManager Content)
	{
		WillUseSaviourPet = false;
		WillUseSaviourPet = PhoenixBarManager.WillPheonixAutoActivate(player, out var _);
		TargetCalculator.SetUpAtStartOfNewGame();
		herospecialsmanager = new HeroSpecialsManager();
		if (criticalmanager == null)
		{
			criticalmanager = new CriticalManager();
		}
		criticalmanager.SetUp(player);
		gameovermanager = new GaneOverHandler();
		townattackiconmanger = new TownAttackIconManager();
		Game1.gamestate = GameState.Game;
		GameEventManager.Init();
		worldmanager = new WorldManager(ref eventholder);
		Dragongameboat = new GameBoatManager(player);
		ParticleSystemControllerManager.Singleton.Reset();
		TrophyCollection.NewRelicWasTakenThisRound = false;
		EnemyProjectileLauncher.ResetLauncher();
		if (FlagSettings.UseNewRowMode)
		{
			rowbarmanager = new RowBarManager(player);
			Playerprojectilemanager = new ProjectileManager(player);
			attackbuttonmanager = new AttackButtonManager(player);
			ingameboatmanager = new ingame_BoatManager(player);
			revisedcameramanager = new RevisedCameraManager(ingameboatmanager.ingameboatpositioncontroller.boat);
			enemyattackmanager = new EnemyAttackManager(player, eventholder);
		}
		else
		{
			swipemanager = new SwipeManager(3f);
			gamecameramanager = new GameCameraManager(Dragongameboat.BoatMovementController);
		}
		GameEventManager.TriggerEvent(1000u, null);
		Playerprojectilemanager.PopulateWeaponList(player.inventory.weaponsInventory.CurrelyEquippedWeaponIndexes);
		GameTutorialChecker.CheckGameTutorial(player);
		gametutorialmanager = new GameTutorialManager();
		newwavedisplaymessage = new NewWaveTransitionManager();
		if (RouteSelectionManager.currentlyselectedRoute == Route.WorldBoss)
		{
			MusicManager.playsong(SongTitle.Event, ref Game1.MusicMngr, restart: true);
		}
		else
		{
			MusicManager.playsong(SongTitle.RandomBattleMusic, ref Game1.MusicMngr, restart: true);
		}
		uimanager = new GameUIManager(player);
		pausemanager = new PauseScreenManager();
		IsEventMode = false;
		if (RouteSelectionManager.currentlyselectedRoute == Route.WorldBoss)
		{
			IsEventMode = true;
			eventstuffmanager = new EventStuffManager(player, eventholder);
			if (AssetContainer.EventSheet1 == null)
			{
				AssetContainer.EventSheet1 = Content.Load<Texture2D>("EventSheet");
			}
		}
		petmanager = new InGamePetManager(player);
		colosusmanager = new ColosusManager(player);
		phoenixspecialscreen = new PhoenixSpawnScreen();
		bossmanager = new BossManager();
	}

	public void UpdateUpdateGameManager(float DeltaTime, Player player, ref EventHolder eventholder)
	{
		pausemanager.UpdatePauseScreenManager(ref DeltaTime, player);
		if (pausemanager.GameIsPaused)
		{
			return;
		}
		phoenixspecialscreen.UpdatePhoenixSpawnScreen(ref DeltaTime, player);
		if (WaveWrapManager.UpdateWaveWrappiny(newwavedisplaymessage))
		{
		}
		if (colosusmanager.UpdateColosusManager(DeltaTime, player))
		{
			enemyattackmanager.SuperDestruct();
		}
		gameovermanager.UpdateGameOverHandler(player.player.touchinput, DeltaTime, player);
		if (newwavedisplaymessage.Active && !gameovermanager.GameOver && newwavedisplaymessage.UpdateNewWaveTransitionManager(DeltaTime))
		{
			WaveWrapManager.DoNewWaveNow(ingameboatmanager, revisedcameramanager, player);
			worldmanager = new WorldManager(ref eventholder);
			townattackiconmanger.DoNewWave();
		}
		herospecialsmanager.UpdateHeroSpecialsManager(player, DeltaTime, Playerprojectilemanager, enemyattackmanager, ingameboatmanager, revisedcameramanager);
		if (herospecialsmanager.BlockGame)
		{
			DeltaTime = 0f;
		}
		if (FlagSettings.UseNewRowMode)
		{
			if (GameTutorialChecker.TutorialIsActive && gametutorialmanager != null)
			{
				gametutorialmanager.UpdateGameTutorialManager(ref DeltaTime, rowbarmanager, attackbuttonmanager, ingameboatmanager, player);
			}
			if (!TownAttackIconManager.SaviourForceTownSelectNow)
			{
				TargetZone targetzonebarlandedon = rowbarmanager.UpdateRowBarManager(player, DeltaTime);
				if (GameTutorialChecker.TutorialIsActive && gametutorialmanager != null)
				{
					gametutorialmanager.SpecialUpdateForReloadTutorial(ref DeltaTime, player, ref targetzonebarlandedon);
				}
				ingameboatmanager.DoAction(targetzonebarlandedon, rowbarmanager.progressrecord, rowbarmanager.chainmanager.FireOffCombo, rowbarmanager.newbuttontouch);
				bool SpawnSaviourNow = false;
				bool flag = enemyattackmanager.UpdateEnemyAttackManager(DeltaTime, player.player.touchinput, ingameboatmanager.ingameboatpositioncontroller.boat.BoatPosition, ingameboatmanager, player, gameovermanager.GameOver, WillUseSaviourPet, ref SpawnSaviourNow, revisedcameramanager);
				if (SpawnSaviourNow)
				{
					petmanager.ActivateSaviorPet(player);
				}
				if (flag)
				{
					gameovermanager.SetGameOver(rowbarmanager, attackbuttonmanager, player, TimeUpForEvent: false);
				}
				if (attackbuttonmanager.UpdateAttackButtonManager(DeltaTime, player.player.touchinput, targetzonebarlandedon, rowbarmanager, player.inputmap, rowbarmanager.rowbaroffsetcontreoller.OffsetForATtackButton, player))
				{
					int ArrayIndexForTarget = 0;
					Playerprojectilemanager.FireProjectile(ingameboatmanager.boatarmymanager.GetRandomOccupiedSeatLocation(ref ArrayIndexForTarget, out var _), enemyattackmanager.projectiles, WillHit: true, ingameboatmanager.ingameboatpositioncontroller.velocity);
				}
			}
			Playerprojectilemanager.UpdateProjectileManager(DeltaTime, ingameboatmanager.ingameboatpositioncontroller.boat.BoatPosition, enemyattackmanager.projectiles, enemyattackmanager.explosionmanager, player);
			ParticleSystemControllerManager.Singleton.UpdateParticleSystemControllerManager(DeltaTime);
			CharacterWaterSplashManager.GetInstance().UpdateCharacterWaterSplashManager(DeltaTime);
			if (!TownAttackIconManager.SaviourForceTownSelectNow)
			{
				ingameboatmanager.Updateingame_BoatManager(DeltaTime, player);
			}
			revisedcameramanager.UpdateCameraManager(ingameboatmanager, DeltaTime);
			player.livestats.UpdateLiveStatsDuringGame();
			bossmanager.UpdateBossManager(DeltaTime, ingameboatmanager);
			petmanager.UpdateInGamePetManager(DeltaTime, Playerprojectilemanager, enemyattackmanager, ingameboatmanager);
		}
		GameEventManager.Update();
		worldmanager.UpdateWorldManager(DeltaTime, player);
		if ((player.inputmap.DebugSkipGameTapped || HeroSpecialsManager.TeleportToNextTownNow) && !Game1.screenfade.FadeActive)
		{
			HeroSpecialsManager.TeleportToNextTownNow = false;
			Game1.screenfade.BeginFade(FadeToBlack: true);
			Game1.nextgamestate = GameState.BattleSetUp;
			BeachBattleManager.townnameUnderAttack = TownAttackIcon_O.LatestTownToSpawnFromTownIcons;
		}
		if (townattackiconmanger.UpdateTownAttackManager(DeltaTime, revisedcameramanager, player, gameovermanager.GameOver) && !Game1.screenfade.FadeActive)
		{
			player.playerarmy.armyinBoat.NumberOfStandardTroopsInArmy = ingameboatmanager.boatarmymanager.GetNumberOfRemainingVikings();
			Game1.screenfade.BeginFade(FadeToBlack: true);
			Game1.nextgamestate = GameState.BattleSetUp;
		}
		criticalmanager.UpdateCriticalManager(DeltaTime);
		if (IsEventMode)
		{
			eventstuffmanager.UpdateEventStuffManager(DeltaTime, player, gameovermanager, rowbarmanager, attackbuttonmanager, eventholder);
		}
		else
		{
			uimanager.UpdateGameUIManager(player, DeltaTime);
		}
	}

	public void DrawGameManager(SpriteBatch pointspritebatch, SpriteBatch bilinearspritebatch, SpriteBatch frontlayerpointspritebatch)
	{
		worldmanager.DrawWorldManager(pointspritebatch);
		townattackiconmanger.DrawTownAttackManager(pointspritebatch);
		herospecialsmanager.PreDrawHeroSpecialsManager(pointspritebatch);
		enemyattackmanager.PreDrawEnemyAttackManager(pointspritebatch, ingameboatmanager);
		ingameboatmanager.PreDrawInGameBoatManager(pointspritebatch);
		ingameboatmanager.DrawInGameBoatManager(pointspritebatch);
		herospecialsmanager.PostDrawHeroSpecialsManager(pointspritebatch);
		if (FlagSettings.UseNewRowMode)
		{
			enemyattackmanager.DrawEnemyAttackManager(pointspritebatch, ingameboatmanager);
			ParticleSystemControllerManager.Singleton.DrawParticleSystemControllerManager(pointspritebatch, ingameboatmanager.ingameboatpositioncontroller.boat.BoatPosition);
			Playerprojectilemanager.DrawProjectileManager(pointspritebatch, ingameboatmanager.ingameboatpositioncontroller.boat.BoatPosition);
			CharacterWaterSplashManager.GetInstance().DrawCharacterWaterSplashManager(pointspritebatch);
			petmanager.DrawPetManager(pointspritebatch, ingameboatmanager.ingameboatpositioncontroller.boat.BoatPosition);
			worldmanager.PostDrawWorldManager(pointspritebatch);
			rowbarmanager.DrawRowBarManager(pointspritebatch, attackbuttonmanager);
			attackbuttonmanager.DrawAttackButtonManager(pointspritebatch, rowbarmanager.rowbaroffsetcontreoller.OffsetForATtackButton);
		}
		else
		{
			Dragongameboat.DrawBoat(pointspritebatch);
			swipemanager.Draw(pointspritebatch, bilinearspritebatch, frontlayerpointspritebatch);
		}
		colosusmanager.DrawColosusManager(pointspritebatch);
		criticalmanager.DrawCriticalManager(pointspritebatch);
		gameovermanager.DrawGaneOverHandler(pointspritebatch);
		if (GameTutorialChecker.TutorialIsActive && gametutorialmanager != null)
		{
			gametutorialmanager.DrawGameTutorialManager(pointspritebatch);
		}
		herospecialsmanager.DrawHeroSpecialsManager(pointspritebatch);
		if (IsEventMode)
		{
			eventstuffmanager.DrawEventStuffManager(pointspritebatch);
		}
		else
		{
			uimanager.DrawGameUIManager(pointspritebatch);
		}
		newwavedisplaymessage.DrawNewWaveTransitionManager(pointspritebatch);
		phoenixspecialscreen.DrawPhoenixSpawnScreen(pointspritebatch);
		pausemanager.DraePauseScreenManager(pointspritebatch);
	}
}
