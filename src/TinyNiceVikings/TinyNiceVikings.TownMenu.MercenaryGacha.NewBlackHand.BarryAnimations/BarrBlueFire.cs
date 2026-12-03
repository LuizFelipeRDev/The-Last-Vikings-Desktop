using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using SEngine;

namespace TinyNiceVikings.TownMenu.MercenaryGacha.NewBlackHand.BarryAnimations;

internal class BarrBlueFire : AnimatedGameObject
{
	public BarrBlueFire()
	{
		SetUpAnimation(new Rectangle(0, 192, 33, 45), 4, StartOnRandomFrame: false, 0.08f, 0.08f, Game1.Rnd);
		PlayOnlyOnce = true;
		bActive = false;
		scale = 3f;
		DrawOrigin = new Vector2(20f, 176f);
		bActive = true;
	}

	public bool UpdateBarrBlueFire(float DeltaTime)
	{
		bool flag = false;
		if (bActive)
		{
			flag = UpdateAnimation(DeltaTime);
			if (flag)
			{
				bActive = false;
			}
		}
		return flag;
	}

	public void DrawBarryBlueFire(SpriteBatch pointspritebatch)
	{
		if (bActive)
		{
			WorldOffsetDraw(pointspritebatch, AssetContainer.BoatSpriteSheet, vLocation, scale, 0f);
		}
	}
}
