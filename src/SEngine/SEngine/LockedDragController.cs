using System;
using Microsoft.Xna.Framework;

namespace SEngine;

public class LockedDragController
{
	private static bool IsDraggingVertically;

	private static bool IsDraggingHorizontallty;

	public static void UpdateLockedDragController(ref Vector2 DragVectorThisFrame)
	{
		if (DragVectorThisFrame != Vector2.Zero)
		{
			float num = Math.Abs(DragVectorThisFrame.X);
			float num2 = Math.Abs(DragVectorThisFrame.Y);
			if (num > num2 * 2f && num > 10f)
			{
				IsDraggingHorizontallty = true;
				IsDraggingVertically = false;
			}
			else if (num2 > num * 2f && num2 > 10f)
			{
				IsDraggingHorizontallty = false;
				IsDraggingVertically = true;
			}
			if (IsDraggingVertically)
			{
				DragVectorThisFrame.X = 0f;
			}
			else if (IsDraggingHorizontallty)
			{
				DragVectorThisFrame.Y = 0f;
			}
		}
		else
		{
			IsDraggingHorizontallty = false;
			IsDraggingVertically = false;
		}
	}
}
