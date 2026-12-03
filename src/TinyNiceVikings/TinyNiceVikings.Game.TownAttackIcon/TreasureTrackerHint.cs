using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using SEngine;
using TinyNiceVikings.TownMenu.MapViewer.Waves.Icons;

namespace TinyNiceVikings.Game.TownAttackIcon;

internal class TreasureTrackerHint : GameObject
{
	public TreasureTrackerHint()
	{
		DrawRect = TreassureHunterHint.ColoRect;
		scale = 1f;
		SetDrawOriginToCentre();
		scale = 1.5f;
		DrawOrigin.X = -40f;
		DrawOrigin.Y = DrawRect.Height + 25;
	}

	public void UpdateTreasureTrackerHint()
	{
	}

	public void DrawTreasureTrackerHint(SpriteBatch pointspritebtch, Vector2 Offset)
	{
		Draw(pointspritebtch, AssetContainer.SpriteSheet2, Offset);
	}
}
