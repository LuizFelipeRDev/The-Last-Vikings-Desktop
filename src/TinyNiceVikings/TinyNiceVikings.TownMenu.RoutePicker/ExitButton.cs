using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using SEngine;
using TinyNiceVikings.GenericUI;

namespace TinyNiceVikings.TownMenu.RoutePicker;

internal class ExitButton
{
	private UITextButton BackBtn;

	private LerpHandler_Float lerper;

	private bool Exiting;

	public bool IsOnScreen => lerper.Value == 0f;

	internal UITextButton BackButton => BackBtn;

	public ExitButton()
	{
		BackBtn = ButtonGetter.GetBackButton();
		lerper = new LerpHandler_Float();
		lerper.SetLerp(SetStartingSize: true, -512f, 0f, 3f);
		Exiting = false;
	}

	public void LerpOff()
	{
		if (!Exiting)
		{
			Exiting = true;
			lerper.SetLerp(SetStartingSize: true, 0f, -256f, 3f);
		}
	}

	public bool UpdateExitButton(float DeltaTime, Player player, bool GettingReadyForMercenaries)
	{
		lerper.UpdateLerpHandler(DeltaTime);
		bool flag = false;
		if (lerper.Value == 0f && !GettingReadyForMercenaries)
		{
			flag = BackBtn.IsClicked(player.player.touchinput, Vector2.Zero);
			if (flag || player.inputmap.BackTapped)
			{
				player.inputmap.ConsumBackButton();
				flag = true;
				LerpOff();
			}
		}
		return flag;
	}

	public void DrawExitButton(SpriteBatch pointspritebatch)
	{
		BackBtn.DrawButton(pointspritebatch, new Vector2(lerper.Value, 0f));
	}
}
