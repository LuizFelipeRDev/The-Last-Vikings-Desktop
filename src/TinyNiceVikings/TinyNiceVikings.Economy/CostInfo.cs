using System;
using TinyNiceVikings.LootUsage;

namespace TinyNiceVikings.Economy;

internal class CostInfo
{
	public int CostInGold;

	public int CostInWood;

	public int CostInRopes;

	public int CostInCloth;

	public int CostInNails;

	public void SetCosts(int _CostInGold, int _CostInWood, int _CostInRopes, int _CostInCloth, int _CostInNails)
	{
		CostInWood = _CostInWood;
		CostInGold = _CostInGold;
		CostInRopes = _CostInRopes;
		CostInCloth = _CostInCloth;
		CostInNails = _CostInNails;
	}

	public float GetScale(bool UseGold)
	{
		float result = 10f;
		float val = 0f;
		if (UseGold)
		{
			val = CostInGold;
		}
		val = Math.Max(val, CostInWood);
		val = Math.Max(val, CostInRopes);
		val = Math.Max(val, CostInCloth);
		val = Math.Max(val, CostInNails);
		if (val > 10f)
		{
			result = 25f;
		}
		if (val > 25f)
		{
			result = 50f;
		}
		if (val > 50f)
		{
			result = 100f;
		}
		if (val > 100f)
		{
			result = 500f;
		}
		if (val > 500f)
		{
			result = 1000f;
		}
		if (val > 1000f)
		{
			result = (int)(val / 1000f) * 10000;
		}
		return result;
	}

	public float GetValueForBarsInShop(int Index, float Max)
	{
		float result = 0f;
		switch (Index)
		{
		case 0:
			result = (float)CostInWood / Max;
			break;
		case 1:
			result = (float)CostInCloth / Max;
			break;
		case 2:
			result = (float)CostInNails / Max;
			break;
		case 3:
			result = (float)CostInRopes / Max;
			break;
		}
		return result;
	}

	public float GetProgressValueForBarsInShop(int Index, float Max, PlayerInventory inventory)
	{
		float valueForBarsInShop = GetValueForBarsInShop(Index, Max);
		float val = 0f;
		switch (Index)
		{
		case 0:
			val = (float)inventory.GetItemCount(LootType.Wood) / Max;
			break;
		case 1:
			val = (float)inventory.GetItemCount(LootType.Cloth) / Max;
			break;
		case 2:
			val = (float)inventory.GetItemCount(LootType.Nails) / Max;
			break;
		case 3:
			val = (float)inventory.GetItemCount(LootType.Rope) / Max;
			break;
		}
		return Math.Min(val, valueForBarsInShop);
	}

	public LootList GetAsLootList()
	{
		LootList lootList = new LootList(UseCon: false);
		if (CostInGold > 0)
		{
			lootList.AddLootEntry(LootType.Gold, CostInGold);
		}
		if (CostInRopes > 0)
		{
			lootList.AddLootEntry(LootType.Rope, CostInRopes);
		}
		if (CostInNails > 0)
		{
			lootList.AddLootEntry(LootType.Nails, CostInNails);
		}
		if (CostInWood > 0)
		{
			lootList.AddLootEntry(LootType.Wood, CostInWood);
		}
		if (CostInCloth > 0)
		{
			lootList.AddLootEntry(LootType.Cloth, CostInCloth);
		}
		return lootList;
	}
}
