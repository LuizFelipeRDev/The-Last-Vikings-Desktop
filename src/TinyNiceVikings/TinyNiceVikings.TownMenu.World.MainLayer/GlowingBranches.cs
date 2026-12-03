using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using SEngine;
using TinyNiceVikings.TownMenu.World.FrontTreeLayer;

namespace TinyNiceVikings.TownMenu.World.MainLayer;

internal class GlowingBranches : GameObject
{
	internal static int GlowingBranchesFrame;

	private float Timer;

	private Rectangle BaseRect;

	public GlowingBranches()
	{
		BaseRect = new Rectangle(0, 391, 301, 80);
		DrawRect = BaseRect;
		scale = SceneData.PixelScale;
		SetDrawOriginToCentre();
		vLocation.X = 0f;
		DrawOrigin.Y = (float)DrawRect.Height - SceneData.FloorHeight - 40f;
		SetZDepth(SceneData.ZDepthOfGlowingBranches);
		GlowingBranchesFrame = 0;
		DrawRect = BaseRect;
	}

	public void UpdateGlowingBranches(float DeltaTime)
	{
		if (FireglowAnimation.GlowFrameSwitch)
		{
			if (FireglowAnimation.FireglowFrame == 0)
			{
				DrawRect = BaseRect;
			}
			else
			{
				DrawRect.X = 302;
			}
		}
	}

	public void DrawGlowingBranches(SpriteBatch pointspritebatch)
	{
		WorldOffsetDistanceDraw(pointspritebatch, AssetContainer.SpriteSheet, CheckCull: false);
	}
}
