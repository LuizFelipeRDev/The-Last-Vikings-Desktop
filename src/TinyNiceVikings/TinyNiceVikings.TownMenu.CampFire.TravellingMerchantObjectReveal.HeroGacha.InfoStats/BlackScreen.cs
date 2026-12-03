using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using SEngine;

namespace TinyNiceVikings.TownMenu.CampFire.TravellingMerchantObjectReveal.HeroGacha.InfoStats;

internal class BlackScreen : GameObject
{
	private Vector2 vScale;

	public BlackScreen(bool FullOpacity = true)
	{
		DrawRect = Game1.WHitePixelRect;
		SetAllColours(0f, 0f, 0f);
		vScale = Sengine.ReferenceScreenRes;
		if (!FullOpacity)
		{
			SetAlpha(0.8f);
		}
	}

	public void DrawBlackScreen(SpriteBatch pointspritebatch, Vector2 Offset)
	{
		Draw(pointspritebatch, AssetContainer.SpriteSheet, Offset, vScale);
	}
}
