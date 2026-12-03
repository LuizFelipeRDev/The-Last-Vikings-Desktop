using Microsoft.Xna.Framework.Graphics;
using SEngine;
using TinyNiceVikings.TownMenu;
using TinyNiceVikings.WeaponMergeReveal.ForgeData;

namespace TinyNiceVikings.WeaponMergeReveal.ForgeEnvironment;

internal class vForgeFloor : GameObject
{
	public vForgeFloor()
	{
		scale = 3f;
		DrawRect = TinyNiceVikings.WeaponMergeReveal.ForgeData.ForgeData.GetGroundRectangle();
		SetDrawOriginToCentre();
		DrawOrigin.Y = (float)DrawRect.Height - SceneData.FloorHeight;
	}

	public void UpdatevFloor()
	{
	}

	public void DrawvForgeFloor(SpriteBatch pointspritebatch)
	{
		WorldOffsetDraw(pointspritebatch, AssetContainer.UISheetTwo, vLocation, scale, 0f);
	}
}
