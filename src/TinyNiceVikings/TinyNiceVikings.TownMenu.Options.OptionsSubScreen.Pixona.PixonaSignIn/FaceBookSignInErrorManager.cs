using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using SEngine;
using TinyNiceVikings.GenericUI;
using TinyNiceVikings.TownMenu.Options.OptionsSubScreen.Pixona.SignInFailed;

namespace TinyNiceVikings.TownMenu.Options.OptionsSubScreen.Pixona.PixonaSignIn;

internal class FaceBookSignInErrorManager
{
	private UITiledFramebox uitiledbox;

	private Vector2 ExtraOffset;

	private TextDisplay textdisplay;

	private PixonaTwoButtonManager pixonebuttonmanager;

	public FaceBookSignInErrorManager(bool WasConflict, Player player)
	{
		uitiledbox = new UITiledFramebox(10, 5, SceneData.PixelScale);
		if (WasConflict)
		{
			textdisplay = new TextDisplay(SignInFailedStringData.GetFacebookConflictText(player.socialData.GetMainDisplayName()));
		}
		else
		{
			textdisplay = new TextDisplay(SignInFailedStringData.GetFacebookFailToSignInText());
		}
		ExtraOffset = Sengine.ReferenceScreenRes * 0.5f;
		pixonebuttonmanager = new PixonaTwoButtonManager();
		pixonebuttonmanager.SetForSignInFailed();
	}

	public void UpdateFaceBookSignInErrorManager(float DeltaTime, out bool PressedBack, out bool PressedOK, Player player, Vector2 Offset)
	{
		textdisplay.UpdateTextDisplay(DeltaTime);
		pixonebuttonmanager.UpdateButtonsForSignInManager(player, Offset, out PressedBack, out PressedOK);
		if (player.player.touchinput.ReleaseTapArray[0].X >= 0f || player.inputmap.BackTapped)
		{
			textdisplay.AutoCompleteParagraph();
			player.inputmap.ConsumBackButton();
		}
	}

	public void DrawFaceBookSignInErrorManager(SpriteBatch pointspritebatch, Vector2 Offset)
	{
		uitiledbox.DrawFramebox(pointspritebatch, Offset + ExtraOffset);
		textdisplay.DrawTextDisplay(pointspritebatch, Offset + ExtraOffset);
		pixonebuttonmanager.DrawButtonsForSignInManager(pointspritebatch, Offset);
	}
}
