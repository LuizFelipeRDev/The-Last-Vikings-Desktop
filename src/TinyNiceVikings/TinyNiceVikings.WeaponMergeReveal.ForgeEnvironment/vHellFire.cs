using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using SEngine;
using TinyNiceVikings.WeaponMergeReveal.ForgeData;

namespace TinyNiceVikings.WeaponMergeReveal.ForgeEnvironment;

internal class vHellFire : AnimatedGameObject
{
	public vHellFire()
	{
		scale = 3f;
		DrawRect = TinyNiceVikings.WeaponMergeReveal.ForgeData.ForgeData.GetFireRectangle();
		SetDrawOriginToCentre();
		DrawOrigin.Y = DrawRect.Height + 7;
		SetUpAnimation(DrawRect, 4, StartOnRandomFrame: true, 0.15f, 0.2f, Game1.Rnd);
		vLocation = new Vector2(0f, 0f);
	}

	public void UpdatevHellFire(float DeltaTime)
	{
		UpdateAnimation(DeltaTime);
	}

	public void DrawvHellFire(SpriteBatch pointspritebatch)
	{
		WorldOffsetDraw(pointspritebatch, AssetContainer.UISheetTwo, vLocation, scale, 0f);
	}
}
