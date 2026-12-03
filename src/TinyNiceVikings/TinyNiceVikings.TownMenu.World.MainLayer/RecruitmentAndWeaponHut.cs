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

	public void DrawRecruitmentAndWeaponHut(SpriteBatch pointspritebatch)
	{
		WorldOffsetDistanceDraw(pointspritebatch, AssetContainer.SpriteSheet, CheckCull: false);
	}
}
