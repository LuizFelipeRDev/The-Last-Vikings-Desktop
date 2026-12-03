using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework;

namespace SEngine.Layout;

public class CircleSprialLayout
{
	public static List<Vector2> GetSPiralLayout(int TotalThings, float ExtraRadiusPerLayer, float ObjectHigherWidth, float Ellispoidness, bool FillEvenOnLastRing = false)
	{
		List<Vector2> list = new List<Vector2>();
		int num = TotalThings;
		float num2 = 0f;
		int num3 = 1;
		float num4 = 0f;
		while (num > 0)
		{
			for (int i = 0; i < num3; i++)
			{
				if (num > 0)
				{
					Vector2 pointOffsetFromAngle = MathStuff.GetPointOffsetFromAngle(-(float)Math.PI / 2f + num4 * (float)i, num2 * ExtraRadiusPerLayer);
					pointOffsetFromAngle.Y *= Ellispoidness;
					list.Add(pointOffsetFromAngle);
					num--;
				}
			}
			num2 += 1f;
			float circleCircumnference = MathStuff.GetCircleCircumnference(ExtraRadiusPerLayer * num2);
			float num5 = circleCircumnference / ObjectHigherWidth;
			num5 = (float)Math.Round(num5);
			if ((float)num < num5 && FillEvenOnLastRing)
			{
				num5 = num;
			}
			num3 = (int)num5;
			num4 = (float)(Math.PI * 2.0 / (double)num5);
		}
		return list;
	}
}
