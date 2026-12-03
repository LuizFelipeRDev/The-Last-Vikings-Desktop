using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using SEngine;
using TinyNiceVikings.GenericUI;
using TinyNiceVikings.TownMenu.HeadingsManager;

namespace TinyNiceVikings.TownMenu.Options.OptionsSubScreen.Credits;

internal class CreditsManager
{
	private CreditsScroller creditsscroller;

	private float Timer;

	private float Pause;

	private bool Exiting;

	public CreditsManager()
	{
		ScreenHeadingManager.ForceOffScreen = true;
		Exiting = false;
		Pause = 0.5f;
		creditsscroller = new CreditsScroller(CreditsData.GetCreditsData(), AssetContainer.PixelFont, 4f, 5f, 2f, ColourData.BrightGoldTextColour, 768f, 5f);
		MenuCameraManager.SetCameraForCredits();
	}

	public bool UpdateCreditsManager(Player player, float DeltaTime, out bool StartedExit)
	{
		bool result = false;
		StartedExit = false;
		if (Timer < Pause)
		{
			Timer += DeltaTime;
		}
		else
		{
			if (!Exiting && (player.player.touchinput.ReleaseTapArray[0].X > 0f || player.inputmap.BackTapped))
			{
				player.inputmap.ConsumBackButton();
				StartedExit = true;
				ScreenHeadingManager.ForceOnScreen = true;
				Exiting = true;
				MenuCameraManager.SetCameraForCredits(StartShowingCredits: false);
				creditsscroller.FadeOutForExit();
			}
			creditsscroller.UpdateCreditsScroller(player.player.touchinput.MultiTouchTouchLocations, DeltaTime);
			if (Exiting && Sengine.TargetWorldOriginandScale.Y == Sengine.WorldOriginandScale.Y)
			{
				result = true;
			}
		}
		return result;
	}

	public void DrawCreditsManager(SpriteBatch pointspritebatch)
	{
		if (!(Timer < Pause))
		{
			creditsscroller.DrawCreditsScroller(AssetContainer.PixelFont, pointspritebatch, Vector2.Zero);
		}
	}
}
