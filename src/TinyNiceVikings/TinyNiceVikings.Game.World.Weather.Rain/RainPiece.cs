using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using SEngine;

namespace TinyNiceVikings.Game.World.Weather.Rain;

internal class RainPiece : GameObject
{
	private float AnimationTimer;

	public RainPiece(float X, float Y)
	{
		scale = 3f;
		vLocation = new Vector2(X, Y);
		SetDrawRect();
		SetAllColours(0.7f, 0.7f, 1f);
	}

	public void SetDrawRect()
	{
		AnimationTimer = Game1.Rnd.Next(100, 250);
		AnimationTimer *= 0.0005f;
		DrawRect = new Rectangle(Game1.Rnd.Next(0, 170), Game1.Rnd.Next(0, 70), 140, 70);
	}

	public void UpdateRainPiece(float DeltaTime, float Alpha)
	{
		fAlpha = Alpha;
		AnimationTimer -= DeltaTime;
		if (AnimationTimer < 0f)
		{
			SetDrawRect();
		}
	}

	public void DrawRainPiece(SpriteBatch pointsprite, Vector2 Position)
	{
		Draw(pointsprite, AssetContainer.vikingIslands3, Position);
	}
}
