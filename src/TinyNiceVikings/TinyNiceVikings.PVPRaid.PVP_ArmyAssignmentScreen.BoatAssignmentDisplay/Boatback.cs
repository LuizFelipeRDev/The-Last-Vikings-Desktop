using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using SEngine;
using TinyNiceVikings.Boats;

namespace TinyNiceVikings.PVPRaid.PVP_ArmyAssignmentScreen.BoatAssignmentDisplay;

internal class Boatback : GameObject
{
	public Boatback(BoatType bpattype)
	{
		DrawRect = BoatData.GetSternRect(bpattype);
		DrawOrigin.Y = DrawRect.Height;
		DrawOrigin.X = DrawRect.Width;
		scale = 3f * Sengine.ScreenRationReductionMultiplier.Y;
	}

	public void DrawBoatback(SpriteBatch pointspritebatch, Vector2 Offset)
	{
		Draw(pointspritebatch, AssetContainer.BoatSpriteSheet, Offset);
	}
}
