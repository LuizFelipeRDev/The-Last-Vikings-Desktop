using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using SEngine;

namespace TinyNiceVikings.LandBattles.SiegeTower.UpgadeSiegeTower.ManagerSiegeTowerView.StatusAndUpgradesPage.ArmySummary;

internal class BlackBar : GameObject
{
	public Vector2 vScale;

	public BlackBar()
	{
		vScale = new Vector2(1024f, 160f);
		DrawRect = Game1.WHitePixelRect;
		SetAllColours(0f, 0f, 0f);
		DrawOrigin = new Vector2(1f, 0.5f);
		SetAlpha(0.7f);
		vLocation.X = 506f;
		vLocation.Y = 530f;
	}

	public void UpdateBlackBar(float DeltaTime)
	{
		UpdateColours(DeltaTime);
	}

	public void DrawBlackBar(SpriteBatch pointspritebatch, Vector2 Offset)
	{
		Draw(pointspritebatch, AssetContainer.SpriteSheet, Offset, vScale);
	}
}
