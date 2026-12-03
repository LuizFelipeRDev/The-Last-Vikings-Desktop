using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using SEngine;
using TinyNiceVikings.Vallhalla.ValhallaData;

namespace TinyNiceVikings.Vallhalla.ValhallaEnvironment;

internal class VMountains
{
	private GameObject MountainBack;

	private GameObject MountainBack2;

	private GameObject MountainMiddle;

	private GameObject MountainFront;

	public VMountains()
	{
		MountainBack = new GameObject();
		MountainBack.DrawRect = ValahallaData.GetMountainFurthestRectangle();
		MountainBack.scale = 2f;
		MountainBack.SetDrawOriginToCentre();
		MountainBack.DrawOrigin.Y = MountainBack.DrawRect.Height + 40;
		MountainBack2 = new GameObject();
		MountainBack2.DrawRect = ValahallaData.GetMountainFurthestRectangle2();
		MountainBack2.scale = 2f;
		MountainBack2.SetDrawOriginToCentre();
		MountainBack2.DrawOrigin.Y = MountainBack2.DrawRect.Height + 43;
		MountainMiddle = new GameObject();
		MountainMiddle.DrawRect = ValahallaData.GetMountainMiddleRectangle();
		MountainMiddle.scale = 2f;
		MountainMiddle.SetDrawOriginToCentre();
		MountainMiddle.DrawOrigin.Y = MountainMiddle.DrawRect.Height;
		MountainFront = new GameObject();
		MountainFront.DrawRect = ValahallaData.GetMountainFrontRectangle();
		MountainFront.scale = 2f;
		MountainFront.SetDrawOriginToCentre();
		MountainFront.DrawOrigin.Y = MountainFront.DrawRect.Height;
		MountainBack.vLocation = new Vector2(0f, 0f);
		MountainBack.SetZDepth(0.7f);
		MountainBack2.vLocation = new Vector2(0f, 0f);
		MountainBack2.SetZDepth(0.7f);
		MountainMiddle.vLocation = new Vector2(0f, 0f);
		MountainMiddle.SetZDepth(0.6f);
		MountainFront.vLocation = new Vector2(0f, 0f);
		MountainFront.SetZDepth(0.4f);
		RenderMath.SetToHorizonRelativeForOffsetZoomOrigin(ref MountainBack.vLocation, MountainBack.GetZDepth());
		RenderMath.SetToHorizonRelativeForOffsetZoomOrigin(ref MountainBack2.vLocation, MountainBack2.GetZDepth());
		RenderMath.SetToHorizonRelativeForOffsetZoomOrigin(ref MountainMiddle.vLocation, MountainMiddle.GetZDepth());
		RenderMath.SetToHorizonRelativeForOffsetZoomOrigin(ref MountainFront.vLocation, MountainFront.GetZDepth());
	}

	public void UpdateVMountains()
	{
	}

	public void DrawVMountains(SpriteBatch pointspritebatch)
	{
		MountainBack.WorldOffsetDistanceDraw(pointspritebatch, AssetContainer.UISheetTwo, CheckCull: false, UseZDepthForScale: false, XOnly: false, YOnly: true);
		MountainBack.vLocation.X = -150f;
		MountainBack2.WorldOffsetDistanceDraw(pointspritebatch, AssetContainer.UISheetTwo, CheckCull: false, UseZDepthForScale: false, XOnly: false, YOnly: true);
		MountainBack2.vLocation.X = 420f;
		MountainMiddle.WorldOffsetDistanceDraw(pointspritebatch, AssetContainer.UISheetTwo, CheckCull: false, UseZDepthForScale: false, XOnly: false, YOnly: true);
		MountainFront.vLocation.X = 55f;
		MountainFront.WorldOffsetDistanceDraw(pointspritebatch, AssetContainer.UISheetTwo, CheckCull: false, UseZDepthForScale: false, XOnly: false, YOnly: true);
	}
}
