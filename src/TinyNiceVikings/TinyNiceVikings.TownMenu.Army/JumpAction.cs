using System;
using Microsoft.Xna.Framework;
using PixelCharacter;
using SEngine;

namespace TinyNiceVikings.TownMenu.Army;

internal class JumpAction
{
	public JumpState jumpstate;

	private Vector2 StartLocation;

	private Vector2 FinalLocation;

	private float ForwardSSpeed;

	private int IsJumpingRight;

	private float TimerForSin;

	private float SinDeltaTimeMultiplier;

	private float JumpHeight;

	public JumpAction(Character JumpingCharacter, Vector2 _TargetLocation, int WidthOfTakeOfZone, float TakeOffPoint, float _JumpHeight, int JumpHeightRandomWidth)
	{
		JumpHeight = _JumpHeight - (float)JumpHeightRandomWidth * 0.5f;
		JumpHeight += Game1.Rnd.Next(0, JumpHeightRandomWidth);
		ForwardSSpeed = JumpingCharacter.WalkSpeed;
		StartLocation = JumpingCharacter.vLocation;
		FinalLocation = _TargetLocation;
		int num = Game1.Rnd.Next(0, WidthOfTakeOfZone);
		TakeOffPoint -= (float)(WidthOfTakeOfZone / 2);
		TakeOffPoint += (float)num;
		if (TakeOffPoint < _TargetLocation.X)
		{
			IsJumpingRight = 1;
		}
		else
		{
			IsJumpingRight = -1;
		}
		StartLocation.X = TakeOffPoint;
		TimerForSin = 0.5f;
		float num2 = Math.Abs(TakeOffPoint - FinalLocation.X);
		SinDeltaTimeMultiplier = num2 / JumpingCharacter.WalkSpeed;
		SinDeltaTimeMultiplier *= 0.5f;
	}

	public void UpdateJumpAction(Character JumpingCharacter, float DeltaTime)
	{
		if (jumpstate == JumpState.NotJumping)
		{
			if (IsJumpingRight == 1)
			{
				if (JumpingCharacter.vLocation.X >= StartLocation.X)
				{
					jumpstate = JumpState.Jumping;
					JumpingCharacter.TargetLocation.X = FinalLocation.X;
				}
			}
			else if (JumpingCharacter.vLocation.X <= StartLocation.X)
			{
				jumpstate = JumpState.Jumping;
				JumpingCharacter.TargetLocation.X = FinalLocation.X;
			}
		}
		if (jumpstate == JumpState.Jumping)
		{
			JumpingCharacter.IsAnimating = false;
			float num = SinOscillator.OscillateWithSin(ref TimerForSin, 1f, 0f);
			float num2 = JumpingCharacter.vLocation.X - StartLocation.X;
			float num3 = FinalLocation.X - StartLocation.X;
			TimerForSin = num2 / num3;
			TimerForSin *= 0.5f;
			TimerForSin += 0.5f;
			JumpingCharacter.vLocation.X += JumpingCharacter.WalkSpeed * DeltaTime;
			float y = StartLocation.Y;
			y += (FinalLocation.Y - StartLocation.Y) * ((TimerForSin - 0.5f) * 2f);
			JumpingCharacter.vLocation.Y = y + num * (0f - JumpHeight);
			if (TimerForSin >= 1f)
			{
				jumpstate = JumpState.HasJumped;
				JumpingCharacter.TargetLocation = FinalLocation;
				JumpingCharacter.vLocation = JumpingCharacter.TargetLocation;
			}
		}
	}
}
