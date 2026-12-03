using Microsoft.Xna.Framework.Graphics;
using SEngine;
using TinyNiceVikings.Adverrtising;
using TinyNiceVikings.Annalytics.gpgs;
using TinyNiceVikings.Audio;
using TinyNiceVikings.TownMenu;
using TinyNiceVikings.TownMenu.MapViewer;
using TinyNiceVikings.Vallhalla.ValhallaEnvironment;
using TinyNiceVikings.Vallhalla.VallhalaCharcters;

namespace TinyNiceVikings.Vallhalla;

internal class VallhallaGameOverManager
{
	private static VideoPlayBackStateHandler videoplaybackmanager;

	private MapViewManager mapviewmanager;

	private int RelicTaken;

	private int WaveRelicTakenFrom;

	private int HeroIndexTaken;

	private Valhalla_TextManager valhallatextmananager;

	private bool HeroWasTaken;

	private bool Exiting;

	private float Timer;

	private VWorld vworld;

	private VallhllaCharacterManager charactermanager;

	public VallhallaGameOverManager(Player player)
	{
		MusicManager.playsong(SongTitle.Vallhalla, ref Game1.MusicMngr, restart: true);
		videoplaybackmanager = new VideoPlayBackStateHandler(ADVERTLOCATION.Vallhalla);
		Game1.gamestate = GameState.Vallhalla_GameOver;
		player.trophy_andworldprogress.GetIndexOfRandomTrophyToDestroy(out RelicTaken, out WaveRelicTakenFrom, player);
		if (RelicTaken == -1)
		{
		}
		if (RelicTaken > -1)
		{
			player.stats.ConecutivetrophiesLostToOdin_SinceGettingAFreshBranNewTrophy++;
			player.stats.Consecutive_ProfitAndLoss_On_ODinTakingTrophies++;
			player.stats.RelicsLostToOdin++;
			player.livestats.JustLostTrophyToOdin = true;
		}
		HeroIndexTaken = player.herostatusinfo.PrimarySelectedHeroID;
		if (HeroIndexTaken == 0)
		{
			HeroWasTaken = false;
		}
		else if (player.stats.TotalConsecutiveHeroesLost <= 1)
		{
		}
		MenuCameraManager.SetZoomOriginForMenu();
		MenuCameraManager.SetCameraForLogoScreen();
		valhallatextmananager = new Valhalla_TextManager(HeroIndexTaken);
		vworld = new VWorld();
		charactermanager = new VallhllaCharacterManager(player, RelicTaken, HeroIndexTaken, HeroWasTaken, WaveRelicTakenFrom);
		Sengine.WorldOriginandScale.Y += 300f;
		Sengine.TargetWorldOriginandScale.Y = Sengine.WorldOriginandScale.Y;
	}

	internal static void TryToPlayVideo_HorribleUpwardsFunctionCall()
	{
		videoplaybackmanager.ActivateVideoPlayBackStateHandler();
	}

	public void UpdateVallhallaGameOverManager(float DeltaTime, Player player)
	{
		if (videoplaybackmanager.UpdateVideoPlayBackStateHandler(DeltaTime, player))
		{
			charactermanager.VideoIsComplete(player);
		}
		valhallatextmananager.UpdateValhalla_TextManager(DeltaTime);
		charactermanager.UpdtteVallhllaCharacterManager(DeltaTime, player);
		vworld.UpdateVWorld(DeltaTime);
		if (Timer < 1f)
		{
			Timer += DeltaTime;
			if (!(Timer >= 1f))
			{
			}
		}
		else if (charactermanager.AllowExit && !Exiting && (player.player.touchinput.MultiTouchTapArray[0].X >= 0f || charactermanager.ForceExitNow || player.inputmap.BackTapped))
		{
			Exit(player);
			player.inputmap.ConsumBackButton();
		}
	}

	private void Exit(Player player)
	{
		Exiting = true;
		Game1.screenfade.BeginFade(FadeToBlack: true);
		Game1.nextgamestate = GameState.MenuSetUp;
		if (player.livestats.LeaderboardFriendsJustBeaten.Count > 0)
		{
			Game1.nextgamestate = GameState.RelicSmashSetUp;
		}
		if (RelicTaken > -1)
		{
			player.trophy_andworldprogress.SwitchRelicStatusAfterSinkingShip(RelicTaken, WaveRelicTakenFrom);
		}
		if (HeroIndexTaken > -1)
		{
			player.herostatusinfo.LoseThisHeroToOdin(HeroIndexTaken);
		}
	}

	public void DrawVallhallaGameOverManager(SpriteBatch pointspritebatch)
	{
		vworld.DrawVWorld(pointspritebatch);
		charactermanager.DrawVallhllaCharacterManager(pointspritebatch);
		valhallatextmananager.DrawValhalalaTextManager(pointspritebatch, RelicTaken, HeroIndexTaken, HeroWasTaken);
		videoplaybackmanager.DrawVideoPlayBackStateHandler(pointspritebatch);
	}
}
