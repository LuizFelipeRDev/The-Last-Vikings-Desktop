using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using SEngine;

namespace TinyNiceVikings.TownMenu.World.TreeLayer;

internal class HallOfLootAnimatedWindow : GameObject
{
	private Rectangle BaseRect;

	private GameObject AnimatedWindowBack;

	public HallOfLootAnimatedWindow()
	{
		BaseRect = new Rectangle(904, 580, 38, 60);
		DrawRect = BaseRect;
		scale = SceneData.PixelScale;
		SetDrawOriginToCentre();
		vLocation.X = -1060f;
		DrawOrigin.Y = DrawRect.Height + 61;
		vLocation.Y = SceneData.FloorHeight;
		SetZDepth(SceneData.ZDepthOfBarrel);
		AnimatedWindowBack = new GameObject();
		AnimatedWindowBack.DrawRect = DrawRect;
		AnimatedWindowBack.DrawRect.X = 943;
		AnimatedWindowBack.scale = scale;
		AnimatedWindowBack.DrawOrigin = DrawOrigin;
		AnimatedWindowBack.vLocation = vLocation;
		AnimatedWindowBack.SetZDepth(SceneData.ZDepthOfBarrel);
	}

	public void UpdateHallOfLootAnimatedWindow(float DeltaTime)
	{
		AlphaCycle(0.8f, 1f, 0f);
		UpdateColours(DeltaTime);
	}

	public void DrawHallOfLootAnimatedWindow(SpriteBatch pointspritebatch)
	{
		AnimatedWindowBack.WorldOffsetDistanceDraw(pointspritebatch, AssetContainer.SpriteSheet, CheckCull: false);
		WorldOffsetDistanceDraw(pointspritebatch, AssetContainer.SpriteSheet, CheckCull: false);
	}
}
