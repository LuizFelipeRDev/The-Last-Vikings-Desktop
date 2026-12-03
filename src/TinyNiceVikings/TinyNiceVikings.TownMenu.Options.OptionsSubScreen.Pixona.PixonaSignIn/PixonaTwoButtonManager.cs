using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using TinyNiceVikings.GenericUI;
using TinyNiceVikings.Icons;

namespace TinyNiceVikings.TownMenu.Options.OptionsSubScreen.Pixona.PixonaSignIn;

internal class PixonaTwoButtonManager
{
	private UIButton LeftButton = null;

	private UIButton RightButton = null;

	private bool BlockLeftButton;

	public PixonaTwoButtonManager()
	{
		BlockLeftButton = false;
	}

	public void SetForSignInFailed()
	{
		RightButton = new UITextButton("OK");
		RightButton.vLocation = new Vector2(512f, 500f);
		BlockLeftButton = true;
	}

	public void SetForLaunchPixona()
	{
		LeftButton = new UITextButton("BACK");
		LeftButton.vLocation = new Vector2(200f, 500f);
		RightButton = new UITextButton("LAUNCH PIXONA");
		RightButton.vLocation = new Vector2(730f, 500f);
		BlockLeftButton = false;
	}

	public void SetForLogInToFacebook()
	{
		LeftButton = new UITextButton("CANCEL");
		LeftButton.vLocation = new Vector2(200f, 500f);
		RightButton = new UIImageButton(IconData.GetRectange(IconData.SPRITE.FACEBOOK), IconData.GetTexture(IconData.SPRITE.FACEBOOK));
		RightButton.vLocation = new Vector2(850f, 500f);
		BlockLeftButton = false;
	}

	public void SetForQuitBackToShore()
	{
		LeftButton = new UITextButton("BACK");
		LeftButton.vLocation = new Vector2(200f, 500f);
		RightButton = new UITextButton("QUIT BATTLE");
		RightButton.vLocation = new Vector2(800f, 500f);
		BlockLeftButton = false;
	}

	public void UpdateButtonsForSignInManager(Player player, Vector2 Offset, out bool PressedBack, out bool PressedSignIn)
	{
		PressedBack = false;
		PressedSignIn = false;
		if (player.player.touchinput.ReleaseTapArray[0].X >= 0f)
		{
			if (!BlockLeftButton)
			{
				PressedBack = LeftButton.IsClicked(player.player.touchinput, Offset);
				if (Offset.X == 0f && player.inputmap.BackTapped)
				{
					PressedBack = true;
					player.inputmap.ConsumBackButton();
				}
			}
			PressedSignIn = RightButton.IsClicked(player.player.touchinput, Offset);
		}
		if (PressedBack | PressedSignIn)
		{
			player.player.touchinput.ReleaseTapArray[0] = new Vector2(-10000f, -10000f);
		}
	}

	public void DrawButtonsForSignInManager(SpriteBatch pointspritebatch, Vector2 Offset)
	{
		if (!BlockLeftButton)
		{
			LeftButton.DrawButton(pointspritebatch, Offset);
		}
		RightButton.DrawButton(pointspritebatch, Offset);
	}
}
