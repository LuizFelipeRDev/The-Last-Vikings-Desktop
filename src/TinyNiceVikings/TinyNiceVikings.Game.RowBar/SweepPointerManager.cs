using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using TinyNiceVikings.Boats;
using TinyNiceVikings.Economy;
using TinyNiceVikings.Game.RowBar.Balancing;
using TinyNiceVikings.Game.RowBar.SweepPointer;
using TinyNiceVikings.Game.Tutorial;
using TinyNiceVikings.LandBattles.BattleBar.BattleBarIcons;

namespace TinyNiceVikings.Game.RowBar;

internal class SweepPointerManager
{
	private GolfModeSweepBarManager sweepbargolfmodemanager;

	private float StartPosition;

	public SweepPointerMarker Sweeppointermarker;

	public float CurrentXOffset;

	private bool IsScrolling;

	private float DefaultSpeed;

	private float MaxSpeed;

	private float SpeedIncrement;

	private float CurrentSpeed;

	private int GolfModeDirection;

	public SweepPointerManager(float XStartPosition, float YPos, BoatType boatype, bool IsForLandBattle, Player player)
	{
		if (IsForLandBattle)
		{
			sweepbargolfmodemanager = new GolfModeSweepBarManager();
		}
		StartPosition = XStartPosition;
		Sweeppointermarker = new SweepPointerMarker(YPos);
		MarkerScrollSpeedData.GetScrollSpeed(boatype, ref DefaultSpeed, ref MaxSpeed, ref SpeedIncrement);
		CurrentSpeed = DefaultSpeed;
		if (IsForLandBattle)
		{
			float num = SiegeTowerCosts.getCurrentBarOfChanceSpeedMultiplier(player) * 0.01f;
			CurrentSpeed = 250f * num;
			DefaultSpeed = CurrentSpeed;
			MaxSpeed = 700f * num;
		}
		GolfModeDirection = 1;
	}

	public void StartNewBar()
	{
		Sweeppointermarker.SetUpNewBar();
		CurrentXOffset = 0f;
		GolfModeDirection = 1;
		IsScrolling = true;
	}

	public void UpdateSweepPointerManager(float DeltaTime, bool NewButtonTouch, ref bool ButtonUntouched, bool ResetBar, BarGameplayProgressRecord progressrecord, Vector2 ParentBarHeightAndOffset, bool BarWasTapped_ForGolgSwingMode, bool IsForLandBattle)
	{
		float num = 1f;
		if (IsForLandBattle)
		{
			num = CurrentBattleIconStatus.BarSpeedMult;
		}
		if (ResetBar)
		{
			Sweeppointermarker.Resetbar();
			if (progressrecord.ConsecutiveMisses > 0)
			{
				CurrentSpeed = DefaultSpeed;
			}
			else
			{
				CurrentSpeed += SpeedIncrement;
				if (CurrentSpeed > MaxSpeed)
				{
					CurrentSpeed = MaxSpeed;
				}
			}
		}
		if (!IsForLandBattle)
		{
			CurrentSpeed = DefaultSpeed;
		}
		if (IsForLandBattle)
		{
			sweepbargolfmodemanager.UpdateGolfModeSweepBarManager(ref ButtonUntouched, ref IsScrolling, ref GolfModeDirection, DeltaTime, ref CurrentXOffset, DefaultSpeed * num, progressrecord, ParentBarHeightAndOffset, out var SetUpNewBarNow, BarWasTapped_ForGolgSwingMode, out var PlayerStoppedBar);
			if (SetUpNewBarNow)
			{
				StartNewBar();
			}
			if (PlayerStoppedBar)
			{
				ButtonUntouched = true;
			}
		}
		else
		{
			if (NewButtonTouch && HoldTheButtonTutorial.CheckPlayerCanStartNewBar())
			{
				StartNewBar();
			}
			if (ButtonUntouched)
			{
				IsScrolling = false;
			}
			if (IsScrolling)
			{
				CurrentXOffset -= (float)GolfModeDirection * (DeltaTime * (DefaultSpeed * progressrecord.CurrentScrollSpeedMultipler));
				if (CurrentXOffset < 0f - RowBarData.FullBarLength)
				{
					CurrentXOffset = 0f - RowBarData.FullBarLength;
					GolfModeDirection = -1;
				}
				else if (CurrentXOffset > 0f)
				{
					CurrentXOffset = 0f;
					GolfModeDirection = 1;
				}
			}
		}
		Sweeppointermarker.UpdateColours(DeltaTime);
		Sweeppointermarker.UpdateSweepPointerMarker(DeltaTime);
	}

	public void DawSweepPointerManager(SpriteBatch pointspritebatch, Vector2 ParentBarHeightAndOffset)
	{
		Sweeppointermarker.DrawSweepPointer(pointspritebatch, ParentBarHeightAndOffset + new Vector2(StartPosition + CurrentXOffset, 0f), CurrentXOffset, GolfModeDirection);
	}
}
