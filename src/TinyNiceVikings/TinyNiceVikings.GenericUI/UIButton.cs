using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using SEngine;
using SEngine.Input;
using TinyNiceVikings.TownMenu;

namespace TinyNiceVikings.GenericUI;

internal class UIButton : GameObject
{
	public UIButton()
	{
		scale = SceneData.PixelScale;
		bActive = true;
	}

	public bool IsClickedTapArray(TouchInput touchinput, Vector2 offset, float ExtraWidth = 0f, float ExtraHeight = 0f)
	{
		if (touchinput.MultiTouchTapArray[0].X >= 0f && bActive && MathStuff.CheckPointCollision(CollisionFromCentre: true, offset + vLocation, scale, (float)DrawRect.Width + ExtraWidth, ((float)DrawRect.Height + ExtraHeight) * Sengine.ScreenRatioUpwardsMultiplier.Y, touchinput.MultiTouchTapArray[0]))
		{
			return true;
		}
		return false;
	}

	public bool IsClicked(TouchInput touchinput, Vector2 offset, float ExtraWidth = 0f, float ExtraHeight = 0f, bool UseReleasTap = false)
	{
		if (touchinput.ReleaseTapArray[0].X >= 0f && bActive && MathStuff.CheckPointCollision(CollisionFromCentre: true, offset + vLocation, scale, (float)DrawRect.Width + ExtraWidth, ((float)DrawRect.Height * Sengine.ScreenRatioUpwardsMultiplier.Y + ExtraHeight) * Sengine.ScreenRatioUpwardsMultiplier.Y, touchinput.ReleaseTapArray[0]))
		{
			return true;
		}
		return false;
	}

	public virtual void DrawButton(SpriteBatch pointspritebatch, Vector2 offset, float Alpha = 1f)
	{
	}
}
