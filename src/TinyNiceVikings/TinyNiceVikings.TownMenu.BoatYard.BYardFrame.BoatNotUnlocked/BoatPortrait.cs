using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using SEngine;
using TinyNiceVikings.Boats;

namespace TinyNiceVikings.TownMenu.BoatYard.BYardFrame.BoatNotUnlocked;

internal class BoatPortrait : GameObject
{
	public BoatPortrait(BoatType nextboattype)
	{
		DrawRect = BoatData.GetBoatMiniPortrat(nextboattype);
		scale = 3f * Sengine.UltraWideSreenDownardsMultiplier;
		SetDrawOriginToCentre();
		DrawOrigin.Y = DrawRect.Height;
		vLocation = new Vector2(512f, 120f * Sengine.ScreenRatioUpwardsMultiplier.Y * Sengine.UltraWideSreenDownardsMultiplier);
	}

	public void UpdateBoatPortrait()
	{
	}

	public void DrawBoatPortrait(SpriteBatch pointspritebatch, Vector2 Offset)
	{
		Draw(pointspritebatch, AssetContainer.BoatSpriteSheet, Offset);
	}
}
