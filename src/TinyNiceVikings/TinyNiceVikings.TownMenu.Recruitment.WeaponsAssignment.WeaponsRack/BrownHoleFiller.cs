using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using SEngine;

namespace TinyNiceVikings.TownMenu.Recruitment.WeaponsAssignment.WeaponsRack;

internal class BrownHoleFiller : GameObject
{
	private Vector2 vScale;

	public BrownHoleFiller(float ParentScale)
	{
		vLocation = new Vector2(15f, 21f) * ParentScale;
		DrawRect = Game1.WHitePixelRect;
		vScale = new Vector2(185f * Sengine.ScreenRationReductionMultiplier.Y, 99f) * ParentScale;
		SetAllColours(0.15f, 0.1f, 0.074f);
		DrawOrigin.Y = 1f;
		vLocation.Y *= Sengine.ScreenRatioUpwardsMultiplier.Y;
		vScale *= Sengine.ScreenRatioUpwardsMultiplier.Y;
		DrawOrigin.Y = 0f;
	}

	public void DrawBrownHoleFiller(SpriteBatch pointspritebatch, Vector2 Offset)
	{
		Draw(pointspritebatch, AssetContainer.SpriteSheet, Offset, vScale);
	}
}
