using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using SEngine;

namespace TinyNiceVikings.TownMenu.MapViewer.Icons;

internal class LostIconManager : GameObject
{
	public LostIconManager(RelicStatus relicstatus)
	{
		if (relicstatus.Thisrelicstatus != RELICSTATUS.DESTROYEDBYOHERPLAYERINRAID && relicstatus.Thisrelicstatus != RELICSTATUS.DESTROYEDBYOTHERPLAYERBYROWINGFURTHER && relicstatus.Thisrelicstatus == RELICSTATUS.DESTROYEDBYPLAYERSINKINGSHIP)
		{
			DrawRect = new Rectangle(415, 157, 33, 40);
		}
		SetDrawOriginToCentre();
		scale = 1f;
		vLocation = new Vector2(30f, -30f);
		vLocation.Y *= Sengine.ScreenRatioUpwardsMultiplier.Y;
	}

	public void UpdateLostIconManager()
	{
	}

	public void DrawLostIconManager(SpriteBatch pointspritebatch, Vector2 Offste)
	{
		SetAllColours(0.8f, 0.8f, 0.8f);
		Draw(pointspritebatch, AssetContainer.SpriteSheet2, Offste);
	}
}
