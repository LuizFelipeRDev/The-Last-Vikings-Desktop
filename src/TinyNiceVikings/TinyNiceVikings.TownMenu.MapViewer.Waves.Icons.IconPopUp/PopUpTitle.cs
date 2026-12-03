using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using SEngine;
using TinyNiceVikings.GenericUI;

namespace TinyNiceVikings.TownMenu.MapViewer.Waves.Icons.IconPopUp;

internal class PopUpTitle : GameObject
{
	private string Title;

	public PopUpTitle()
	{
		Title = "LOST TO ODIN";
		scale = 4f;
		SetAllColours(ColourData.BrownTextColour.X, ColourData.BrownTextColour.Y, ColourData.BrownTextColour.Z);
		vLocation = new Vector2(0f, 25f * Sengine.ScreenRatioUpwardsMultiplier.Y);
	}

	public void SetTitle(string _Title)
	{
		Title = _Title;
	}

	public void UpdatePopUpTitle()
	{
	}

	public void DrawPopUpTitle(Vector2 Offset, SpriteBatch pointspritebatch)
	{
		TextFunctions.DrawJustifiedText(Title, scale, vLocation + Offset, GetColour(), fAlpha, AssetContainer.PixelFont, pointspritebatch);
	}
}
