using System;
using TinyNiceVikings.LootUsage;

namespace TinyNiceVikings.TownMenu.Alchemist;

internal class AlCs
{
	public int GetCostInHackSilver(LootList lootlist)
	{
		int num = 0;
		int num2 = 0;
		float num3 = 0.1f;
		float num4 = 4f;
		for (int i = 0; i < lootlist.lootentries.Count; i++)
		{
			switch (lootlist.lootentries[i].loottype)
			{
			case LootType.Gold:
				num += (int)Math.Ceiling((float)lootlist.lootentries[i].GetPieceCount() * num3);
				break;
			case LootType.Wood:
				num2 += lootlist.lootentries[i].GetPieceCount();
				break;
			case LootType.Rope:
				num2 += lootlist.lootentries[i].GetPieceCount();
				break;
			case LootType.Nails:
				num2 += lootlist.lootentries[i].GetPieceCount();
				break;
			case LootType.Cloth:
				num2 += lootlist.lootentries[i].GetPieceCount();
				break;
			}
		}
		num += (int)Math.Ceiling((float)num2 * num4);
		if (num > 1000)
		{
			num = 1000;
		}
		return num;
	}
}
