using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using SEngine;
using TinyNiceVikings.Boats;

namespace TinyNiceVikings.PVPRaid.PVP_ArmyAssignmentScreen.BoatAssignmentDisplay;

internal class BoatFront : GameObject
{
	public BoatFront(BoatType bpattype)
	{
		DrawRect = BoatData.GetBowRect(bpattype);
		DrawOrigin.Y = DrawRect.Height;
		scale = 3f * Sengine.ScreenRationReductionMultiplier.Y;
	}

	public void DrawBoatFront(SpriteBatch pointspritebatch, Vector2 Offset)
	{
		Draw(pointspritebatch, AssetContainer.BoatSpriteSheet, Offset);
	}
}
