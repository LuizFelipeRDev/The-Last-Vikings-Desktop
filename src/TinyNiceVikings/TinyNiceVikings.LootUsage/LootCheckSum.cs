using TinyNiceVikings.Boats;
using TinyNiceVikings.Economy;

namespace TinyNiceVikings.LootUsage;

internal class LootCheckSum
{
	internal static LootList masterlootlist;

	internal static LootList PercentagesMaterLootList;

	private static int AllPercentagesAddedTogether;

	internal static void CheckLoot()
	{
		masterlootlist = new LootList(UseCon: false);
		for (int i = 0; i < 14; i++)
		{
			AddToMasterList(ref masterlootlist, BoatCosts.GetCostForSeat((BoatType)i).GetAsLootList());
		}
		for (int j = 0; j < 14; j++)
		{
			AddToMasterList(ref masterlootlist, BoatCosts.GetBoatCostByBoat((BoatType)j).GetAsLootList());
		}
		for (int k = 0; k < masterlootlist.lootentries.Count; k++)
		{
			if (masterlootlist.lootentries[k].loottype == LootType.Gold)
			{
				masterlootlist.lootentries[k].SetPieceCountToZero();
				masterlootlist.lootentries.RemoveAt(k);
			}
		}
		PercentagesMaterLootList = new LootList(UseCon: false);
		decimal num = default(decimal);
		for (int l = 0; l < masterlootlist.lootentries.Count; l++)
		{
			num += (decimal)masterlootlist.lootentries[l].GetPieceCount();
		}
		for (int m = 0; m < masterlootlist.lootentries.Count; m++)
		{
			int num2 = (int)((decimal)masterlootlist.lootentries[m].GetPieceCount() / num * 100m);
			if (masterlootlist.lootentries[m].GetPieceCount() > 0 && num2 == 0)
			{
				num2 = 1;
			}
			PercentagesMaterLootList.AddLootEntry(masterlootlist.lootentries[m].loottype, num2);
		}
		AllPercentagesAddedTogether = 0;
		for (int n = 0; n < PercentagesMaterLootList.lootentries.Count; n++)
		{
			AllPercentagesAddedTogether += PercentagesMaterLootList.lootentries[n].GetPieceCount();
		}
	}

	internal static LootType GetLootTypeForNormalDrop(Player player)
	{
		if (masterlootlist == null || PercentagesMaterLootList == null)
		{
			CheckLoot();
		}
		LootType lootType = LootType.None;
		int num = Game1.Rnd.Next(0, AllPercentagesAddedTogether + 1);
		bool flag = Game1.Rnd.Next(0, 2) == 0;
		if (true)
		{
			lootType = player.stats.GetOverrideForNormalGachaDrop();
			if (lootType == LootType.None)
			{
				int num2 = Game1.Rnd.Next(0, 110);
				lootType = ((num2 >= 30) ? ((num2 < 54) ? LootType.Rope : ((num2 >= 74) ? LootType.Nails : LootType.Cloth)) : LootType.Wood);
			}
			player.stats.PlayerGotGachaFromRaid(lootType);
		}
		else
		{
			for (int i = 0; i < PercentagesMaterLootList.lootentries.Count; i++)
			{
				if (lootType == LootType.None)
				{
					num -= PercentagesMaterLootList.lootentries[i].GetPieceCount();
					if (num <= 0)
					{
						lootType = PercentagesMaterLootList.lootentries[i].loottype;
					}
				}
			}
		}
		return lootType;
	}

	internal static void AddToMasterList(ref LootList masterlist, LootList SmallList)
	{
		masterlist.MergeList(SmallList);
	}
}
