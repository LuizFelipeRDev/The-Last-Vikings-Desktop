using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using SEngine;

namespace TinyNiceVikings.TownMenu.World.MainLayer;

internal class GhostBank : GameObject
{
	internal static Vector2 GhostBankLocation;

	internal static Rectangle GhostBankRect = new Rectangle(902, 496, 76, 70);

	internal static Vector2 LocationOfGhostBank;

	private GameObject AnimatedGlow;

	private GameObject Front;

	public GhostBank()
	{
		DrawRect = GhostBankRect;
		scale = SceneData.PixelScale;
		SetDrawOriginToCentre();
		vLocation.X = -5550f;
		GhostBankLocation = vLocation;
		DrawOrigin.Y = (float)DrawRect.Height - SceneData.FloorHeight - 4f;
		SetZDepth(SceneData.ZDepthOfBarrel);
		LocationOfGhostBank = vLocation + new Vector2(0f, scale * (float)(-DrawRect.Height));
		AnimatedGlow = new GameObject();
		AnimatedGlow.DrawRect = new Rectangle(945, 433, 76, 62);
		AnimatedGlow.scale = scale;
		AnimatedGlow.DrawOrigin = DrawOrigin;
		AnimatedGlow.DrawOrigin.Y = (float)AnimatedGlow.DrawRect.Height - SceneData.FloorHeight - 4f;
		AnimatedGlow.vLocation = vLocation;
		AnimatedGlow.SetZDepth(SceneData.ZDepthOfBarrel);
		Front = new GameObject();
		Front.DrawRect = new Rectangle(979, 496, 42, 71);
		Front.scale = scale;
		Front.SetDrawOriginToCentre();
		Front.DrawOrigin.X -= 2f;
		Front.DrawOrigin.Y = (float)Front.DrawRect.Height - SceneData.FloorHeight - 4f;
		Front.vLocation = vLocation;
		Front.SetZDepth(SceneData.ZDepthOfBarrel);
	}

	public void UpdateGhostBank(float DeltaTime)
	{
		AnimatedGlow.AlphaCycle(1f, 1f, 0f);
		AnimatedGlow.UpdateColours(DeltaTime);
	}

	public void DrawGhostBank(SpriteBatch pointspritebatch)
	{
		WorldOffsetDistanceDraw(pointspritebatch, AssetContainer.SpriteSheet, CheckCull: false);
		AnimatedGlow.WorldOffsetDistanceDraw(pointspritebatch, AssetContainer.SpriteSheet, CheckCull: false);
		Front.WorldOffsetDistanceDraw(pointspritebatch, AssetContainer.SpriteSheet, CheckCull: false);
	}
}
