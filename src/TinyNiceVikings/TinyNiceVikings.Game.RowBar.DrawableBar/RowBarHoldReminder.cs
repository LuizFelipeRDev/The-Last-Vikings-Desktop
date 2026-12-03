using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using SEngine;
using TinyNiceVikings.TownMenu.TextBoxBuutons;

namespace TinyNiceVikings.Game.RowBar.DrawableBar;

internal class RowBarHoldReminder
{
	private TapReminder tapreminder;

	private int HoldCounterAtBelowPointThree;

	private float HoldTimer;

	private float DisplayDelayTimer;

	private Vector2 ExtraOffset;

	private BoldHold_Message boldhold;

	public RowBarHoldReminder()
	{
		HoldCounterAtBelowPointThree = 0;
		tapreminder = new TapReminder(_IsHold: true);
		DisplayDelayTimer = 1f;
		ExtraOffset = new Vector2(0f, -80f * Sengine.ScreenRatioUpwardsMultiplier.Y);
		boldhold = new BoldHold_Message();
	}

	public void ReleasedOnValidZone()
	{
		HoldCounterAtBelowPointThree = 0;
	}

	public void UpdateRowBarHoldReminder(bool IsHeld, float DeltaTime, Vector2 Position, float OffsetY)
	{
		if (OffsetY != 0f)
		{
			if (tapreminder.fTargetAlpha != 0f)
			{
				tapreminder.SetAlpha(AlphaTargetOnly: false, 0.2f, 0f, 0f);
				tapreminder.bouncingarrow.SetAlpha(AlphaTargetOnly: false, 0.2f, 0f, 0f);
			}
		}
		else if (IsHeld)
		{
			HoldTimer += DeltaTime;
			if (DisplayDelayTimer <= 0f)
			{
				tapreminder.SetAlpha(AlphaTargetOnly: false, 0.2f, 0f, 1f);
				tapreminder.bouncingarrow.SetAlpha(AlphaTargetOnly: false, 0.2f, 0f, 1f);
			}
			DisplayDelayTimer = 0.4f;
		}
		else
		{
			if (HoldTimer > 0f && HoldTimer < 0.4f)
			{
				HoldCounterAtBelowPointThree++;
				DisplayDelayTimer = 0.4f;
				if (HoldCounterAtBelowPointThree > 3)
				{
					boldhold.ActiavteBoldHold();
					DisplayDelayTimer = 0.1f;
				}
			}
			else if (HoldTimer != 0f)
			{
				HoldCounterAtBelowPointThree = 0;
			}
			HoldTimer = 0f;
			DisplayDelayTimer -= DeltaTime;
		}
		boldhold.UpdateBoldHold_Message(DeltaTime, OffsetY);
		tapreminder.UpdateSCreenSpaceTapReminder(DeltaTime, Position + ExtraOffset);
	}

	public void DrawUpdateRowBarHoldReminder(SpriteBatch pointspritebatch, Vector2 ButtonPosition)
	{
		if (DisplayDelayTimer <= 0f)
		{
			tapreminder.DrawTapReminder(pointspritebatch);
		}
		boldhold.DrawBoldHold_Message(pointspritebatch);
	}
}
