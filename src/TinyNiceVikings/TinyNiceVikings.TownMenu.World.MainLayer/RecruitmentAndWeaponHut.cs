using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using SEngine;

namespace TinyNiceVikings.TownMenu.World.MainLayer;

internal class RecruitmentAndWeaponHut : GameObject
{
	internal static Rectangle HutRect = new Rectangle(749, 346, 189, 86);

	internal static float HutXLoc = -1850f;

	public RecruitmentAndWeaponHut()
	{
		DrawRect = HutRect;
		scale = SceneData.PixelScale;
		SetDrawOriginToCentre();
		vLocation.X = HutXLoc;
		DrawOrigin.Y = (float)DrawRect.Height - SceneData.FloorHeight + 8f;
		SetZDepth(SceneData.ZDepthOfFrontTrees);
	}

	public void UpdateRecruitmentAndWeaponHut(float DeltaTime)
	{
	}

	internal static Rectangle GetFocusScreenRect()
	{
		float scale = SceneData.PixelScale;
		Vector2 anchor = RenderMath.TranslateWorldOffsetDistanceToScreenSpace(new Vector2(HutXLoc, 0f), 1f - SceneData.ZDepthOfFrontTrees);
		Vector2 drawOrigin = new Vector2((float)HutRect.Width * 0.5f, (float)HutRect.Height - SceneData.FloorHeight + 8f);
		return new Rectangle((int)(anchor.X - drawOrigin.X * scale), (int)(anchor.Y - drawOrigin.Y * scale), (int)((float)HutRect.Width * scale), (int)((float)HutRect.Height * scale));
	}

	public void DrawRecruitmentAndWeaponHut(SpriteBatch pointspritebatch)
	{
		WorldOffsetDistanceDraw(pointspritebatch, AssetContainer.SpriteSheet, CheckCull: false);
	}
}
