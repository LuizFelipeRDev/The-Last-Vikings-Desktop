using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using SEngine;
using TinyNiceVikings.Audio;
using TinyNiceVikings.BeachBattle.Barricade;
using TinyNiceVikings.BeachBattle.BattleCameraShakeEndEffects;
using TinyNiceVikings.BeachBattle.HeroFinding;
using TinyNiceVikings.BeachBattle.NotACheckpoint;
using TinyNiceVikings.BeachBattle.PresetBeachEnvironment;
using TinyNiceVikings.Boats;
using TinyNiceVikings.Game.GameBoat.WaterSplash;
using TinyNiceVikings.Game.World.Data;
using TinyNiceVikings.Gashapon;
using TinyNiceVikings.TownMenu.RoutePicker;
using TinyNiceVikings.TownMenu.World;
using TinyNiceVikings.VikingCharacters.VillagePeople.TreasureTrackerGirl;

namespace TinyNiceVikings.BeachBattle;

internal class BeachBattleManager
{
	private BeachBattleState beachbattlestate;

	private NotACheckPointManager notacheckpoinmanager;

	private BeachEnvironmentManager beachenvironment;

	internal static TownName townnameUnderAttack;

	private BoatArrivalManager boatarrivalmanager;

	internal static int ShorePoint = 45;

	internal static Vector2 ArmyLandingPoint = new Vector2(ShorePoint + 150, 0f);

	internal static int ShoreEndPoint = 1000;

	private GashaponPanelManager gashaponmanageer;

	private bool BoatHasStartedExiting;

	private bool ShowingGashapon;

	private float Timer;

	private bool Exiting;

	private bool startReturnToShip = false;

	private bool waitingToReturnToShip = false;

	private BeachBattleArmyManager armyManager;

	private Boat arrivalBoat;

	public WaterSplashManager watersplashManager;

	private BattleEffectsManager battleeffectsmanager;

	private HeroFindingManager herofindingmanager;

	private bool vikingsReachedEndActivated;

	private Player playerr;

	private TreasureTrackerGirlManager TreasureTrackerGirl;

	private bool UsingTreassuertracker;

	private BarricadeRenderManager barricademanager;

	public BeachBattleManager(Player player)
	{
		UsingTreassuertracker = false;
		if (!player.checkInSystem.TreasureTrackerHasBeenClaimedToday && WaveWrapManager.CurrentWave == player.checkInSystem.WaveOfTresureTracks && townnameUnderAttack == (TownName)player.checkInSystem.LocationOfTreasureTracker)
		{
			UsingTreassuertracker = true;
			TreasureTrackerGirl = new TreasureTrackerGirlManager();
		}
		notacheckpoinmanager = new NotACheckPointManager(townnameUnderAttack, UsingTreassuertracker, player);
		playerr = player;
		player.livestats.RunComplete(player);
		MusicManager.playsong(SongTitle.BeachBattle, ref Game1.MusicMngr, restart: true);
		beachbattlestate = BeachBattleState.BattleSetUp;
		Exiting = false;
		BoatHasStartedExiting = false;
		Game1.gamestate = GameState.Battle;
		beachenvironment = new BeachEnvironmentManager();
		CheckForPresetEnvironment.SetUpPresetEnvironment(ref beachenvironment, townnameUnderAttack);
		boatarrivalmanager = new BoatArrivalManager(player);
		Game1.gamestate = GameState.Battle;
		ShowingGashapon = false;
		armyManager = new BeachBattleArmyManager(player, boatarrivalmanager.GetBoatFromArrival(), BarricadeRenderManager.BarricadeIsActive);
		arrivalBoat = boatarrivalmanager.GetBoatFromArrival();
		watersplashManager = new WaterSplashManager(arrivalBoat);
		herofindingmanager = new HeroFindingManager(townnameUnderAttack, player, WaveWrapManager.CurrentWave);
		vikingsReachedEndActivated = false;
		BeachBattleCameraManager.SetCameraAtStartOfBoatArrival();
		barricademanager = new BarricadeRenderManager(townnameUnderAttack, WaveWrapManager.CurrentWave, player, UsingTreassuertracker, armyManager.runAndJumpControllers);
	}

	public void UpdateBeachBattleManager(float DeltaTime, Player player)
	{
		Timer += DeltaTime;
		beachenvironment.UpdateBeachEnvironmentManager(DeltaTime, player);
		bool flag = boatarrivalmanager.UpdateBoatArrivalManager(DeltaTime);
		watersplashManager.UpdateWaterSplashManager(DeltaTime);
		notacheckpoinmanager.UpdateNotACheckPointManager(ref DeltaTime, player, flag);
		barricademanager.UpdateBarricadeRenderManager(DeltaTime, armyManager.runAndJumpControllers, player);
		if (UsingTreassuertracker)
		{
			TreasureTrackerGirl.UpdateTreasureTrackerGirlManager(DeltaTime, player);
		}
		if (beachbattlestate != BeachBattleState.WaitingForBoatToReachShore)
		{
			flag = false;
		}
		if (beachbattlestate == BeachBattleState.BattleSetUp)
		{
			beachbattlestate = BeachBattleState.WaitingForBoatToReachShore;
		}
		if (beachbattlestate == BeachBattleState.WaitingForBoatToReachShore && flag)
		{
			if (!UsingTreassuertracker)
			{
				BeachBattleCameraManager.BeginPanOverBattleField(BarricadeRenderManager.BarricadeIsActive);
			}
			else
			{
				beachbattlestate = BeachBattleState.TreassureTrackerReveal;
			}
			watersplashManager.PlayStoppingAnimation();
			if (!UsingTreassuertracker)
			{
				beachbattlestate = BeachBattleState.GuysRunningAcrossBeachOnArrival;
			}
		}
		if (beachbattlestate == BeachBattleState.TreassureTrackerReveal && TreasureTrackerGirl.IsComplete)
		{
			BeachBattleCameraManager.BeginPanOverBattleField(BarricadeRenderManager.BarricadeIsActive);
			beachbattlestate = BeachBattleState.GuysRunningAcrossBeachOnArrival;
			flag = true;
		}
		if (beachbattlestate == BeachBattleState.GuysRunningAcrossBeachOnArrival || beachbattlestate == BeachBattleState.ShowGacha_StartRunningOffArmy)
		{
			bool haveVikingsReachedEndOfVillage = false;
			bool StartedPillage = false;
			armyManager.UpdateArmyManager(DeltaTime, flag, out haveVikingsReachedEndOfVillage, out StartedPillage);
			if (haveVikingsReachedEndOfVillage && BarricadeRenderManager.BarricadeIsActive)
			{
				barricademanager.StartAttack(armyManager.runAndJumpControllers, player);
			}
			if (haveVikingsReachedEndOfVillage && beachbattlestate == BeachBattleState.GuysRunningAcrossBeachOnArrival)
			{
				beachbattlestate = BeachBattleState.Effects;
				battleeffectsmanager = new BattleEffectsManager();
			}
		}
		if (beachbattlestate == BeachBattleState.Effects)
		{
			bool EffectsAreComplete_CanMoveOnToNextStageOfBattle = battleeffectsmanager.UpdateBattleEffectsManager(DeltaTime);
			if (BarricadeRenderManager.BarricadeIsActive)
			{
				BarricadeRenderManager.CheckComplete(ref EffectsAreComplete_CanMoveOnToNextStageOfBattle);
			}
			if (EffectsAreComplete_CanMoveOnToNextStageOfBattle)
			{
				if (HeroFindingManager.PlayerFoundNewHero)
				{
					beachbattlestate = BeachBattleState.HeroRunOn_ShowHeroBox;
				}
				else
				{
					beachbattlestate = BeachBattleState.ShowGacha_StartReturnSetUp;
				}
			}
		}
		if (beachbattlestate == BeachBattleState.HeroRunOn_ShowHeroBox || (beachbattlestate == BeachBattleState.ShowGacha_StartRunningOffArmy && HeroFindingManager.PlayerFoundNewHero))
		{
			herofindingmanager.newheropixelcharacter.UpdateNewHero_PixelCharactermanager(DeltaTime, arrivalBoat, arrivalBoat.GetBoatPositionWithOscillatorOffset());
			if (herofindingmanager.UpdateHeroFindingManager(DeltaTime, player) && beachbattlestate == BeachBattleState.HeroRunOn_ShowHeroBox)
			{
				beachbattlestate = BeachBattleState.ShowGacha_StartReturnSetUp;
			}
		}
		if (beachbattlestate == BeachBattleState.ShowGacha_StartReturnSetUp)
		{
			gashaponmanageer = new GashaponPanelManager(player, (int)townnameUnderAttack, RouteSelectionManager.CurrentWave, BrokeBarricadeForFirstTime: BarricadeRenderManager.BarricadeWasBrokenThisRaid());
			BeachBattleCameraManager.BeginPanBAckToBoat();
			beachbattlestate = BeachBattleState.ShowGacha_StartRunningOffArmy;
			armyManager.ReturnToShip();
		}
		if (beachbattlestate != BeachBattleState.ShowGacha_StartRunningOffArmy)
		{
			return;
		}
		bool flag2 = true;
		if (herofindingmanager.newheropixelcharacter != null)
		{
			flag2 = herofindingmanager.newheropixelcharacter.HasHeroReachedBoat;
		}
		if (!BoatHasStartedExiting && Sengine.WorldOriginandScale.X < 20f && armyManager.allVikingsHaveReachedTheShip && flag2)
		{
			boatarrivalmanager.StartExiting();
			BoatHasStartedExiting = true;
		}
		if (gashaponmanageer.UpdateGashaponPanelManager(DeltaTime, player) && !Exiting)
		{
			Exiting = true;
			player.trophy_andworldprogress.PlayerCompletedASinglePlayerRaid(RouteSelectionManager.currentlyselectedRoute, townnameUnderAttack, WaveWrapManager.CurrentWave, ref player.stats.ConecutivetrophiesLostToOdin_SinceGettingAFreshBranNewTrophy);
			Game1.screenfade.BeginFade(FadeToBlack: true);
			Game1.nextgamestate = GameState.MenuSetUp;
			if (player.livestats.LeaderboardFriendsJustBeaten.Count > 0)
			{
				Game1.nextgamestate = GameState.RelicSmashSetUp;
			}
		}
	}

	public void DrawBeachBattleManager(SpriteBatch pointspritebatch)
	{
		Vector2 boatPositionWithOscillatorOffset = arrivalBoat.GetBoatPositionWithOscillatorOffset();
		beachenvironment.DrawBeachEnvironmentManager(pointspritebatch, IsWithBarricade: true);
		notacheckpoinmanager.DrawNotACheckPointManager(pointspritebatch);
		barricademanager.DrawBarricadeRenderManager(pointspritebatch);
		beachenvironment.DrawBeachEnvironmentManagerAfterBarricade(pointspritebatch);
		if (UsingTreassuertracker)
		{
			TreasureTrackerGirl.DrawTreasureTrackerGirlManager(pointspritebatch);
		}
		notacheckpoinmanager.PostDrawNotACheckpoint(pointspritebatch);
		if (FlagSettings.UsenewTapBarricadeMode)
		{
			barricademanager.PostDrawBarricadeRenderManager(pointspritebatch);
		}
		if (beachbattlestate == BeachBattleState.GuysRunningAcrossBeachOnArrival || beachbattlestate == BeachBattleState.TreassureTrackerReveal || beachbattlestate == BeachBattleState.ShowGacha_StartRunningOffArmy || beachbattlestate == BeachBattleState.WaitingForBoatToReachShore || beachbattlestate == BeachBattleState.Effects)
		{
			armyManager.DrawArmyManager(pointspritebatch, boatPositionWithOscillatorOffset);
		}
		if (beachbattlestate == BeachBattleState.HeroRunOn_ShowHeroBox || beachbattlestate == BeachBattleState.ShowGacha_StartRunningOffArmy)
		{
			herofindingmanager.DrawHeroFindingManager(pointspritebatch, boatPositionWithOscillatorOffset);
		}
		boatarrivalmanager.DrawBoatArrivalManager(pointspritebatch);
		watersplashManager.DrawWaterSplashManager(pointspritebatch);
		if (beachbattlestate == BeachBattleState.Effects)
		{
			battleeffectsmanager.DrawBattleEffectsManager(pointspritebatch);
		}
		if (beachbattlestate == BeachBattleState.ShowGacha_StartRunningOffArmy)
		{
			gashaponmanageer.DrawGashaponPanelManager(pointspritebatch, Vector2.Zero);
		}
		if (UsingTreassuertracker)
		{
			TreasureTrackerGirl.PostDraw(pointspritebatch);
		}
	}
}
