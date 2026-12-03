using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using SEngine;

namespace TinyNiceVikings.TownMenu.MapViewer.Icons;

internal class StageNumber : GameObject
{
	private string StageString;

	public StageNumber(int WaveNumber, int Wave)
	{
		StageString = (WaveNumber + 1 + Wave * 25).ToString() ?? "";
		scale = 3f;
		SetAllColours(0.2f, 0.3f, 0.3f);
		Vector2 vector = SpringFontUtil.MeasureString(StageString, AssetContainer.PixelFont);
		vLocation.X = 0f - vector.X * scale * 0.5f;
		vLocation.Y = -65f * Sengine.ScreenRatioUpwardsMultiplier.Y;
	}

	public void UpdateStageNumber()
	{
	}

	public void DrawStageNumber(SpriteBatch pointspritebatch, Vector2 Offset)
	{
		TextFunctions.DrawTextWithDropShadow(StageString, scale, vLocation + Offset, GetColour(), fAlpha, AssetContainer.PixelFont, pointspritebatch, DrawWithDropShadow: false, RightJustified: false);
	}
}
