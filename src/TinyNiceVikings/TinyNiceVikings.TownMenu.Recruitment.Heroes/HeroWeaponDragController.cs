using System;
using Microsoft.Xna.Framework;
using SEngine;
using SEngine.Input;

namespace TinyNiceVikings.TownMenu.Recruitment.Heroes;

internal class HeroWeaponDragController
{
	public Vector2 CurrentOffset;

	private float MaxDrag;

	public bool DragIconsIsActive;

	private bool AllowDrag;

	private Vector2 TopLeft;

	private Vector2 SizeOfZone;

	private float TargetY;

	private bool ForceDrag;

	private bool DragStartedInZone;

	public float ExtraForScreenRatio;

	public HeroWeaponDragController(float HeightOfBox, float EntireHeightOfIcons, Vector2 _TopLeft, Vector2 _SizeOfZone, float _TargetY, bool IncludeWeirdCalc = true)
	{
		DragIconsIsActive = false;
		MaxDrag = EntireHeightOfIcons - HeightOfBox;
		if (IncludeWeirdCalc)
		{
			MaxDrag -= 400f * Sengine.ScreenRatioUpwardsMultiplier.Y - 400f;
			ExtraForScreenRatio = 100f * Sengine.ScreenRatioUpwardsMultiplier.Y;
			ExtraForScreenRatio -= 100f;
			if (Sengine.ScreenRatioUpwardsMultiplier.Y > 1f)
			{
				MaxDrag += ExtraForScreenRatio;
				CurrentOffset.Y = ExtraForScreenRatio;
				if (MaxDrag == 0f)
				{
					MaxDrag = ExtraForScreenRatio;
				}
			}
			else
			{
				ExtraForScreenRatio = 0f;
			}
		}
		if (EntireHeightOfIcons > HeightOfBox)
		{
			AllowDrag = true;
		}
		TopLeft = _TopLeft;
		SizeOfZone = _SizeOfZone * Sengine.ScreenRatioUpwardsMultiplier.Y;
		TargetY = _TargetY;
		ForceDrag = false;
		if (TargetY != 0f)
		{
			ForceDrag = true;
			TargetY = (TargetY + _SizeOfZone.Y * 0.5f) * -1f;
		}
		else
		{
			TargetY = ExtraForScreenRatio;
			CurrentOffset.Y = ExtraForScreenRatio;
		}
		DragStartedInZone = false;
		if (!IncludeWeirdCalc)
		{
			ExtraForScreenRatio = 0f;
			TargetY = 0f;
		}
	}

	public void SetNewDrag(float TgtY)
	{
		ForceDrag = true;
		TargetY = TgtY;
	}

	public void SetScrollOffsetY(float value)
	{
		float min = 0f - MaxDrag;
		float max = ExtraForScreenRatio;
		CurrentOffset.Y = MathHelper.Clamp(value, Math.Min(min, max), Math.Max(min, max));
		ForceDrag = false;
	}

	public void EnsureScrollDragLimit(float requiredMaxDrag)
	{
		if (requiredMaxDrag > MaxDrag)
		{
			MaxDrag = requiredMaxDrag;
		}
	}

	public void UpdateHeroWeaponDragController(TouchInput touchinput, Vector2 Offset, bool OverrideDragStart = false, bool ForceDragStartedInFrame = false)
	{
		if (ForceDrag)
		{
			CurrentOffset.Y = TargetY;
			ForceDrag = false;
		}
		else
		{
			if (!AllowDrag)
			{
				return;
			}
			if (touchinput.DragActive)
			{
				if (!(touchinput.DragVector.Length() > 10f))
				{
					return;
				}
				if (!DragStartedInZone)
				{
					if (OverrideDragStart)
					{
						DragStartedInZone = ForceDragStartedInFrame;
					}
					else if (MathStuff.CheckPointCollision(CollisionFromCentre: false, TopLeft + Offset, 1f, SizeOfZone.X, SizeOfZone.Y, touchinput.TouchStartLocation))
					{
						DragStartedInZone = true;
					}
				}
				if (DragStartedInZone)
				{
					DragIconsIsActive = true;
					CurrentOffset.Y += SpringDrag.UpdateSpringyDrag(touchinput.DragActive, touchinput.DragVectorThisFrame.Y, 100f, 0f - MaxDrag, ExtraForScreenRatio, CurrentOffset.Y);
					touchinput.CancelNextTapRelease = true;
				}
			}
			else
			{
				CurrentOffset.Y += SpringDrag.UpdateSpringyDrag(touchinput.DragActive, 0f, 100f, 0f - MaxDrag, ExtraForScreenRatio, CurrentOffset.Y);
				if (DragIconsIsActive)
				{
					DragIconsIsActive = false;
					DragStartedInZone = false;
				}
			}
		}
	}
}
