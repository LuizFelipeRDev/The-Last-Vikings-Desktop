using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using SEngine;
using SEngine.Localization;
using TinyNiceVikings.GenericUI;

namespace TinyNiceVikings.TownMenu.ReturnFromRaid.EventResults;

internal class TimeError : GameObject
{
	public TimeError()
	{
		SetAllColours(ColourData.GoldTextColour);
		scale = AssetContainer.TextScaleFour;
		vLocation = new Vector2(512f, 250f * Sengine.ScreenRatioUpwardsMultiplier.Y);
	}

	public void DrawTimeError(SpriteBatch pointspritebatch, Vector2 Offset)
	{
		TextFunctions.DrawJustifiedText(Localization.GetText(1544), AssetContainer.TextScaleSix, vLocation + Offset, Color.DarkRed, fAlpha, AssetContainer.RevisedPixelFont, pointspritebatch);
		Vector2 vector = new Vector2(0f, 50f * Sengine.ScreenRatioUpwardsMultiplier.Y);
		TextFunctions.DrawJustifiedText(Localization.GetText(1545), AssetContainer.TextScaleFour, vLocation + Offset + vector, GetColour(), fAlpha, AssetContainer.RevisedPixelFont, pointspritebatch);
		vector.Y += 40f * Sengine.ScreenRatioUpwardsMultiplier.Y;
		TextFunctions.DrawJustifiedText(Localization.GetText(1546), AssetContainer.TextScaleFour, vLocation + Offset + vector, GetColour(), fAlpha, AssetContainer.RevisedPixelFont, pointspritebatch);
	}
}
