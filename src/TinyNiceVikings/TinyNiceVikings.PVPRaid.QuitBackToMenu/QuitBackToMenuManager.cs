using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using SEngine;
using TinyNiceVikings.GenericUI;
using TinyNiceVikings.TownMenu;
using TinyNiceVikings.TownMenu.Options.OptionsSubScreen.Pixona;
using TinyNiceVikings.TownMenu.Options.OptionsSubScreen.Pixona.PixonaSignIn;

namespace TinyNiceVikings.PVPRaid.QuitBackToMenu;

internal class QuitBackToMenuManager
{
	private UITiledFramebox uitiledbox;

	private Vector2 ExtraOffset;

	private TextDisplay textdisplay;

	private PixonaTwoButtonManager twobuttonmanager;

	private ScreenLerpManager lerpmanager;

	private PVPGameState nextstate;

	private bool Exiting;

	public QuitBackToMenuManager()
	{
		Exiting = false;
		uitiledbox = new UITiledFramebox(10, 5, SceneData.PixelScale);
		ExtraOffset = Sengine.ReferenceScreenRes * 0.5f;
		textdisplay = new TextDisplay("Are you sure you want to cancel signing in, and go back to your camp?");
		twobuttonmanager = new PixonaTwoButtonManager();
		twobuttonmanager.SetForQuitBackToShore();
		lerpmanager = new ScreenLerpManager();
		nextstate = PVPGameState.None;
	}

	public void UpdateQuitBackToMenuManager(float DeltaTime, Player player, ref PVPGameState pvpgamestate)
	{
		lerpmanager.UpdateScreenLerpManager(DeltaTime);
		textdisplay.UpdateTextDisplay(DeltaTime);
		twobuttonmanager.UpdateButtonsForSignInManager(player, lerpmanager.Offset, out var PressedBack, out var PressedSignIn);
		if ((PressedBack || PressedSignIn) && nextstate == PVPGameState.None)
		{
			if (PressedSignIn)
			{
				nextstate = PVPGameState.QuitBackToMenu;
			}
			else
			{
				nextstate = PVPGameState.SigningSetUp;
			}
			lerpmanager.LerpOff();
		}
		if (nextstate == PVPGameState.None)
		{
			if (player.player.touchinput.ReleaseTapArray[0].X > 0f)
			{
				textdisplay.AutoCompleteParagraph();
			}
		}
		else if (!Exiting && lerpmanager.IsFullyLerpedOff)
		{
			Exiting = true;
			if (nextstate == PVPGameState.QuitBackToMenu)
			{
				Game1.nextgamestate = GameState.MenuSetUp;
				Game1.screenfade.BeginFade(FadeToBlack: true);
			}
			else
			{
				pvpgamestate = PVPGameState.SigningSetUp;
			}
		}
	}

	public void DrawQuitBackToMenuManager(SpriteBatch pointspritebatch)
	{
		uitiledbox.DrawFramebox(pointspritebatch, lerpmanager.Offset + ExtraOffset);
		textdisplay.DrawTextDisplay(pointspritebatch, lerpmanager.Offset + ExtraOffset);
		twobuttonmanager.DrawButtonsForSignInManager(pointspritebatch, lerpmanager.Offset);
	}
}
