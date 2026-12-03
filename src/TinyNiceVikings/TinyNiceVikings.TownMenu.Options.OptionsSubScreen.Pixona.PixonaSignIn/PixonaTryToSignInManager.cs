using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using SEngine;
using TinyNiceVikings.GenericUI;

namespace TinyNiceVikings.TownMenu.Options.OptionsSubScreen.Pixona.PixonaSignIn;

internal class PixonaTryToSignInManager
{
	private UITiledFramebox uitiledbox;

	private Vector2 ExtraOffset;

	private TryToSignInText signintext;

	private PixonaTwoButtonManager pixonebuttonmanager;

	public PixonaTryToSignInManager()
	{
		uitiledbox = new UITiledFramebox(10, 5, SceneData.PixelScale);
		signintext = new TryToSignInText();
		ExtraOffset = Sengine.ReferenceScreenRes * 0.5f;
		pixonebuttonmanager = new PixonaTwoButtonManager();
		pixonebuttonmanager.SetForLogInToFacebook();
	}

	public void UpdatePixonaTryToSignInManager(float DeltaTime, out bool PressedBack, out bool PressedSignIn, Player player, Vector2 Offset)
	{
		signintext.UpdateTryToSignInText(DeltaTime);
		pixonebuttonmanager.UpdateButtonsForSignInManager(player, Offset, out PressedBack, out PressedSignIn);
		if (player.player.touchinput.ReleaseTapArray[0].X >= 0f)
		{
			signintext.TryToCompleteParagraph();
		}
	}

	public void DrawPixonaTryToSignInManager(SpriteBatch pointspritebatch, Vector2 Offset)
	{
		uitiledbox.DrawFramebox(pointspritebatch, Offset + ExtraOffset);
		signintext.DrawTryToSignInText(pointspritebatch, Offset + ExtraOffset);
		pixonebuttonmanager.DrawButtonsForSignInManager(pointspritebatch, Offset);
	}
}
