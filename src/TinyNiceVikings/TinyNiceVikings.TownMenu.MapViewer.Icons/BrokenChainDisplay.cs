using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using SEngine;

namespace TinyNiceVikings.TownMenu.MapViewer.Icons;

internal class BrokenChainDisplay : GameObject
{
	public BrokenChainDisplay()
	{
		DrawRect = new Rectangle(563, 24, 15, 15);
		scale = SceneData.PixelScale;
		SetDrawOriginToCentre();
	}

	public void UpdateBrokenChainDisplay(float DeltaTime)
	{
		AlphaCycle(0.5f, 1f, 0.2f);
		UpdateColours(DeltaTime);
	}

	public void DRawBrokenChainDisplay(SpriteBatch pointspritebatch, Vector2 Offset)
	{
		Draw(pointspritebatch, AssetContainer.SpriteSheet2, Offset);
	}
}
