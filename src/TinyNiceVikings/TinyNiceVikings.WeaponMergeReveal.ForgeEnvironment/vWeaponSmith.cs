using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using SEngine;
using TinyNiceVikings.WeaponMergeReveal.ForgeData;

namespace TinyNiceVikings.WeaponMergeReveal.ForgeEnvironment;

internal class vWeaponSmith : AnimatedGameObject
{
	public vWeaponSmith()
	{
		scale = 3f;
		DrawRect = TinyNiceVikings.WeaponMergeReveal.ForgeData.ForgeData.GetWeaponSmithRectangle();
		SetDrawOriginToCentre();
		DrawOrigin.Y = DrawRect.Height + 31;
		SetUpAnimation(DrawRect, 4, StartOnRandomFrame: true, 0.05f, 0.3f, Game1.Rnd);
		vLocation = new Vector2(0f, 0f);
	}

	public void UpdatevWeaponSmith(float DeltaTime)
	{
		UpdateAnimation(DeltaTime);
	}

	public void DrawvWeaponSmith(SpriteBatch pointspritebatch)
	{
		WorldOffsetDraw(pointspritebatch, AssetContainer.UISheetTwo, vLocation, scale, 0f);
	}
}
