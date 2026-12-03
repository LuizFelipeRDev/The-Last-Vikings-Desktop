using Microsoft.Xna.Framework.Graphics;

namespace TinyNiceVikings.TownMenu.TitleScreen;

internal class TitleScreenManager
{
	private float Timer;

	private TapToStart taptostart;

	public TitleScreenManager()
	{
		menuStateManager.menustate = MenuState.Title;
		taptostart = new TapToStart();
	}

	public void UpdateTitleScreenManager(float DeltaTime, Player player)
	{
		if (Timer < 0.7f)
		{
			Timer += DeltaTime;
		}
		else if (player.player.touchinput.MultiTouchTapArray[0].X >= 0f)
		{
			menuStateManager.menustate = MenuState.CampfireSetUp;
			player.annalyicsSaveFlags.TappedTitleScreen();
			Game1.iaprealcostholder.SetUpCosts();
			MenuCameraManager.TransirionCameraFromLogoToCampFire();
			player.checkInSystem.CheckForNewDay(player);
		}
		taptostart.UpdateTapToStart(DeltaTime);
	}

	public void DrawTitleScreen(SpriteBatch pointspritebatch)
	{
		taptostart.DrawTapToStart(pointspritebatch);
	}
}
