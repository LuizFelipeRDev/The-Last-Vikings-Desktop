using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using SEngine;

namespace TinyNiceVikings.TownMenu.World.TreeLayer;

internal class TunnelOfTimeSignboard : AnimatedGameObject
{
	public TunnelOfTimeSignboard()
	{
		DrawRect = new Rectangle(0, 962, 40, 43);
		scale = SceneData.PixelScale;
		SetDrawOriginToCentre();
		vLocation.X = -3470f;
		DrawOrigin.Y = (float)DrawRect.Height - SceneData.FloorHeight + 6f;
		SetZDepth(SceneData.ZDepthOfFrontTrees);
		SetUpAnimation(DrawRect, 3, StartOnRandomFrame: true, 0.15f, 0.3f, Game1.Rnd);
	}

	public void UpdateTunnelOfTimeSignboard(float DeltaTime)
	{
		UpdateAnimation(DeltaTime);
	}

	public void DrawTunnelOfTimeSignboard(SpriteBatch pointspritebatch)
	{
		WorldOffsetDistanceDraw(pointspritebatch, AssetContainer.SpriteSheet, CheckCull: false);
	}
}
