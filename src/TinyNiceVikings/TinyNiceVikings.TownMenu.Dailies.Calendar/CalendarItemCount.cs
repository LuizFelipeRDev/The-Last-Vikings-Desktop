using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using SEngine;

namespace TinyNiceVikings.TownMenu.Dailies.Calendar;

internal class CalendarItemCount : GameObject
{
	private string DrawMe;

	public CalendarItemCount(bool isUnlocked, int CNT, bool HasBeenUnlocked)
	{
		DrawMe = "x" + CNT;
		scale = AssetContainer.TextBoxTextSize;
		vLocation.X = SpringFontUtil.MeasureString(DrawMe, AssetContainer.RevisedPixelFont).X * scale * -0.5f;
		vLocation.Y += 7f * Sengine.ScreenRatioUpwardsMultiplier.Y;
		if (HasBeenUnlocked)
		{
			scale = AssetContainer.TextScaleTwo;
			vLocation.Y += 10f * Sengine.ScreenRatioUpwardsMultiplier.Y;
			vLocation.X += 20f;
		}
	}

	public void DrawCalendarItemCount(SpriteBatch pointspritebatch, Vector2 Posution)
	{
		TextFunctions.DrawTextWithDropShadow(DrawMe, scale, vLocation + Posution, GetColour(), fAlpha, AssetContainer.RevisedPixelFont, pointspritebatch, DrawWithDropShadow: false, RightJustified: false);
	}
}
