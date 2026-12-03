using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using SEngine;
using TinyNiceVikings.GenericUI;

namespace TinyNiceVikings.TownMenu.MapViewer.Icons;

internal class IconGlow : GameObject
{
	public IconGlow()
	{
		DrawRect = new Rectangle(613, 177, 25, 25);
		scale = SceneData.PixelScale;
		SetDrawOriginToCentre();
		SetAllColours(ColourData.BrightGoldTextColour.X, ColourData.BrightGoldTextColour.Y, ColourData.BrightGoldTextColour.Z);
	}

	public void UpdateUpdatIconGlow(float DeltaTime)
	{
		AlphaCycle(0.5f, 0.9f, 0.4f);
		UpdateColours(DeltaTime);
	}

	public void DrawIconGlow(SpriteBatch pointspritebatch, Vector2 Offset)
	{
		Draw(pointspritebatch, AssetContainer.UISheet, Offset);
	}
}
