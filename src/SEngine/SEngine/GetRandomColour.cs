using System;
using Microsoft.Xna.Framework;

namespace SEngine;

public class GetRandomColour
{
	public static Vector3 GetRandomBrightColour(Random Rnd)
	{
		float Red = 0f;
		float Green = 0f;
		float Blue = 0f;
		GetRandomBrightColour(ref Red, ref Green, ref Blue, Rnd);
		return new Vector3(Red, Green, Blue);
	}

	public static void GetRandomBrightColour(ref float Red, ref float Green, ref float Blue, Random Rnd)
	{
		bool flag = false;
		bool flag2 = true;
		bool flag3 = true;
		bool flag4 = true;
		switch (Rnd.Next(0, 15))
		{
		case 0:
			flag2 = false;
			break;
		case 1:
			flag3 = false;
			break;
		case 2:
			flag4 = false;
			break;
		case 3:
			flag2 = false;
			flag3 = false;
			break;
		case 4:
			flag2 = false;
			flag4 = false;
			break;
		case 5:
			flag3 = false;
			flag4 = false;
			break;
		}
		while (!flag)
		{
			if (flag2)
			{
				Red = (float)Rnd.Next(0, 100) * 0.01f;
			}
			if (flag3)
			{
				Green = (float)Rnd.Next(0, 100) * 0.01f;
			}
			if (flag4)
			{
				Blue = (float)Rnd.Next(0, 100) * 0.01f;
			}
			if (Red > 0.7f || Green > 0.7f || Blue > 0.7f)
			{
				flag = true;
			}
		}
	}
}
