using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using SEngine;

namespace TinyNiceVikings.TownMenu.MercenaryGacha.NewBlackHand.VomitBalls;

internal class ChestWaterRings : AnimatedGameObject
{
	public ChestWaterRings()
	{
		bActive = false;
		scale = 3f;
		SetUpAnimation(new Rectangle(513, 258, 52, 3), 2, StartOnRandomFrame: true, 0.2f, 0.5f, Game1.Rnd);
		SetDrawOriginToCentre();
	}

	public void UpdateChestWaterRings(float DeltaTime)
	{
		bActive = true;
		UpdateAnimation(DeltaTime);
	}

	public void DrawChestWaterRings(SpriteBatch pointspritebatch, Vector2 ChestPositionInWorldSpace)
	{
		if (bActive)
		{
			vLocation = ChestPositionInWorldSpace + new Vector2(0f, 4f);
			WorldOffsetDraw(pointspritebatch, AssetContainer.SpriteSheet);
		}
	}
}
