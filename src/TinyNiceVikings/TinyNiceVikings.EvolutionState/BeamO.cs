using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using SEngine;

namespace TinyNiceVikings.EvolutionState;

internal class BeamO : GameObject
{
	private Vector2 vScale;

	private float Speed;

	private float AlphaCycleSpeed;

	public BeamO()
	{
		DrawRect = Game1.WHitePixelRect;
		DrawOrigin.X = 0.5f;
		SetUpBeam(SetRandomY: true);
	}

	public void UpdateBeamO(float DeltaTime)
	{
		AlphaCycle(AlphaCycleSpeed, 1f, 0.3f);
		UpdateColours(DeltaTime);
		vLocation.Y += Speed * DeltaTime;
		if (vLocation.Y > Sengine.ReferenceScreenRes.Y)
		{
			SetUpBeam(SetRandomY: false);
		}
	}

	public void SetUpBeam(bool SetRandomY)
	{
		SetAllColours(14f / 85f, 14f / 15f, 73f / 85f);
		vScale = new Vector2(Game1.Rnd.Next(30, 90), Game1.Rnd.Next(220, 300));
		vScale.X *= 0.1f;
		Speed = 2000f;
		int num = Game1.Rnd.Next(0, 30);
		float num2 = 1f;
		if (num < 5)
		{
			num = Game1.Rnd.Next(0, 10);
			Vector2 vector = vScale * ((float)num * 0.1f * 0.3333333f);
			vScale -= vector;
			num2 *= 1f - (float)num * 0.1f * (1f / 3f);
		}
		else
		{
			num = Game1.Rnd.Next(0, 20);
			Vector2 vector2 = vScale * 0.33333f;
			vector2 -= vScale * 0.33333f * ((float)num / 19f);
			vScale -= vector2;
			Speed *= 0.1111f + (float)num / 19f * (5f / 9f);
			if (vScale.X < 1f)
			{
				vScale.X = 1f;
			}
		}
		vLocation = new Vector2(Game1.Rnd.Next(0, 1024), 0f - vScale.Y);
		if (SetRandomY)
		{
			vLocation.Y = Game1.Rnd.Next((int)vLocation.Y, (int)Sengine.ReferenceScreenRes.Y);
		}
		AlphaCycleSpeed = Game1.Rnd.Next(100, 400);
		AlphaCycleSpeed *= 0.005f;
	}

	public void DrawBeam(SpriteBatch pointspritebatch)
	{
		Draw(pointspritebatch, AssetContainer.SpriteSheet, Vector2.Zero, vScale);
	}
}
