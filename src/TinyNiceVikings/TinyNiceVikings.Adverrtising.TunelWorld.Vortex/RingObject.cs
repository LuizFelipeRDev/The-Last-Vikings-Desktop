using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using SEngine;

namespace TinyNiceVikings.Adverrtising.TunelWorld.Vortex;

internal class RingObject : GameObject
{
	private float Speed;

	private float RotationSpeed;

	public RingObject(int X)
	{
		DrawRect = TunnelData.GetExpandingVortex();
		SetDrawOriginToCentre();
		bActive = false;
		Speed = 20f;
		RotationSpeed = Game1.Rnd.Next(250, 350);
		RotationSpeed *= 0.01f;
		if (X % 2 == 0)
		{
			DrawRect = TunnelData.GetExpandingVortex2();
		}
	}

	public void ActivateNewRing()
	{
		bActive = true;
		scale = 0f;
		SetAlpha(AlphaTargetOnly: false, 0.1f, 0f, 0.8f);
	}

	public void UpdateRingObject(float DeltaTime)
	{
		if (bActive)
		{
			UpdateColours(DeltaTime);
			scale += Speed * DeltaTime;
			if (fTargetAlpha != 0f && fAlpha == 0.8f)
			{
				SetAlpha(AlphaTargetOnly: true, 0.4f, 1f, 0f);
			}
			if (fAlpha == 0f && fTargetAlpha == 0f)
			{
				bActive = false;
			}
			Rotation += DeltaTime * RotationSpeed;
		}
	}

	public void DrawRingObject(SpriteBatch pointspritebatch, Vector2 Position)
	{
		if (bActive)
		{
			Draw(pointspritebatch, AssetContainer.UISheet, Position);
		}
	}
}
