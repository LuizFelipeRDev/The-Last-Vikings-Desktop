using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using SEngine;

namespace TinyNiceVikings.TownMenu.MapViewer.SpecialFrame;

internal class FrameSides
{
	private GameObject LeftSide;

	private GameObject RightSide;

	public FrameSides(float Width, int ParentDrawRectHeight)
	{
		LeftSide = new GameObject();
		LeftSide.DrawRect = new Rectangle(239, 326, 5, 147);
		LeftSide.vLocation = new Vector2(Width * -0.5f + 11f * SceneData.PixelScale, (float)ParentDrawRectHeight * SceneData.PixelScale);
		LeftSide.scale = SceneData.PixelScale;
		RightSide = new GameObject();
		RightSide.DrawRect = new Rectangle(404, 326, 5, 147);
		RightSide.DrawOrigin.X = RightSide.DrawRect.Width;
		RightSide.vLocation = new Vector2(0f - LeftSide.vLocation.X, (float)ParentDrawRectHeight * SceneData.PixelScale);
		RightSide.scale = SceneData.PixelScale;
	}

	public void UpdateFrameSides()
	{
	}

	public void DrawFrameSides(SpriteBatch pointspritebatch, Vector2 Offset)
	{
		LeftSide.Draw(pointspritebatch, AssetContainer.UISheet, Offset, new Vector2(LeftSide.scale, LeftSide.scale * Sengine.ScreenRatioUpwardsMultiplier.Y * Sengine.UltraWideSreenDownardsMultiplier));
		RightSide.Draw(pointspritebatch, AssetContainer.UISheet, Offset, new Vector2(RightSide.scale, RightSide.scale * Sengine.ScreenRatioUpwardsMultiplier.Y * Sengine.UltraWideSreenDownardsMultiplier));
		Offset.Y += (float)RightSide.DrawRect.Height * RightSide.scale;
		LeftSide.Draw(pointspritebatch, AssetContainer.UISheet, Offset, new Vector2(LeftSide.scale, LeftSide.scale * Sengine.ScreenRatioUpwardsMultiplier.Y * Sengine.UltraWideSreenDownardsMultiplier));
		RightSide.Draw(pointspritebatch, AssetContainer.UISheet, Offset, new Vector2(RightSide.scale, RightSide.scale * Sengine.ScreenRatioUpwardsMultiplier.Y * Sengine.UltraWideSreenDownardsMultiplier));
	}
}
