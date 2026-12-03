using System;
using Microsoft.Xna.Framework;

namespace SEngine.Objects;

public class SimpleSinJumpController_Depricated
{
	public JumpingState jumpstate;

	private Vector2 StartLocation;

	private Vector2 FinalLocation;

	private float ForwardSSpeed;

	private int IsJumpingRight;

	private float TimerForSin;

	private float SinDeltaTimeMultiplier;

	private float JumpHeight;

	public Vector2 CurrentLocation;

	public bool Active;

	public SimpleSinJumpController_Depricated()
	{
		Active = false;
	}

	public void StartJump(Vector2 _TargetLocation, Vector2 TakeOffPoint, float _JumpHeight, int JumpHeightRandomWidth, Random Rnd, float HorizontalSpeed, int WidthOfLandingOfZone = 0)
	{
		Active = true;
		JumpHeight = _JumpHeight - (float)JumpHeightRandomWidth * 0.5f;
		JumpHeight += Rnd.Next(0, JumpHeightRandomWidth);
		ForwardSSpeed = HorizontalSpeed;
		StartLocation = TakeOffPoint;
		FinalLocation = _TargetLocation;
		int num = Rnd.Next(0, WidthOfLandingOfZone);
		FinalLocation.X -= WidthOfLandingOfZone / 2;
		FinalLocation.X += num;
		if (StartLocation.X < _TargetLocation.X)
		{
			IsJumpingRight = 1;
		}
		else
		{
			IsJumpingRight = -1;
		}
		TimerForSin = 0.5f;
		float num2 = Math.Abs(StartLocation.X - FinalLocation.X);
		SinDeltaTimeMultiplier = num2 / ForwardSSpeed;
		SinDeltaTimeMultiplier *= 0.5f;
		CurrentLocation = StartLocation;
		jumpstate = JumpingState.Jumping;
	}

	public Vector2 UpdateJumpAction(float DeltaTime)
	{
		if (Active)
		{
			if (jumpstate == JumpingState.NotJumping)
			{
				if (IsJumpingRight == 1)
				{
					if (CurrentLocation.X >= FinalLocation.X)
					{
						jumpstate = JumpingState.Jumping;
						CurrentLocation.X = FinalLocation.X;
					}
				}
				else if (CurrentLocation.X <= FinalLocation.X)
				{
					jumpstate = JumpingState.Jumping;
					CurrentLocation.X = FinalLocation.X;
				}
			}
			if (jumpstate == JumpingState.Jumping)
			{
				CurrentLocation.X += ForwardSSpeed * DeltaTime;
				float num = CurrentLocation.X - StartLocation.X;
				float num2 = FinalLocation.X - StartLocation.X;
				TimerForSin = num / num2;
				TimerForSin *= 0.5f;
				TimerForSin += 0.5f;
				float num3 = SinOscillator.OscillateWithSin(ref TimerForSin, 1f, 0f);
				float y = StartLocation.Y;
				y += (FinalLocation.Y - StartLocation.Y) * ((TimerForSin - 0.5f) * 2f);
				CurrentLocation.Y = y + num3 * (0f - JumpHeight);
				if (TimerForSin >= 1f)
				{
					jumpstate = JumpingState.JumpComplete;
					CurrentLocation = FinalLocation;
					Active = false;
				}
			}
			return CurrentLocation;
		}
		return Vector2.Zero;
	}
}
