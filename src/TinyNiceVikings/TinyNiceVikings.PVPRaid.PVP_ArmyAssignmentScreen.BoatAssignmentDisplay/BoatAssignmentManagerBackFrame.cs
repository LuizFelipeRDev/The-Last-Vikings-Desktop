using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using SEngine;
using TinyNiceVikings.GenericUI;

namespace TinyNiceVikings.PVPRaid.PVP_ArmyAssignmentScreen.BoatAssignmentDisplay;

internal class BoatAssignmentManagerBackFrame : GameObject
{
	private Vector2 vscale;

	public BoatAssignmentManagerBackFrame(float Width)
	{
		DrawRect = Game1.WHitePixelRect;
		vscale = new Vector2(Width, 135f);
		DrawOrigin.X = 1f;
		DrawOrigin.Y = 0.8f;
		SetAllColours(ColourData.StandardDarkBGCenter * new Vector3(0.6f, 0.6f, 0.6f));
		vscale.Y *= Sengine.ScreenRatioUpwardsMultiplier.Y;
	}

	public void DrawBoatAssignmentManagerBackFrame(SpriteBatch pointspritebatch, Vector2 Offset)
	{
		Draw(pointspritebatch, AssetContainer.SpriteSheet, Offset, vscale * new Vector2(1f, Sengine.UltraWideSreenDownardsMultiplier));
	}
}
