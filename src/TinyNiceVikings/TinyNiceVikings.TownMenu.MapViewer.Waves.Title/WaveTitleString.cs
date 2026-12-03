using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using SEngine;
using SEngine.Localization;
using TinyNiceVikings.GenericUI;

namespace TinyNiceVikings.TownMenu.MapViewer.Waves.Title;

internal class WaveTitleString : GameObject
{
	private string TitleName;

	public WaveTitleString(int WaveNumber)
	{
		TitleName = Localization.GetText(2063) + (WaveNumber + 1);
		vLocation = new Vector2(0f, 0f);
		scale = 4f;
		SetAllColours(ColourData.GoldTextColour.X, ColourData.GoldTextColour.Y, ColourData.GoldTextColour.Z);
	}

	public void DrawWaveTitleString(SpriteBatch pointspritebatch, Vector2 Offset)
	{
		vLocation = new Vector2(-40f, 8f);
		TextFunctions.DrawTextWithDropShadow(TitleName, scale, vLocation + Offset, GetColour(), fAlpha, AssetContainer.PixelFont, pointspritebatch, DrawWithDropShadow: false, RightJustified: false);
	}
}
