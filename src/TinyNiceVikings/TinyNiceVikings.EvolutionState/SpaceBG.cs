using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using SEngine;

namespace TinyNiceVikings.EvolutionState;

internal class SpaceBG : GameObject
{
	private Vector2 vScale;

	public SpaceBG()
	{
		DrawRect = new Rectangle(1023, 261, 1, 512);
		vScale = new Vector2(1024f, Sengine.ReferenceScreenRes.Y / 512f);
		SetAllColours(1f, 0f, 1f);
	}

	public void UpdateSpace()
	{
	}

	public void DrawSpace(SpriteBatch pointspritebatch)
	{
		Draw(pointspritebatch, AssetContainer.SpriteSheet, Vector2.Zero, vScale);
	}
}
