using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using SEngine;
using TinyNiceVikings.GenericUI;

namespace TinyNiceVikings.TownMenu.Options.OptionsSubScreen.SignInScreen;

internal class backButtonHandler
{
	private UITextButton back;

	private bool HasStartedExit;

	public LerpHandler_Float lerper;

	private bool HasBeenActive;

	public backButtonHandler()
	{
		lerper = new LerpHandler_Float();
		lerper.SetLerp(SetStartingSize: true, 200f, 0f, 3f);
		HasBeenActive = false;
		back = ButtonGetter.GetBackButton();
	}

	public bool UpdatebackButtonHandler(float DeltaTime, Player player, Vector2 Offset)
	{
		bool flag = false;
		if (Offset.X == 0f || HasBeenActive)
		{
			HasBeenActive = true;
			lerper.UpdateLerpHandler(DeltaTime);
			if (Offset.X == 0f && lerper.Value == 0f)
			{
				flag = back.IsClicked(player.player.touchinput, Vector2.Zero, 5f, 10f);
				if (player.inputmap.BackTapped)
				{
					flag = true;
					player.inputmap.ConsumBackButton();
				}
				if (flag)
				{
					lerper.SetLerp(SetStartingSize: false, 200f, 200f, 3f);
				}
			}
		}
		return flag;
	}

	public void DrawbackButtonHandler(SpriteBatch pointspritebatch)
	{
		back.DrawButton(pointspritebatch, new Vector2(0f, lerper.Value));
	}
}
