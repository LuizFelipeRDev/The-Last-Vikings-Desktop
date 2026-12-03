using Microsoft.Xna.Framework.Graphics;
using SEngine;
using TinyNiceVikings.Audio;

namespace TinyNiceVikings.IntroCutScene;

internal class IntroCutSceneManager
{
	private ShotOne shotone;

	private ShotTwo shottwo;

	private ShotThreeManager shotthreemanager;

	private ShotFour shotfour;

	private CurrentShot currentshot;

	internal static ScreenFade screenfade;

	internal static float DrawRectHeight = 230f;

	internal static float CutSceneTop;

	internal static float CUtSCeneBottom;

	private SkipButton skipbutton;

	private bool SkippingShot;

	private bool Skipping_SceneFromPressingBuuton;

	private bool HasLoadedShotOne;

	public IntroCutSceneManager(Player player)
	{
		HasLoadedShotOne = false;
		CutSceneTop = Sengine.ReferenceScreenRes.Y * 0.5f - DrawRectHeight * Sengine.ScreenRatioUpwardsMultiplier.Y;
		CUtSCeneBottom = Sengine.ReferenceScreenRes.Y * 0.5f + DrawRectHeight * Sengine.ScreenRatioUpwardsMultiplier.Y;
		MusicManager.playsong(SongTitle.IntroStory, ref Game1.MusicMngr, restart: true);
		Game1.ClsCLR.SetAllColours(0f, 0f, 0f);
		screenfade = new ScreenFade(Game1.WHitePixelRect);
		Game1.gamestate = GameState.IntroCutScene;
		currentshot = CurrentShot.One;
		shotfour = new ShotFour();
		shotone = new ShotOne();
		shotthreemanager = new ShotThreeManager();
		skipbutton = new SkipButton(player);
	}

	public bool UpdateIntroCutSceneManager(float DeltaTime, Player player)
	{
		bool result = false;
		bool StartedExit = false;
		bool flag = skipbutton.UpdateSkipButton(DeltaTime, player);
		if (flag)
		{
			player.player.touchinput.EmptyTouchInput();
		}
		if (!Skipping_SceneFromPressingBuuton)
		{
			if (currentshot == CurrentShot.One)
			{
				shotone.UpdateShotOne(player, out var StartedExit2, screenfade.FadeActive || Game1.screenfade.FadeActive, out var LoadNow, DeltaTime);
				if (LoadNow)
				{
					result = true;
					HasLoadedShotOne = true;
				}
				if (StartedExit2)
				{
					if (!HasLoadedShotOne)
					{
						HasLoadedShotOne = true;
						result = true;
					}
					player.player.touchinput.EmptyTouchInput();
					screenfade.BeginFade(FadeToBlack: true);
					SkippingShot = true;
				}
				if (SkippingShot && screenfade.FadeToBlackComplete)
				{
					currentshot = CurrentShot.Two;
					shottwo = new ShotTwo();
					screenfade.BeginFade(FadeToBlack: false);
					SkippingShot = false;
				}
			}
			if (currentshot == CurrentShot.Two)
			{
				shottwo.UpdateShotTwo(player, out var StartedExit3, screenfade.FadeActive || Game1.screenfade.FadeActive, DeltaTime);
				if (StartedExit3)
				{
					player.player.touchinput.EmptyTouchInput();
					screenfade.BeginFade(FadeToBlack: true);
					SkippingShot = true;
				}
				if (SkippingShot && screenfade.FadeToBlackComplete)
				{
					currentshot = CurrentShot.Three;
					screenfade.BeginFade(FadeToBlack: false);
					SkippingShot = false;
				}
			}
			if (currentshot == CurrentShot.Three)
			{
				shotthreemanager.UpdateShotThreeManager(player, out var StartedExit4, DeltaTime, screenfade.FadeActive || Game1.screenfade.FadeActive);
				if (StartedExit4)
				{
					player.player.touchinput.EmptyTouchInput();
					screenfade.BeginFade(FadeToBlack: true);
					SkippingShot = true;
				}
				if (SkippingShot && screenfade.FadeToBlackComplete)
				{
					currentshot = CurrentShot.Four;
					screenfade.BeginFade(FadeToBlack: false);
					SkippingShot = false;
				}
			}
			if (currentshot == CurrentShot.Four)
			{
				bool flag2 = shotfour.UpdateShotFour(player, out StartedExit, screenfade.FadeActive || Game1.screenfade.FadeActive, DeltaTime);
			}
		}
		if (flag || StartedExit)
		{
			if (flag)
			{
				Skipping_SceneFromPressingBuuton = true;
			}
			Game1.screenfade.BeginFade(FadeToBlack: true);
			Game1.nextgamestate = GameState.MenuSetUp;
		}
		screenfade.UpdateScreenFade(DeltaTime);
		return result;
	}

	public void DrawIntroCutSceneManager(SpriteBatch pointspritebatch)
	{
		if (currentshot == CurrentShot.One)
		{
			shotone.DrawShotOne(pointspritebatch);
		}
		if (currentshot == CurrentShot.Two)
		{
			shottwo.DrawShotTwo(pointspritebatch);
		}
		if (currentshot == CurrentShot.Three)
		{
			shotthreemanager.DrawShotThreeManager(pointspritebatch);
		}
		if (currentshot == CurrentShot.Four)
		{
			shotfour.DrawShotFour(pointspritebatch);
		}
		skipbutton.DrawSkipButton(pointspritebatch);
		screenfade.DrawFade(pointspritebatch, AssetContainer.SpriteSheet);
	}
}
