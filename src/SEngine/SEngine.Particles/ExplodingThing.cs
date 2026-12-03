using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace SEngine.Particles;

public class ExplodingThing : AnimatedGameObject
{
	public Vector2 Direction;

	private float Speed;

	private float Mass;

	private Vector2 Gravity;

	private bool Animating;

	public ExplodingThing()
	{
	}

	public ExplodingThing(Rectangle BaseRecatngle, Random rnd, bool IsAnimating = false, float FrameRate = 0f, int FrameCount = 0)
	{
		DrawRect = BaseRecatngle;
		SetDrawOriginToCentre();
		Animating = IsAnimating;
		if (Animating)
		{
			SetUpAnimation(BaseRecatngle, FrameCount, StartOnRandomFrame: true, FrameRate, FrameRate, rnd);
		}
	}

	public bool SpawnExplodingShit(Vector2 SpawnLocation, Vector2 GravityDirection, Random Rnd, float ScaleMin, float ScaleMax, float MinSpeed, float MaxSpeed, float mass, int DownDirectionMax = -100, int UpDirectionMax = 100, int LeftDirectionMin = -100, int LeftDirectionMax = 100)
	{
		bool result = false;
		if (!bActive)
		{
			bActive = true;
			result = true;
			Mass = mass;
			if (GravityDirection != Vector2.Zero)
			{
				GravityDirection.Normalize();
				Gravity = GravityDirection;
			}
			scale = (float)Rnd.Next((int)(ScaleMin * 100f), (int)(ScaleMax * 100f)) / 100f;
			Speed = (float)Rnd.Next((int)(MinSpeed * 100f), (int)(MaxSpeed * 100f)) / 100f;
			Direction = new Vector2((float)Rnd.Next(LeftDirectionMin, LeftDirectionMax) / 100f, (float)Rnd.Next(DownDirectionMax, UpDirectionMax) / 100f);
			vLocation = SpawnLocation;
		}
		return result;
	}

	public void updateExplodingShit(float DeltaTime)
	{
		if (bActive)
		{
			UpdateColours(DeltaTime);
			if (Gravity != Vector2.Zero)
			{
				Gravity += Gravity * DeltaTime;
			}
			vLocation += Direction * Speed * DeltaTime + Gravity * Mass * DeltaTime;
			if (fAlpha == 0f)
			{
				bActive = false;
			}
		}
	}

	public void DrawExplodingThing(SpriteBatch pointspritebatch, Texture2D Sprite, Vector2 Offset)
	{
		if (bActive)
		{
			Draw(pointspritebatch, Sprite, Offset);
		}
	}

	public void WorldOffsetDrawExplodingThing(SpriteBatch pointspritebatch, Texture2D Sprite)
	{
		if (bActive)
		{
			WorldOffsetDraw(pointspritebatch, Sprite);
		}
	}
}
