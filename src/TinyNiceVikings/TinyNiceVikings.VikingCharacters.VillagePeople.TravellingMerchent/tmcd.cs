using System.Collections.Generic;
using TinyNiceVikings.LootUsage;

namespace TinyNiceVikings.VikingCharacters.VillagePeople.TravellingMerchent;

internal class tmcd
{
	public void Set(ref List<int> Pindex)
	{
		int pCin = GetPCin(Pindex);
		bool flag = false;
		for (int i = 0; i < Pindex.Count; i++)
		{
			if (Pindex[i] == pCin)
			{
				flag = true;
			}
		}
		Pindex.Add(pCin);
	}

	private int GetPCin(List<int> Pindex)
	{
		int result = -1;
		if (Pindex.Count > -1)
		{
			result = ((Pindex.Count != 0) ? 1 : 0);
		}
		return result;
	}

	public LootList GetValues(int Pindex, ref int pc)
	{
		LootList lootList = new LootList(UseCon: true);
		switch (Pindex)
		{
		case 0:
			pc = 0;
			lootList = new LootList(UseCon: true);
			lootList.AddLootEntry(LootType.Wood, 25);
			lootList.AddLootEntry(LootType.Nails, 25);
			lootList.AddLootEntry(LootType.Rope, 25);
			lootList.AddLootEntry(LootType.Cloth, 25);
			lootList.AddLootEntry(LootType.Gold, 250);
			pc = 700 - (50 + pc);
			break;
		case 1:
			pc = 100;
			lootList = new LootList(UseCon: true);
			lootList.AddLootEntry(LootType.Gold, 5000);
			lootList.AddLootEntry(LootType.heroSoul, 400);
			lootList.AddLootEntry(LootType.Pet, 1);
			pc = 1400 - (100 + pc);
			break;
		}
		return lootList;
	}
}
