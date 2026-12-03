using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using SEngine;

namespace TinyNiceVikings.TownMenu.TitleScreen;

internal class Logo : GameObject
{
	public Logo()
	{
		DrawRect = new Rectangle(0, 8, 338, 96);
		SetDrawOriginToCentre();
		scale = 2f * Sengine.UltraWideSreenDownardsMultiplier;
		vLocation = new Vector2(-150f, -1400f);
	}

	public void DrawLogo(SpriteBatch pointspritebatch, Vector2 Offset)
	{
		WorldOffsetDraw(pointspritebatch, AssetContainer.SpriteSheet2, vLocation + Offset, scale, 0f);
	}
}
