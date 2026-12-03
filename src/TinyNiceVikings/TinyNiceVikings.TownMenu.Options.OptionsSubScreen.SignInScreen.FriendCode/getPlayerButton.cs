using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using SEngine;
using SEngine.Localization;
using TinyNiceVikings.GenericUI;

namespace TinyNiceVikings.TownMenu.Options.OptionsSubScreen.SignInScreen.FriendCode;

internal class getPlayerButton
{
	private UITextButton button;

	private LerpHandler_Float lerper;

	private bool CanBePressed;

	public getPlayerButton()
	{
		lerper = new LerpHandler_Float();
		lerper.SetLerp(SetStartingSize: true, 300f, 300f, 3f);
		button = new UITextButton(Localization.GetText(1667));
		button.vLocation = new Vector2(874f, 675f);
	}

	public void PressedKey(bool StringAtFullLength, string localplayersFirnedCode, string EntteredCode)
	{
		if (StringAtFullLength && localplayersFirnedCode != EntteredCode)
		{
			lerper.SetLerp(SetStartingSize: false, 0f, 0f, 3f);
			CanBePressed = true;
		}
		else
		{
			CanBePressed = false;
			lerper.SetLerp(SetStartingSize: false, 300f, 300f, 3f);
		}
	}

	public bool UpdategetPlayerButton(float DeltaTime, Player player, Vector2 LateralOffset)
	{
		bool result = false;
		lerper.UpdateLerpHandler(DeltaTime);
		if (lerper.Value == 0f && CanBePressed && LateralOffset.X == 0f)
		{
			result = button.IsClicked(player.player.touchinput, Vector2.Zero, 10f, 10f);
		}
		return result;
	}

	public void DrawgetPlayerButton(SpriteBatch pointspritebatch, Vector2 SubScreenOffset)
	{
		button.DrawButton(pointspritebatch, new Vector2(0f, lerper.Value) + SubScreenOffset);
	}
}
