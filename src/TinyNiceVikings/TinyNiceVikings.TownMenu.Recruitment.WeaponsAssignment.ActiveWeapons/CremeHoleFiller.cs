using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using SEngine;

namespace TinyNiceVikings.TownMenu.Recruitment.WeaponsAssignment.ActiveWeapons;

internal class CremeHoleFiller : GameObject
{
	public Vector2 vScale;

	public CremeHoleFiller(float ParentScale)
	{
		vLocation = new Vector2(0f, -1f) * ParentScale;
		DrawRect = Game1.WHitePixelRect;
		DrawOrigin.Y = 1f;
		vScale = new Vector2(65f, 142f) * ParentScale;
		vScale.Y *= Sengine.ScreenRatioUpwardsMultiplier.Y;
		SetAllColours(0.8f, 0.73f, 0.6f);
		vLocation.Y *= Sengine.ScreenRationReductionMultiplier.Y;
	}

	public void DrawCremeHoleFiller(SpriteBatch pointspritebatch, Vector2 Offset)
	{
		Draw(pointspritebatch, AssetContainer.SpriteSheet, Offset, vScale);
	}
}
