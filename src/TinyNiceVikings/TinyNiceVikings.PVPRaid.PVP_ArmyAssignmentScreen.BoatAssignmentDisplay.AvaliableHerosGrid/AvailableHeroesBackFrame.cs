using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using SEngine;

namespace TinyNiceVikings.PVPRaid.PVP_ArmyAssignmentScreen.BoatAssignmentDisplay.AvaliableHerosGrid;

internal class AvailableHeroesBackFrame : GameObject
{
	private Vector2 vscale;

	internal static float FrameWidth = 540f;

	public AvailableHeroesBackFrame()
	{
		DrawRect = Game1.WHitePixelRect;
		SetDrawOriginToCentre();
		vLocation = Sengine.ReferenceScreenRes * 0.5f;
		vscale = new Vector2(FrameWidth, Sengine.ReferenceScreenRes.Y);
		SetAllColours(13f / 85f, 9f / 85f, 0.07450981f);
	}

	public void UpdateAvailableHeroesBackFrame()
	{
	}

	public void DrawAvailableHeroesBackFrame(SpriteBatch pointspritebatch, Vector2 Offset)
	{
		Draw(pointspritebatch, AssetContainer.SpriteSheet, Offset, vscale);
	}
}
