using System;
using Microsoft.Xna.Framework;

namespace SEngine;

public class SpringDrag
{
	public static float UpdateSpringyDrag(bool DragActive, float DragThisFrame, float SpringWidth, float Min, float Max, float Current, bool BounceBack = true)
	{
		if (!(Current <= Max) || !(Current >= Min))
		{
			if (DragActive)
			{
				if ((!(DragThisFrame < 0f) || !(Current > Min)) && (!(DragThisFrame > 0f) || !(Current < Min)))
				{
					float num = Current - Min;
					if (Current > Max)
					{
						num = Current - Max;
					}
					num = Math.Abs(num / SpringWidth);
					num = MathHelper.Clamp(num, 0f, 1f);
					num = 1f - num;
					DragThisFrame *= num;
				}
			}
			else if (BounceBack)
			{
				if (Current > Max)
				{
					DragThisFrame = (0f - (Current - Max)) * 0.35f;
				}
				else if (Current < Min)
				{
					DragThisFrame = (0f - (Current - Min)) * 0.35f;
				}
			}
		}
		if (Current + DragThisFrame > Max + SpringWidth && DragThisFrame > 0f)
		{
			DragThisFrame = Max - Current + SpringWidth;
		}
		else if (DragThisFrame + Current < Min - SpringWidth && DragThisFrame < 0f)
		{
			DragThisFrame = 0f;
		}
		return DragThisFrame;
	}
}
