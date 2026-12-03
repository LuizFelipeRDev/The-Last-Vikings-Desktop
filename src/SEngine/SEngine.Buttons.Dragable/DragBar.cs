using Microsoft.Xna.Framework;
using SEngine.Input;

namespace SEngine.Buttons.Dragable;

public class DragBar
{
	public Vector2 CurrentPosition;

	private Vector2 TopLeft;

	private Vector2 BottomRight;

	private Vector2 SizeForCollision;

	private bool IsATtachedTFinger;

	private Vector2 AttachFingerLocLastFrame;

	public float PercentThroughValue;

	public DragBar(Vector2 _TopLeft, Vector2 _BottomRight, Vector2 SizeForCollisionCheck)
	{
		TopLeft = _TopLeft;
		BottomRight = _BottomRight;
		SizeForCollision = SizeForCollisionCheck;
		CurrentPosition = TopLeft;
		PercentThroughValue = 0f;
	}

	public void SetFromPercentage(float Percent)
	{
		CurrentPosition = TopLeft + (BottomRight - TopLeft) * Percent;
		PercentThroughValue = Percent;
	}

	private void SetPercent()
	{
		Vector2 vector = BottomRight - TopLeft;
		if (BottomRight.X != TopLeft.X)
		{
			PercentThroughValue = (CurrentPosition.X - TopLeft.X) / vector.X;
		}
		else
		{
			PercentThroughValue = (CurrentPosition.Y - TopLeft.Y) / vector.Y;
		}
	}

	public void UpdateDragBar(ref Vector2[] MultiTouchTouchLocations, bool ClearInput, ref Vector2[] MultiTouchTapARray, ref Vector2[] ReleaseTapArray, ref Vector2 DragVectorThisFrame)
	{
		if (MultiTouchTouchLocations[0].X >= 0f)
		{
			if (!IsATtachedTFinger)
			{
				if (MathStuff.CheckPointCollision(CollisionFromCentre: true, CurrentPosition, 1f, SizeForCollision.X, SizeForCollision.Y, MultiTouchTouchLocations[0]))
				{
					IsATtachedTFinger = true;
					AttachFingerLocLastFrame = MultiTouchTouchLocations[0];
				}
			}
			else
			{
				Vector2 vector = MultiTouchTouchLocations[0] - AttachFingerLocLastFrame;
				CurrentPosition += vector;
				CurrentPosition.X = MathHelper.Clamp(CurrentPosition.X, TopLeft.X, BottomRight.X);
				CurrentPosition.Y = MathHelper.Clamp(CurrentPosition.Y, TopLeft.Y, BottomRight.Y);
				AttachFingerLocLastFrame = MultiTouchTouchLocations[0];
				SetPercent();
			}
			if (ClearInput && IsATtachedTFinger)
			{
				TouchArrayManager.WipeThisInputArray(ref MultiTouchTouchLocations);
				TouchArrayManager.WipeThisInputArray(ref MultiTouchTapARray);
				TouchArrayManager.WipeThisInputArray(ref ReleaseTapArray);
				DragVectorThisFrame = new Vector2(0f, 0f);
			}
		}
		else if (IsATtachedTFinger)
		{
			IsATtachedTFinger = false;
		}
	}
}
