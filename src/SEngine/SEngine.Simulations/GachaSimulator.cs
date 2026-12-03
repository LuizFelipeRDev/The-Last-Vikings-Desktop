using System;

namespace SEngine.Simulations;

public class GachaSimulator
{
	public static float RunGachaCounter(Random Rnd)
	{
		int num = 0;
		int num2 = 0;
		int num3 = 1000000;
		for (int i = 0; i < 100; i++)
		{
			int num4 = 0;
			bool[] array = new bool[6];
			for (int j = 0; j < 6; j++)
			{
				array[j] = false;
			}
			bool flag = false;
			while (!flag)
			{
				num4++;
				int num5 = Rnd.Next(0, 6);
				array[num5] = true;
				flag = true;
				for (int k = 0; k < 6; k++)
				{
					if (!array[k])
					{
						flag = false;
					}
				}
			}
			num += num4;
			if (num4 > num2)
			{
				num2 = num4;
			}
			if (num4 < num3)
			{
				num3 = num4;
			}
		}
		return (float)num / 100f;
	}

	public static void RunDuplicateCollectionCounter(int TotalCollectionSize = 20, int PremiumUnits = 15, int TotalDuplicatesRequired = 6, bool UseGuarantee = false, int NumberPerGuaratee = 6)
	{
		decimal num = default(decimal);
		int num2 = 0;
		bool flag = false;
		for (int i = 0; i < 10000; i++)
		{
			int[] array = new int[PremiumUnits];
			bool flag2 = false;
			while (!flag2)
			{
				if (num2 == NumberPerGuaratee)
				{
					num2 = 0;
					flag = false;
				}
				int num3 = Game1.Rnd.Next(0, TotalCollectionSize);
				if (num3 < PremiumUnits)
				{
					flag = true;
				}
				++num;
				num2++;
				if (UseGuarantee && NumberPerGuaratee == num2 && !flag)
				{
					num3 = Game1.Rnd.Next(0, PremiumUnits);
				}
				if (num3 >= array.Length || array[num3] >= TotalDuplicatesRequired)
				{
					continue;
				}
				array[num3]++;
				bool flag3 = true;
				for (int j = 0; j < array.Length; j++)
				{
					if (array[j] < TotalDuplicatesRequired)
					{
						flag3 = false;
					}
					if (flag3)
					{
						flag2 = true;
					}
				}
			}
		}
		Console.WriteLine("Rolls Required = " + num / 10000m);
	}
}
