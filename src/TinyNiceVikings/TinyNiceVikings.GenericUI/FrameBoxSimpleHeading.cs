using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using SEngine;

namespace TinyNiceVikings.GenericUI;

internal class FrameBoxSimpleHeading : GameObject
{
	private string Text;

	public FrameBoxSimpleHeading(UITiledFramebox framebox, string TextToDraw)
	{
		SetAllColours(ColourData.BrownTextColour.X, ColourData.BrownTextColour.Y, ColourData.BrownTextColour.Z);
		Text = TextToDraw;
		scale = 5f;
		vLocation = new Vector2(0f, 25f * Sengine.ScreenRatioUpwardsMultiplier.Y);
		vLocation.Y -= framebox.GetTotalHeight() * 0.5f;
	}

	public void DrawFrameBoxSimpleHeading(Vector2 Offset, SpriteBatch pointspritebatch)
	{
		TextFunctions.DrawJustifiedText(Text, scale, Offset + vLocation, GetColour(), 1f, AssetContainer.PixelFont, pointspritebatch);
	}
}
