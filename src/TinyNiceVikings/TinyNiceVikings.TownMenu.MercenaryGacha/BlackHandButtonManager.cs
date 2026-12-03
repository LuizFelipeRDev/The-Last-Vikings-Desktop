using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using SEngine;
using TinyNiceVikings.GenericUI;

namespace TinyNiceVikings.TownMenu.MercenaryGacha;

internal class BlackHandButtonManager
{
	private UITextButton BackButton;

	private LerpHandler_Float lerper;

	private Vector2 Offset;

	private bool HasShownButtonAtLeastOnce;

	private bool IsActive;

	public BlackHandButtonManager()
	{
		BackButton = ButtonGetter.GetBackButton();
		BackButton.vLocation.X -= 70f;
		lerper = new LerpHandler_Float();
		lerper.SetLerp(SetStartingSize: true, -512f, 0f, 3f);
		HasShownButtonAtLeastOnce = false;
		Offset = new Vector2(lerper.Value, 0f);
		IsActive = false;
	}

	public void Activate()
	{
		IsActive = true;
	}

	public bool UpdateBlackHandButtonManager(float DeltaTime, Player player)
	{
		bool result = false;
		if (IsActive)
		{
			if (!HasShownButtonAtLeastOnce)
			{
				if (Math.Abs(Sengine.TargetWorldOriginandScale.X - Sengine.WorldOriginandScale.X) < 1f)
				{
					HasShownButtonAtLeastOnce = true;
				}
			}
			else
			{
				lerper.UpdateLerpHandler(DeltaTime);
				Offset = new Vector2(lerper.Value, 0f);
				if (Offset.X == 0f)
				{
					result = BackButton.IsClicked(player.player.touchinput, Offset);
					if (player.inputmap.BackTapped)
					{
						result = true;
						player.inputmap.ConsumBackButton();
					}
				}
			}
		}
		return result;
	}

	public void DrawBlackHandButtonManager(SpriteBatch pointspritebatch)
	{
		if (IsActive)
		{
			BackButton.DrawButton(pointspritebatch, Offset);
		}
	}
}
