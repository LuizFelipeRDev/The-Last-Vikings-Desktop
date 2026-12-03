using System;
using Microsoft.Xna.Framework;

namespace SEngine.Input;

internal class DragInput
{
	internal static void GetDrag(ref Vector2 TouchStartLocation, Vector2 TouchLocation, ref Vector2 TouchLocationLastFrame, ref Vector2 DragVectorThisFrame, ref Vector2 DragVector, ref float DragSpeed, ref bool DragActive, ref float TotalDragLength, ref bool DragUsedAsSwipe, ref bool DragStartedThisFrame)
	{
		if (TouchStartLocation != TouchLocation && TouchLocation.X >= 0f)
		{
			if (TouchLocationLastFrame.X >= 0f)
			{
				DragVectorThisFrame = TouchLocation - TouchLocationLastFrame;
				DragVector = TouchLocation - TouchLocationLastFrame;
				DragSpeed = DragVector.Length();
				DragVector = TouchLocation - TouchStartLocation;
				TotalDragLength += Math.Abs(DragVectorThisFrame.Length());
				if (DragActive)
				{
					DragStartedThisFrame = true;
				}
				DragActive = true;
			}
		}
		else
		{
			DragVectorThisFrame = Vector2.Zero;
			TotalDragLength = 0f;
			DragActive = false;
			DragUsedAsSwipe = false;
		}
	}
}
