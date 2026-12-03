using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using SEngine;
using SEngine.Input;
using TinyNiceVikings.TownMenu;

namespace TinyNiceVikings.Game.RowBar.DrawableBar;

internal class RowButton : AnimatedGameObject
{
	public bool PressActive;

	private Rectangle TouchedRectum;

	private Rectangle UnTocuhedRectum;

	public bool ButtonIsHeld;

	private static int ExtraCollisionBufforForButtonTouch = 80;

	internal static Vector2 BTNPos = new Vector2(855f, 635f);

	private RowBarHoldReminder rowbarholdreminder;

	public RowButton(bool IsForLandBattle)
	{
		if (!IsForLandBattle)
		{
			BTNPos = new Vector2(855f, 635f);
		}
		PressActive = false;
		UnTocuhedRectum = new Rectangle(0, 210, 35, 38);
		TouchedRectum = new Rectangle(0, 249, 35, 38);
		DrawRect = UnTocuhedRectum;
		SetUpAnimation(DrawRect, 8, StartOnRandomFrame: false, 0.1f, 0.1f, Game1.Rnd);
		SetDrawOriginToCentre();
		scale = SceneData.PixelScale;
		vLocation = BTNPos;
		rowbarholdreminder = new RowBarHoldReminder();
	}

	public bool UpdateRowButton(TouchInput touchinput, out bool Untouch, float DeltaTime, Vector2 Offset, bool CanFillBar, bool IsForLandBattle)
	{
		bool result = false;
		Untouch = false;
		ButtonIsHeld = false;
		if (CanFillBar && Offset.Y == 0f)
		{
			if (IsForLandBattle)
			{
				if (touchinput.MultiTouchTapArray[0].X >= 0f)
				{
					if (FlagSettings.BlockNewLandBattleModifierBubbles)
					{
						Untouch = true;
					}
					else if (!(touchinput.MultiTouchTapArray[0].X <= 512f) || !(touchinput.MultiTouchTapArray[0].Y > 600f))
					{
						Untouch = true;
					}
				}
			}
			else
			{
				for (int i = 0; i < touchinput.MultiTouchTouchLocations.Length; i++)
				{
					if (touchinput.MultiTouchTouchLocations[i].X > 0f)
					{
						bool flag = false;
						if (touchinput.MultiTouchTouchLocations[i].X > 600f && touchinput.MultiTouchTouchLocations[i].Y > 300f)
						{
							flag = true;
						}
						if (flag)
						{
							ButtonIsHeld = true;
						}
					}
				}
				if (ButtonIsHeld)
				{
					if (!PressActive)
					{
						result = true;
						PressActive = true;
						DrawRect = TouchedRectum;
						SetUpAnimation(DrawRect, 8, StartOnRandomFrame: false, 0.4f, 0.4f, Game1.Rnd);
					}
				}
				else if (PressActive)
				{
					PressActive = false;
					Untouch = true;
					DrawRect = UnTocuhedRectum;
					SetUpAnimation(DrawRect, 8, StartOnRandomFrame: false, 0.1f, 0.1f, Game1.Rnd);
				}
			}
		}
		rowbarholdreminder.UpdateRowBarHoldReminder(ButtonIsHeld, DeltaTime, Offset + vLocation, Offset.Y);
		UpdateAnimation(DeltaTime);
		return result;
	}

	public void DrawRowButton(SpriteBatch pointspritebatch, Vector2 Offset)
	{
		Draw(pointspritebatch, AssetContainer.UISheet, Offset);
		rowbarholdreminder.DrawUpdateRowBarHoldReminder(pointspritebatch, Offset);
	}
}
