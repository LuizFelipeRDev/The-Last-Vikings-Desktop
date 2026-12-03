using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using SEngine;
using TinyNiceVikings.GenericUI;

namespace TinyNiceVikings.Adverrtising.StaminaRewardScreen;

internal class OKBtnManger
{
	private UITextButton btn;

	private LerpHandler_Float lerper;

	private bool IsActive;

	public OKBtnManger()
	{
		IsActive = false;
		btn = ButtonGetter.GetOKButton();
		lerper = new LerpHandler_Float();
		lerper.SetLerp(SetStartingSize: true, 400f, 0f, 3f);
	}

	public bool UpdateOKBtnManger(float DeltaTime, Vector2 Offset, Player player)
	{
		bool result = false;
		if (Math.Abs(Offset.X) < 0.1f)
		{
			IsActive = true;
		}
		if (IsActive)
		{
			lerper.UpdateLerpHandler(DeltaTime);
			if (lerper.Value == 0f)
			{
				result = btn.IsClicked(player.player.touchinput, Offset);
			}
		}
		return result;
	}

	public void DrawOKBtnManger(SpriteBatch pointspritebatch, Vector2 Offset)
	{
		Offset = new Vector2(lerper.Value, 0f);
		btn.DrawButton(pointspritebatch, Offset);
	}
}
