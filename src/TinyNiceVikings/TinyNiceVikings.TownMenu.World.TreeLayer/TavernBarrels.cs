using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using SEngine;

namespace TinyNiceVikings.TownMenu.World.TreeLayer;

internal class TavernBarrels : GameObject
{
	public TavernBarrels()
	{
		DrawRect = new Rectangle(939, 346, 33, 34);
		scale = SceneData.PixelScale;
		SetDrawOriginToCentre();
		vLocation.X = -980f;
		DrawOrigin.Y = (float)DrawRect.Height - SceneData.FloorHeight - 3f;
		SetZDepth(SceneData.ZDepthOfBarrel);
	}

	public void UpdateTavernBarrels(float DeltaTime)
	{
	}

	public void DrawTavernBarrels(SpriteBatch pointspritebatch)
	{
		WorldOffsetDistanceDraw(pointspritebatch, AssetContainer.SpriteSheet, CheckCull: false);
	}
}
