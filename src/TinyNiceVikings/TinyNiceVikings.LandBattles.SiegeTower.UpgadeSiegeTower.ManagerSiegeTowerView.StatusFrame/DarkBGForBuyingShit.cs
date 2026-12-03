using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using SEngine;

namespace TinyNiceVikings.LandBattles.SiegeTower.UpgadeSiegeTower.ManagerSiegeTowerView.StatusFrame;

internal class DarkBGForBuyingShit : GameObject
{
	private Vector2 vScale;

	public DarkBGForBuyingShit(bool Flash)
	{
		vScale = new Vector2(1024f, 260f);
		DrawRect = Game1.WHitePixelRect;
		SetAllColours(0f, 0f, 0f);
		DrawOrigin = new Vector2(1f, 0.5f);
		SetAlpha(0.7f);
		vLocation.X = SiregeTowerOverlayFrame.MaxLerpOn - 6f;
		vLocation.Y = 200f;
		if (Flash)
		{
			SetColours(TargetColoursOnly: false, 0.5f, 1f, 1f, 1f, 0f, 0f, 0f);
		}
		if (FlagSettings.UseNewSiegeTowerPurchaseLayout)
		{
			vScale.Y = 110f + 200f * Sengine.ScreenRatioUpwardsMultiplier.Y;
			vLocation.Y += -75f + 100f * Sengine.ScreenRatioUpwardsMultiplier.Y;
		}
	}

	public void UpdateDareBGBuyingShit(float DeltaTime)
	{
		UpdateColours(DeltaTime);
	}

	public void DrawDarkBGForBuyingShit(SpriteBatch pointspritebatch, Vector2 Offset)
	{
		Draw(pointspritebatch, AssetContainer.SpriteSheet, Offset, vScale);
	}
}
