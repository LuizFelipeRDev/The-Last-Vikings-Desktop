using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using SEngine;

namespace TinyNiceVikings.TownMenu.MercenaryGacha.NewBlackHand.PremiumCurrencyDisplay;

internal class FrameManager : GameObject
{
	public FrameManager()
	{
		scale = SceneData.PixelScale;
		DrawRect = new Rectangle(421, 477, 89, 28);
		SetDrawOriginToCentre();
		vLocation = new Vector2(512f, 100f);
	}

	public void UpdateFrameManager()
	{
	}

	public void DrawFrameManager(SpriteBatch pointspritebatch, Vector2 Offset)
	{
		Draw(pointspritebatch, AssetContainer.UISheet, Offset);
	}
}
