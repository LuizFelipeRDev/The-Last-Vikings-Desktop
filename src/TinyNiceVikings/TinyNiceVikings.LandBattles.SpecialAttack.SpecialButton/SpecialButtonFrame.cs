using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using SEngine;

namespace TinyNiceVikings.LandBattles.SpecialAttack.SpecialButton;

internal class SpecialButtonFrame : GameObject
{
	public SpecialButtonFrame()
	{
		DrawRect = Game1.WHitePixelRect;
		SetDrawOriginToCentre();
		SetAllColours(0.4f, 0.4f, 0.4f);
		SetAlpha(0.5f);
		scale = 200f;
	}

	public void UpdateSpecialButtonFrame()
	{
	}

	public void DrawSpecialButtonFrame(SpriteBatch pointspriteBatch, Vector2 Offset)
	{
		Draw(pointspriteBatch, AssetContainer.SpriteSheet, Offset);
	}
}
