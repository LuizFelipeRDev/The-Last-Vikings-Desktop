using Microsoft.Xna.Framework;
using SEngine;

namespace TinyNiceVikings.TownMenu.MercenaryGacha.NewBlackHand.VomitBalls;

internal class VomitBallLerper
{
	private LerpHandler_Float Horizontallerper;

	private float UpwardVelocity;

	private float Gravity;

	public Vector2 CurrentPosition;

	public Vector2 EndPos;

	public bool IsActive;

	public VomitBallLerper(Vector2 StartingPosition, Vector2 EndPosition)
	{
		Horizontallerper = new LerpHandler_Float();
		Horizontallerper.SetLerp(SetStartingSize: true, StartingPosition.X, EndPosition.X, 0.48f);
		UpwardVelocity = -2000f;
		Gravity = 4000f;
		CurrentPosition = StartingPosition;
		EndPos = EndPosition;
		IsActive = true;
	}

	public void UpdateVomitBallLerper(float DeltaTime)
	{
		if (IsActive)
		{
			Horizontallerper.UpdateLerpHandler(DeltaTime);
			UpwardVelocity += Gravity * DeltaTime;
			CurrentPosition.Y += UpwardVelocity * DeltaTime;
			if (CurrentPosition.Y > EndPos.Y)
			{
				CurrentPosition.Y = EndPos.Y;
			}
			CurrentPosition.X = Horizontallerper.Value;
			if ((CurrentPosition - EndPos).Length() < 1f)
			{
				CurrentPosition = EndPos;
				IsActive = false;
			}
		}
	}
}
