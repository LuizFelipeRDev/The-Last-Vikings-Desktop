using SEngine;

namespace TinyNiceVikings.TownMenu.LootVault.GridPlacement;

internal class PlacementManager
{
	private int[] Heights;

	private int MaxHeight;

	public PlacementManager(int Width, int _MaxHeight)
	{
		Heights = new int[Width];
		MaxHeight = _MaxHeight;
	}

	public Vector2Int getNewPlacementPosition()
	{
		Vector2Int result = new Vector2Int(0, 0);
		bool flag = false;
		int num = 0;
		bool flag2 = false;
		while (!flag)
		{
			int num2 = Game1.Rnd.Next(0, Heights.Length);
			if (Heights[num2] < MaxHeight)
			{
				result = new Vector2Int(num2, Heights[num2]);
				Heights[num2]++;
				flag2 = true;
				flag = true;
			}
			else
			{
				num++;
				if (num > Heights.Length)
				{
					flag = true;
				}
			}
		}
		int num3 = -1;
		int num4 = 0;
		if (!flag2)
		{
			for (int i = 0; i < Heights.Length; i++)
			{
				if (!flag2 && Heights[i] < MaxHeight)
				{
					if (num3 == -1)
					{
						num3 = Heights[i];
						num4 = 0;
					}
					if (Heights[i] < num3)
					{
						num3 = Heights[i];
						num4 = 0;
					}
					if (Heights[i] == num3)
					{
						num4++;
					}
					result = new Vector2Int(i, Heights[i]);
					Heights[i]++;
					flag2 = true;
				}
			}
		}
		if (!flag2)
		{
			int num5 = Game1.Rnd.Next(0, num4);
			for (int j = 0; j < Heights.Length; j++)
			{
				if (!flag2 && Heights[j] == num3 && num5 == 0)
				{
					result = new Vector2Int(j, Heights[j]);
					Heights[j]++;
					flag2 = true;
				}
			}
		}
		return result;
	}
}
