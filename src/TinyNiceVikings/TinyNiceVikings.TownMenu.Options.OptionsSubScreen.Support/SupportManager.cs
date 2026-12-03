using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using SEngine;
using TinyNiceVikings.TownMenu.HeadingsManager;

namespace TinyNiceVikings.TownMenu.Options.OptionsSubScreen.Support;

internal class SupportManager
{
	private bool Exiting;

	private EmailOwl emailOwl;

	private bool bringOwlOn;

	public SupportManager()
	{
		Exiting = false;
		MenuCameraManager.SetCameraForSupport(isEnteringSupportScreen: true);
		emailOwl = new EmailOwl();
		emailOwl.SetActualPosition(new Vector2(-2800f, -1100f));
		bringOwlOn = true;
		ScreenHeadingManager.ForceOffScreen = true;
	}

	public bool UpdateSupportManager(Player player, float DeltaTime, out bool StartedExit)
	{
		bool result = false;
		StartedExit = false;
		if (bringOwlOn && Sengine.WorldOriginandScale.Y < -700f)
		{
			emailOwl.FlyIn();
			bringOwlOn = false;
		}
		emailOwl.UpdateEmailOwl(DeltaTime, player.player.touchinput, player);
		if (!Exiting && (player.player.touchinput.ReleaseTapArray[0].X >= 0f || player.inputmap.BackTapped) && !(Sengine.WorldOriginMovementThisFrame != Vector2.Zero))
		{
			player.inputmap.ConsumBackButton();
			emailOwl.FlyOff();
			StartedExit = true;
			ScreenHeadingManager.ForceOnScreen = true;
			player.player.touchinput.ReleaseTapArray[0] = new Vector2(-10000f, -10000f);
			MenuCameraManager.SetCameraForSupport(isEnteringSupportScreen: false);
			Exiting = true;
		}
		if (Exiting && emailOwl.vLocation.X > Sengine.ReferenceScreenRes.X)
		{
			result = true;
		}
		return result;
	}

	public void DrawSupportManager(SpriteBatch pointspritebatch)
	{
		emailOwl.DrawEmailOwl(pointspritebatch);
	}
}
