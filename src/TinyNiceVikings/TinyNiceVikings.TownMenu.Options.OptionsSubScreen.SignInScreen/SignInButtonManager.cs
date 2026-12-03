using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using SEngine;
using TinyNiceVikings.GenericUI;

namespace TinyNiceVikings.TownMenu.Options.OptionsSubScreen.SignInScreen;

internal class SignInButtonManager
{
	private UITextButton backbutton;

	private LerpHandler_Float lerper;

	public SignInButtonManager()
	{
		lerper = new LerpHandler_Float();
		lerper.SetLerp(SetStartingSize: true, -300f, 0f, 3f);
		backbutton = ButtonGetter.GetBackButton();
	}

	public bool UpdateSignInButtonManager(float DeltaTime, Player player, bool IsExiting)
	{
		bool flag = false;
		lerper.UpdateLerpHandler(DeltaTime);
		if (lerper.Value == 0f && !IsExiting)
		{
			flag = backbutton.IsClicked(player.player.touchinput, Vector2.Zero);
			if (player.inputmap.BackTapped)
			{
				flag = true;
				player.inputmap.ConsumBackButton();
			}
			if (flag)
			{
				lerper.SetLerp(SetStartingSize: true, 0f, -300f, 3f);
			}
		}
		return flag;
	}

	public void DrawSignInButtonManager(SpriteBatch pointspritebatch, Vector2 Offset)
	{
		backbutton.DrawButton(pointspritebatch, new Vector2(lerper.Value, 0f) + Offset);
	}
}
