using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using SEngine;

namespace TinyNiceVikings.Game.World.Weather.Snow;

internal class SnowPiece : GameObject
{
	private float AnimationTimer;

	public SnowPiece(float X, float Y)
	{
		scale = 3f;
		vLocation = new Vector2(X, Y);
		SetDrawRect();
	}

	public void SetDrawRect()
	{
		AnimationTimer = Game1.Rnd.Next(100, 250);
		AnimationTimer *= 0.001f;
		DrawRect = new Rectangle(Game1.Rnd.Next(0, 153), Game1.Rnd.Next(370, 497), 140, 70);
	}

	public void UpdateSnowPiece(float DeltaTime, float Alpha)
	{
		fAlpha = Alpha;
		AnimationTimer -= DeltaTime;
		if (AnimationTimer < 0f)
		{
			SetDrawRect();
		}
	}

	public void DrawSnowPiece(SpriteBatch pointsprite, Vector2 Position)
	{
		Draw(pointsprite, AssetContainer.EventSheet1, Position);
	}
}
