using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using SEngine;

namespace TinyNiceVikings.TownMenu.Dailies.Calendar;

internal class DayNumber : GameObject
{
	private string DrawMe;

	private GameObject Corner;

	public DayNumber(int Day)
	{
		DrawMe = (Day + 1).ToString() ?? "";
		scale = AssetContainer.TextScaleTwo;
		vLocation.Y -= 30f;
		vLocation.X -= 30f;
		Corner = new GameObject();
		Corner.DrawRect = new Rectangle(129, 160, 11, 11);
		Corner.vLocation = new Vector2(-45f, -45f * Sengine.ScreenRatioUpwardsMultiplier.Y);
		Corner.scale = 3f;
	}

	public void DrawDayNumber(SpriteBatch pointspritebatch, Vector2 Posution)
	{
		Corner.Draw(pointspritebatch, AssetContainer.UISheet, Posution);
		vLocation = new Vector2(-40f, -40f * Sengine.ScreenRatioUpwardsMultiplier.Y);
		SetAllColours(0.7f, 0.7f, 0.7f);
		TextFunctions.DrawTextWithDropShadow(DrawMe, scale, vLocation + Posution, GetColour(), fAlpha, AssetContainer.RevisedPixelFont, pointspritebatch, DrawWithDropShadow: false, RightJustified: false);
	}
}
