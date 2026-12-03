using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using SEngine;

namespace TinyNiceVikings.TownMenu.World.TreeLayer;

internal class Waterfall : AnimatedGameObject
{
	public Waterfall()
	{
		DrawRect = new Rectangle(0, 462, 200, 115);
		SetUpAnimation(DrawRect, 4, StartOnRandomFrame: true, 0.09f, 0.09f, Game1.Rnd);
		scale = SceneData.PixelScale;
		SetDrawOriginToCentre();
		vLocation.X = -2000f;
		DrawOrigin.Y = DrawRect.Height;
		SetZDepth(SceneData.ZDepthOfBarrel);
	}

	public void UpdateWaterfall(float DeltaTime)
	{
		UpdateAnimation(DeltaTime);
	}

	public void DrawWaterfall(SpriteBatch pointspritebatch)
	{
		WorldOffsetDistanceDraw(pointspritebatch, AssetContainer.vikingCutscene, CheckCull: false, UseZDepthForScale: false, XOnly: true);
	}
}
