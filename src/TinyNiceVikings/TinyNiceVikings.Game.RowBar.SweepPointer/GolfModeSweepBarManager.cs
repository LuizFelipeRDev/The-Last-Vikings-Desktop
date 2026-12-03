using Microsoft.Xna.Framework;
using TinyNiceVikings.Game.RowBar.Balancing;

namespace TinyNiceVikings.Game.RowBar.SweepPointer;

internal class GolfModeSweepBarManager
{
	private float Timer;

	private bool BarIsHasBeenActivatedAtLeastOnce;

	private bool WaitingForBarActionToComplete;

	private bool WaitingToStart;

	public GolfModeSweepBarManager()
	{
		BarIsHasBeenActivatedAtLeastOnce = false;
		WaitingForBarActionToComplete = false;
		WaitingToStart = true;
	}

	public void UpdateGolfModeSweepBarManager(ref bool ButtonUntouched, ref bool IsScrolling, ref int GolfModeDirection, float DeltaTime, ref float CurrentXOffset, float DefaultSpeed, BarGameplayProgressRecord progressrecord, Vector2 CurrentOffset, out bool SetUpNewBarNow, bool BarWasTapped_ForGolgSwingMode, out bool PlayerStoppedBar)
	{
		SetUpNewBarNow = false;
		if (CurrentOffset.Y == 0f && WaitingToStart)
		{
			WaitingToStart = false;
			IsScrolling = true;
			SetUpNewBarNow = true;
		}
		if (!IsScrolling && BarIsHasBeenActivatedAtLeastOnce)
		{
			Timer += DeltaTime;
			if (Timer > 0.5f)
			{
				IsScrolling = true;
				SetUpNewBarNow = true;
				GolfModeDirection = 1;
			}
		}
		PlayerStoppedBar = false;
		if (ButtonUntouched)
		{
			Timer = 0f;
			IsScrolling = false;
			BarIsHasBeenActivatedAtLeastOnce = true;
		}
		if (IsScrolling)
		{
		}
		if (IsScrolling)
		{
			CurrentXOffset -= DeltaTime * (DefaultSpeed * progressrecord.CurrentScrollSpeedMultipler) * (float)GolfModeDirection;
			if (CurrentXOffset < 0f - RowBarData.FullBarLength && GolfModeDirection == 1)
			{
				CurrentXOffset = 0f - RowBarData.FullBarLength;
				GolfModeDirection = -1;
			}
			else if (CurrentXOffset > 0f && GolfModeDirection == -1)
			{
				GolfModeDirection = 1;
				CurrentXOffset = 0f;
			}
		}
	}
}
