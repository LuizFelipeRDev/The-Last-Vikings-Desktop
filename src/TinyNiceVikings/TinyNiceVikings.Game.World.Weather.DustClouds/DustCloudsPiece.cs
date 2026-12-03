using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using SEngine;

namespace TinyNiceVikings.Game.World.Weather.DustClouds;

internal class DustCloudsPiece : GameObject
{
	private float AnimationTimer;

	public DustCloudsPiece(float X, float Y)
	{
		scale = 3f;
		vLocation = new Vector2(X, Y);
		SetDrawRect();
	}

	public void SetDrawRect()
	{
		DrawRect = new Rectangle(686, 625, 335, 141);
	}

	public void UpdateDustCloudsPiece(float DeltaTime, float Alpha)
	{
	}

	public void DrawDustCloudsPiece(SpriteBatch pointsprite, Vector2 Position)
	{
		Draw(pointsprite, AssetContainer.EventSheet1, Position);
	}
}
