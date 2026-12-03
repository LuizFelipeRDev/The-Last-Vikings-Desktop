using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using SEngine;
using TinyNiceVikings.TownMenu;
using TinyNiceVikings.WeaponMergeReveal.ForgeData;

namespace TinyNiceVikings.WeaponMergeReveal.ForgeEnvironment;

internal class VCeilingRocks
{
	private GameObject CeilingRocksBack;

	private GameObject CeilingRocksMiddle;

	private GameObject CeilingRocksFront;

	private GameObject CeilingGlow;

	private GameObject CeilingGlow2;

	public VCeilingRocks()
	{
		CeilingRocksBack = new GameObject();
		CeilingRocksBack.DrawRect = TinyNiceVikings.WeaponMergeReveal.ForgeData.ForgeData.GetCeilingRocksBackRectangle();
		CeilingRocksBack.scale = SceneData.PixelScale;
		CeilingRocksBack.SetDrawOriginToCentre();
		CeilingRocksBack.DrawOrigin.Y = CeilingRocksBack.DrawRect.Height;
		CeilingRocksMiddle = new GameObject();
		CeilingRocksMiddle.DrawRect = TinyNiceVikings.WeaponMergeReveal.ForgeData.ForgeData.GetCeilingRocksMiddleRectangle();
		CeilingRocksMiddle.scale = SceneData.PixelScale;
		CeilingRocksMiddle.SetDrawOriginToCentre();
		CeilingRocksMiddle.DrawOrigin.Y = CeilingRocksMiddle.DrawRect.Height;
		CeilingRocksFront = new GameObject();
		CeilingRocksFront.DrawRect = TinyNiceVikings.WeaponMergeReveal.ForgeData.ForgeData.GetCeilingRocksFrontRectangle();
		CeilingRocksFront.scale = SceneData.PixelScale;
		CeilingRocksFront.SetDrawOriginToCentre();
		CeilingRocksFront.DrawOrigin.Y = CeilingRocksFront.DrawRect.Height;
		CeilingGlow = new GameObject();
		CeilingGlow.DrawRect = TinyNiceVikings.WeaponMergeReveal.ForgeData.ForgeData.GetCeilingGlowRectange();
		CeilingGlow.scale = SceneData.PixelScale;
		CeilingGlow.SetDrawOriginToCentre();
		CeilingGlow.DrawOrigin.Y = CeilingGlow.DrawRect.Height;
		CeilingGlow2 = new GameObject();
		CeilingGlow2.DrawRect = TinyNiceVikings.WeaponMergeReveal.ForgeData.ForgeData.GetCeilingGlow2Rectange();
		CeilingGlow2.scale = SceneData.PixelScale;
		CeilingGlow2.SetDrawOriginToCentre();
		CeilingGlow2.DrawOrigin.Y = CeilingGlow2.DrawRect.Height;
		CeilingRocksBack.vLocation = new Vector2(0f, -180f);
		CeilingRocksMiddle.vLocation = new Vector2(0f, -210f);
		CeilingRocksFront.vLocation = new Vector2(0f, -180f);
		CeilingGlow.vLocation = new Vector2(-19f, -171f);
		CeilingGlow2.vLocation = new Vector2(-19f, -171f);
	}

	public void UpdateVCeilingRocks(float DeltaTime)
	{
		CeilingGlow.AlphaCycle(0.8f, 0.7f, 0.2f);
		CeilingGlow.UpdateColours(DeltaTime);
		CeilingGlow2.AlphaCycle(0.3f, 0.3f, 0f);
		CeilingGlow2.UpdateColours(DeltaTime);
	}

	public void DrawVCeilingRocks(SpriteBatch pointspritebatch)
	{
		CeilingRocksBack.WorldOffsetDraw(pointspritebatch, AssetContainer.UISheetTwo, CeilingRocksBack.vLocation, CeilingRocksBack.scale, 0f);
		CeilingRocksMiddle.WorldOffsetDraw(pointspritebatch, AssetContainer.UISheetTwo, CeilingRocksMiddle.vLocation, CeilingRocksMiddle.scale, 0f);
		CeilingRocksFront.WorldOffsetDraw(pointspritebatch, AssetContainer.UISheetTwo, CeilingRocksFront.vLocation, CeilingRocksFront.scale, 0f);
		CeilingGlow.WorldOffsetDraw(pointspritebatch, AssetContainer.UISheetTwo, CeilingGlow.vLocation, CeilingGlow.scale, 0f);
		CeilingGlow2.WorldOffsetDraw(pointspritebatch, AssetContainer.UISheetTwo, CeilingGlow2.vLocation, CeilingGlow.scale, 0f);
	}
}
