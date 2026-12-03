using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using SEngine;
using TinyNiceVikings.GenericUI;
using TinyNiceVikings.Network;
using TinyNiceVikings.TownMenu.Options.OptionsSubScreen.Pixona.PixonaSignIn;

namespace TinyNiceVikings.TownMenu.Options.OptionsSubScreen.Pixona.StateMachine_SignInFlow.PixonaSignIn;

internal class PixonaErrorHandler
{
	private UITiledFramebox uitiledbox;

	private Vector2 ExtraOffset;

	private TextDisplay textdisplay;

	private PixonaTwoButtonManager pixonebuttonmanager;

	public PixonaErrorHandler(ServerRequestErrorType errortype, Player player)
	{
		if (errortype == ServerRequestErrorType.Facebook_RejectAToken)
		{
			player.socialData.Removefacebook();
		}
		uitiledbox = new UITiledFramebox(10, 5, SceneData.PixelScale);
		int num = (int)errortype;
		textdisplay = new TextDisplay("THE PIXONA SERVER FAILED TO RESPOND TO THIS REQUEST, PEASE TRY AGAIN LATER, OR CONTACT SUPPORT, Error Code: " + num);
		ExtraOffset = Sengine.ReferenceScreenRes * 0.5f;
		pixonebuttonmanager = new PixonaTwoButtonManager();
		pixonebuttonmanager.SetForSignInFailed();
	}

	public void UpdatePixonaErrorHandler(float DeltaTime, out bool PressedBack, out bool PressedOK, Player player, Vector2 Offset)
	{
		textdisplay.UpdateTextDisplay(DeltaTime);
		pixonebuttonmanager.UpdateButtonsForSignInManager(player, Offset, out PressedBack, out PressedOK);
		if (player.player.touchinput.ReleaseTapArray[0].X >= 0f || player.inputmap.BackTapped)
		{
			textdisplay.AutoCompleteParagraph();
			player.inputmap.ConsumBackButton();
		}
	}

	public void DrawFacePixonaErrorHandler(SpriteBatch pointspritebatch, Vector2 Offset)
	{
		uitiledbox.DrawFramebox(pointspritebatch, Offset + ExtraOffset);
		textdisplay.DrawTextDisplay(pointspritebatch, Offset + ExtraOffset);
		pixonebuttonmanager.DrawButtonsForSignInManager(pointspritebatch, Offset);
	}
}
