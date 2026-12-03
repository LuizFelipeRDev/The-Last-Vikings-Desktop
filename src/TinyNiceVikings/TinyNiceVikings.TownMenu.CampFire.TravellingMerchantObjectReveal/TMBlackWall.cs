using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using SEngine;

namespace TinyNiceVikings.TownMenu.CampFire.TravellingMerchantObjectReveal;

internal class TMBlackWall : GameObject
{
	public TMBlackWall()
	{
		DrawRect = Game1.WHitePixelRect;
		SetAllColours(0f, 0f, 0f);
		SetAlpha(0f);
	}

	public void Activate()
	{
		SetAlpha(AlphaTargetOnly: false, 0.3f, 0f, 0.8f);
	}

	public void Deactivate()
	{
		SetAlpha(AlphaTargetOnly: true, 0.3f, 0f, 0f);
	}

	public void UpdateBlackWall(float DeltaTime)
	{
		UpdateColours(DeltaTime);
	}

	public void DrawBlackWall(SpriteBatch pointspritebatch, Vector2 Offset)
	{
		Draw(pointspritebatch, AssetContainer.SpriteSheet, Offset, Sengine.ReferenceScreenRes);
	}
}
