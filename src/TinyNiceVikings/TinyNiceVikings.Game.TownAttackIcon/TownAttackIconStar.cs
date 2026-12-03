using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using SEngine;
using TinyNiceVikings.TownMenu;

namespace TinyNiceVikings.Game.TownAttackIcon;

internal class TownAttackIconStar : GameObject
{
	public TownAttackIconStar(int Index, float WithdForFiveStars, int MaximumNumberOfStars)
	{
		scale = SceneData.PixelScale;
		DrawRect = new Rectangle(192, 51, 7, 6);
		vLocation = new Vector2(0f - WithdForFiveStars * 0.5f, -45f * Sengine.ScreenRationReductionMultiplier.Y);
		vLocation.X += WithdForFiveStars / (float)MaximumNumberOfStars * (float)Index;
		vLocation.X += WithdForFiveStars / (float)(MaximumNumberOfStars * 2);
		vLocation = new Vector2((int)vLocation.X, (int)vLocation.Y);
		SetDrawOriginToCentre();
	}

	public void Activate()
	{
		bActive = true;
	}

	public void Disable()
	{
		bActive = false;
	}

	public void UpdateTownAttackIconStar(float DeltaTime)
	{
	}

	public void DrawTownAttackIconStar(SpriteBatch pointspritebatch, Vector2 CenterOfBox, float BoxAlpha)
	{
		if (bActive)
		{
			Draw(pointspritebatch, AssetContainer.UISheet, CenterOfBox);
		}
	}
}
