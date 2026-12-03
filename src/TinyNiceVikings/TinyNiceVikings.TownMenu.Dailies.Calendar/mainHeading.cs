using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using SEngine;
using SEngine.Localization;
using TinyNiceVikings.GenericUI;

namespace TinyNiceVikings.TownMenu.Dailies.Calendar;

internal class mainHeading : GameObject
{
	private string TextToWrite;

	public mainHeading()
	{
		SetAllColours(ColourData.GoldTextColour);
		scale = AssetContainer.TextScaleSix;
		TextToWrite = Localization.GetText(1503);
		vLocation = new Vector2(512f, 40f);
	}

	public void DrawmainHeading(SpriteBatch pointspritebatch, Vector2 Offset)
	{
		TextFunctions.DrawJustifiedText(TextToWrite, scale * Sengine.UltraWideSreenDownardsMultiplier, vLocation + Offset, GetColour(), fAlpha, AssetContainer.RevisedPixelFont, pointspritebatch);
	}
}
