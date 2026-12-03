using Microsoft.Xna.Framework;
using SEngine.Input;

namespace SEngine.DragHandlers;

public class SpringDrag_ZoneManager
{
	public Vector2 CurrentOffset;

	private bool DragOnY;

	public float Min;

	private float Max;

	private Vector2 TopLeftInScreenSpaceOfDraZone;

	public Vector2 SizeOfZone;

	public bool IsDragging;

	private float DragMult;

	public void InvertDrag()
	{
		DragMult *= -1f;
	}

	public void SetDragToMatchCameraZoom()
	{
		if (DragMult > 0f)
		{
			DragMult = 1f / Sengine.WorldOriginandScale.Z;
		}
		else
		{
			DragMult = -1f * (1f / Sengine.WorldOriginandScale.Z);
		}
	}

	public void OverWriteMinMax(float _Min, float _Max)
	{
		Min = _Min;
		Max = _Max;
	}

	public void ForceToValue(float NewValue)
	{
		if (!DragOnY)
		{
			CurrentOffset.X = NewValue;
		}
		else
		{
			CurrentOffset.Y = NewValue;
		}
	}

	public SpringDrag_ZoneManager(float MaxHeightOfDrag_SetNegativeForUpwardsDra, Vector2 _TopLeftInScreenSpaceOfDraZone, Vector2 _SizeOfZone, bool _DragOnY = true)
	{
		DragMult = 1f;
		DragOnY = _DragOnY;
		if (MaxHeightOfDrag_SetNegativeForUpwardsDra < 0f)
		{
			Min = MaxHeightOfDrag_SetNegativeForUpwardsDra;
		}
		else
		{
			Max = MaxHeightOfDrag_SetNegativeForUpwardsDra;
		}
		IsDragging = false;
		CurrentOffset = Vector2.Zero;
		TopLeftInScreenSpaceOfDraZone = _TopLeftInScreenSpaceOfDraZone;
		SizeOfZone = _SizeOfZone;
	}

	public void UpdateSpringDrag_ZoneManager(TouchInput touchinput, float SpringWidth)
	{
		if (!(Min >= Max))
		{
			IsDragging = false;
			if (touchinput.DragActive && MathStuff.CheckPointCollision(CollisionFromCentre: false, TopLeftInScreenSpaceOfDraZone, 1f, SizeOfZone.X, SizeOfZone.Y, touchinput.TouchStartLocation))
			{
				IsDragging = true;
			}
			float num = 0f;
			float current = CurrentOffset.Y;
			if (!DragOnY)
			{
				current = CurrentOffset.X;
			}
			if (IsDragging)
			{
				num = ((!DragOnY) ? touchinput.DragVectorThisFrame.X : touchinput.DragVectorThisFrame.Y);
			}
			float num2 = SpringDrag.UpdateSpringyDrag(IsDragging, num * DragMult, SpringWidth, Min, Max, current);
			if (DragOnY)
			{
				CurrentOffset.Y += num2;
			}
			else
			{
				CurrentOffset.X += num2;
			}
		}
	}

	public Vector2 GetTopLeftOfDragZone()
	{
		return TopLeftInScreenSpaceOfDraZone;
	}
}
