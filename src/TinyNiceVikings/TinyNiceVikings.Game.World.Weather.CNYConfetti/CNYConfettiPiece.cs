using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using SEngine;

namespace TinyNiceVikings.Game.World.Weather.CNYConfetti;

internal class CNYConfettiPiece : GameObject
{
	private float AnimationTimer;

	public CNYConfettiPiece(float X, float Y)
	{
		scale = 3f;
		vLocation = new Vector2(X, Y);
		SetDrawRect();
	}

	public void SetDrawRect()
	{
		AnimationTimer = Game1.Rnd.Next(100, 250);
		AnimationTimer *= 0.0005f;
		DrawRect = new Rectangle(Game1.Rnd.Next(728, 879), Game1.Rnd.Next(0, 129), 140, 70);
	}

	public void UpdateCNYConfettiPiece(float DeltaTime, float Alpha)
	{
		fAlpha = Alpha;
		AnimationTimer -= DeltaTime;
		if (AnimationTimer < 0f)
		{
			SetDrawRect();
		}
	}

	public void DrawCNYConfettiPiece(SpriteBatch pointsprite, Vector2 Position)
	{
		Draw(pointsprite, AssetContainer.EventSheet1, Position);
	}
}
