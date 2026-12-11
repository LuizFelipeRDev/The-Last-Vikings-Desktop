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
			// Desktop: first milestone pack (Wolf pet), unlocks at 10 land battles.
			pc = 600;
			lootList = new LootList(UseCon: true);
			lootList.AddLootEntry(LootType.Gold, 500);
			lootList.AddLootEntry(LootType.heroSoul, 400);
			lootList.AddLootEntry(LootType.Pet, 1);
			break;
		case 1:
			// Desktop: repeatable supply pack, unlocks every 10 land battles from 20.
			pc = 250;
			lootList = new LootList(UseCon: true);
			lootList.AddLootEntry(LootType.Wood, 25);
			lootList.AddLootEntry(LootType.Nails, 25);
			lootList.AddLootEntry(LootType.Rope, 25);
			lootList.AddLootEntry(LootType.Cloth, 25);
			lootList.AddLootEntry(LootType.Gold, 250);
			break;
		}
		return lootList;
	}
}
