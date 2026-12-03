using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using SEngine;
using TinyNiceVikings.GenericUI;

namespace TinyNiceVikings.Gashapon.GachaRevealScreen.AwardHUD;

internal class Award_OKButton
{
	private UITextButton btn;

	public bool Active;

	private LerpHandler_Float lerper;

	public Award_OKButton()
	{
		btn = ButtonGetter.GetOKButton();
		lerper = new LerpHandler_Float();
		lerper.SetLerp(SetStartingSize: true, 400f, 0f, 2f);
		Active = false;
	}

	public bool UpdateAward_OKButton(float DeltaTime, Player player, bool UseReleaseTap = false)
	{
		bool result = false;
		if (Active)
		{
			if (UseReleaseTap)
			{
				if ((player.inputmap.BackTapped || player.player.touchinput.ReleaseTapArray[0].X >= 0f) && lerper.Value < 5f)
				{
					player.inputmap.ConsumBackButton();
					result = true;
				}
			}
			else if ((player.inputmap.BackTapped || player.player.touchinput.MultiTouchTapArray[0].X >= 0f) && lerper.Value < 5f)
			{
				player.inputmap.ConsumBackButton();
				result = true;
			}
			lerper.UpdateLerpHandler(DeltaTime);
		}
		return result;
	}

	public void DrawAward_OKButton(SpriteBatch pointspritebatch, Vector2 Offset)
	{
		if (Active)
		{
			btn.DrawButton(pointspritebatch, Offset + new Vector2(lerper.Value, 0f));
		}
	}
}
