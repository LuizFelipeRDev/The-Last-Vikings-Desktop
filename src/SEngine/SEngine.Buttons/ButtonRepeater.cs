using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework;

namespace SEngine.Buttons;

public class ButtonRepeater
{
	private float RepeatTime;

	private static float HoldInterval = 0.1f;

	private static float FirstInterval = 0.2f;

	public bool AnyButtonIsHeld;

	private int LastDirectionHeld_ZeroUp_ClockWise;

	private List<int> Steps;

	private List<int> SLowSteps;

	public int Counter;

	private bool ForceIsStillHeld;

	public void SetSpeedStep(int StepValue)
	{
		if (Steps == null)
		{
			Steps = new List<int>();
		}
		Steps.Add(StepValue);
	}

	public void SetSlowSpeedStep(int StepValue)
	{
		if (SLowSteps == null)
		{
			SLowSteps = new List<int>();
		}
		SLowSteps.Add(StepValue);
	}

	public void ResetTimerAndCycle()
	{
		LastDirectionHeld_ZeroUp_ClockWise = -1;
	}

	public void AddToCurrentPause(float AddThisMuch)
	{
		RepeatTime += AddThisMuch;
	}

	public void ForceNonInstant(bool IsFirstInterval)
	{
		if (IsFirstInterval)
		{
			RepeatTime = FirstInterval;
		}
		else
		{
			RepeatTime = HoldInterval;
		}
		ForceIsStillHeld = true;
	}

	public static Vector2 GetDominantDirection(Vector2 StickValue)
	{
		if (Math.Abs(StickValue.X) < Math.Abs(StickValue.Y))
		{
			if (Math.Abs(StickValue.Y) > 0.2f)
			{
				if (StickValue.Y > 0f)
				{
					return new Vector2(0f, 1f);
				}
				if (StickValue.Y < 0f)
				{
					return new Vector2(0f, -1f);
				}
			}
		}
		else if (Math.Abs(StickValue.X) > 0.2f)
		{
			if (StickValue.X > 0f)
			{
				return new Vector2(1f, 0f);
			}
			if (StickValue.X < 0f)
			{
				return new Vector2(-1f, 0f);
			}
		}
		return Vector2.Zero;
	}

	public static Vector2 GetDirectionPressedToVector(DirectionPressed direction)
	{
		return direction switch
		{
			DirectionPressed.Up => new Vector2(0f, -1f), 
			DirectionPressed.Down => new Vector2(0f, 1f), 
			DirectionPressed.Left => new Vector2(-1f, 0f), 
			DirectionPressed.Right => new Vector2(1f, 0f), 
			_ => Vector2.Zero, 
		};
	}

	public static Vector2Int GetDirectionPressedToVector2Int(DirectionPressed direction)
	{
		return direction switch
		{
			DirectionPressed.Up => new Vector2Int(0, -1), 
			DirectionPressed.Down => new Vector2Int(0, 1), 
			DirectionPressed.Left => new Vector2Int(-1, 0), 
			DirectionPressed.Right => new Vector2Int(1, 0), 
			_ => new Vector2Int(), 
		};
	}

	public bool UpdateMenuRepeats(float DeltaTime, out DirectionPressed Direction, bool DownHeld, bool UpHeld, bool LeftHeld, bool RightHeld, bool AllowDiagonals = false)
	{
		bool result = false;
		AnyButtonIsHeld = false;
		bool flag = false;
		int num = 0;
		bool flag2 = false;
		if (UpHeld)
		{
			num++;
			AnyButtonIsHeld = true;
			if (LastDirectionHeld_ZeroUp_ClockWise == 0 || ForceIsStillHeld)
			{
				LastDirectionHeld_ZeroUp_ClockWise = 0;
				flag = true;
			}
			else
			{
				flag2 = true;
				LastDirectionHeld_ZeroUp_ClockWise = 0;
			}
		}
		if (RightHeld)
		{
			num++;
			AnyButtonIsHeld = true;
			if (LastDirectionHeld_ZeroUp_ClockWise == 1 || ForceIsStillHeld)
			{
				LastDirectionHeld_ZeroUp_ClockWise = 1;
				flag = true;
			}
			else
			{
				flag2 = true;
				LastDirectionHeld_ZeroUp_ClockWise = 1;
			}
		}
		if (DownHeld)
		{
			num++;
			AnyButtonIsHeld = true;
			if (LastDirectionHeld_ZeroUp_ClockWise == 2 || ForceIsStillHeld)
			{
				LastDirectionHeld_ZeroUp_ClockWise = 2;
				flag = true;
			}
			else
			{
				flag2 = true;
				LastDirectionHeld_ZeroUp_ClockWise = 2;
			}
		}
		if (LeftHeld)
		{
			num++;
			AnyButtonIsHeld = true;
			if (LastDirectionHeld_ZeroUp_ClockWise == 3 || ForceIsStillHeld)
			{
				LastDirectionHeld_ZeroUp_ClockWise = 3;
				flag = true;
			}
			else
			{
				flag2 = true;
				LastDirectionHeld_ZeroUp_ClockWise = 3;
			}
		}
		ForceIsStillHeld = false;
		bool flag3 = false;
		if (AllowDiagonals && num == 2)
		{
			if (UpHeld && LeftHeld)
			{
				flag3 = true;
				Direction = DirectionPressed.NorthWest;
			}
			else if (UpHeld && RightHeld)
			{
				flag3 = true;
				Direction = DirectionPressed.NorthEast;
			}
			else if (DownHeld && LeftHeld)
			{
				flag3 = true;
				Direction = DirectionPressed.SouthWest;
			}
			else if (DownHeld && RightHeld)
			{
				flag3 = true;
				Direction = DirectionPressed.SouthEast;
			}
		}
		if (num <= 1 || flag3)
		{
			if (flag2)
			{
				RepeatTime = FirstInterval;
				result = true;
			}
			else if (flag)
			{
				RepeatTime -= DeltaTime;
				if (RepeatTime < 0f)
				{
					RepeatTime += HoldInterval;
					result = true;
				}
			}
		}
		if (num <= 0)
		{
			LastDirectionHeld_ZeroUp_ClockWise = 4;
		}
		Direction = (DirectionPressed)LastDirectionHeld_ZeroUp_ClockWise;
		return result;
	}

	public bool UpdateButtonHoldRepeater(float DeltaTime, bool IsHeld)
	{
		if (!IsHeld)
		{
			RepeatTime = -1f;
			Counter = 0;
		}
		else
		{
			RepeatTime -= DeltaTime;
			if (RepeatTime <= 0f)
			{
				RepeatTime = FirstInterval;
				if (Steps != null)
				{
					for (int i = 0; i < Steps.Count; i++)
					{
						if (Counter >= Steps[i])
						{
							RepeatTime *= 0.5f;
						}
					}
					for (int j = 0; j < SLowSteps.Count; j++)
					{
						if (Counter >= SLowSteps[j])
						{
							RepeatTime *= 2f;
						}
					}
				}
				Counter++;
				return true;
			}
		}
		return false;
	}

	public static string GetDirectionPressedToStringForFileWrite(DirectionPressed directionpressed)
	{
		return directionpressed switch
		{
			DirectionPressed.Up => "DirectionPressed.Up", 
			DirectionPressed.Right => "DirectionPressed.Right", 
			DirectionPressed.Down => "DirectionPressed.Down", 
			DirectionPressed.Left => "DirectionPressed.Left", 
			_ => throw new Exception("DIDNT NEED THIS"), 
		};
	}
}
