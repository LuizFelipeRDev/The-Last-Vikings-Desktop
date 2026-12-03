using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using SEngine;

namespace TinyNiceVikings.Game.NewWave;

internal class FullScreenEffect : GameObject
{
	public FullScreenEffect()
	{
		DrawRect = Game1.WHitePixelRect;
		SetAlpha(AlphaTargetOnly: false, 0.3f, 1f, 0f);
	}

	public void UpdateFullScreenEffect(float DeltaTime)
	{
		UpdateColours(DeltaTime);
	}

	public void DrawFullScreenEffect(SpriteBatch pointspritebatch)
	{
		Draw(pointspritebatch, AssetContainer.SpriteSheet, Vector2.Zero, Sengine.ReferenceScreenRes);
	}
}
