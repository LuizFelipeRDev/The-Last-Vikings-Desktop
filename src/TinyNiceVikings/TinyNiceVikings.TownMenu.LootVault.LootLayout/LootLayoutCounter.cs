using System;
using TinyNiceVikings.LootUsage;

namespace TinyNiceVikings.TownMenu.LootVault.LootLayout;

internal class LootLayoutCounter
{
	public int NumberOfCoinBoxes;

	public int NumberOfWoodBoxes;

	public int NumberOfNailBoxes;

	public int NumberOfClothBoxes;

	public int NumberOfRopeBoxes;

	private int PrivateNumberOfCoinBoxes;

	private int PrivateNumberOfWoodBoxes;

	private int PrivateNumberOfNailBoxes;

	private int PrivateNumberOfClothBoxes;

	private int PrivateNumberOfRopeBoxes;

	private int PrivateTotalNumberOfBoxes;

	public int TotalBoxes;

	public LootLayoutCounter(PlayerInventory inventory)
	{
		TotalBoxes = 0;
		NumberOfCoinBoxes = GetBoxCountFromValue(inventory.GetItemCount(LootType.Gold));
		TotalBoxes += NumberOfCoinBoxes;
		inventory.GetBoxesCountForLootLayoutController(ref TotalBoxes, ref NumberOfWoodBoxes, ref NumberOfNailBoxes, ref NumberOfClothBoxes, ref NumberOfRopeBoxes);
		PrivateNumberOfCoinBoxes = NumberOfCoinBoxes;
		PrivateNumberOfClothBoxes = NumberOfClothBoxes;
		PrivateNumberOfNailBoxes = NumberOfNailBoxes;
		PrivateNumberOfRopeBoxes = NumberOfRopeBoxes;
		PrivateNumberOfWoodBoxes = NumberOfWoodBoxes;
		PrivateTotalNumberOfBoxes = TotalBoxes;
	}

	public LootType GetTypeOfLootWillCountDownOnlyOnce_UseWisely()
	{
		LootType lootType = LootType.None;
		int num = Game1.Rnd.Next(0, PrivateTotalNumberOfBoxes);
		if (num < PrivateNumberOfCoinBoxes)
		{
			lootType = LootType.Gold;
			PrivateNumberOfCoinBoxes--;
		}
		else if (lootType == LootType.None)
		{
			num -= PrivateNumberOfCoinBoxes;
		}
		if (num < PrivateNumberOfClothBoxes && lootType == LootType.None)
		{
			lootType = LootType.Cloth;
			PrivateNumberOfClothBoxes--;
		}
		else if (lootType == LootType.None)
		{
			num -= PrivateNumberOfClothBoxes;
		}
		if (num < PrivateNumberOfNailBoxes && lootType == LootType.None)
		{
			lootType = LootType.Nails;
			PrivateNumberOfNailBoxes--;
		}
		else if (lootType == LootType.None)
		{
			num -= PrivateNumberOfNailBoxes;
		}
		if (num < PrivateNumberOfRopeBoxes && lootType == LootType.None)
		{
			lootType = LootType.Rope;
			PrivateNumberOfRopeBoxes--;
		}
		else if (lootType == LootType.None)
		{
			num -= PrivateNumberOfRopeBoxes;
		}
		if (num < PrivateNumberOfWoodBoxes && lootType == LootType.None)
		{
			lootType = LootType.Wood;
			PrivateNumberOfWoodBoxes--;
		}
		else if (lootType != LootType.None)
		{
		}
		if (lootType != LootType.None)
		{
			PrivateTotalNumberOfBoxes--;
		}
		return lootType;
	}

	internal static int GetBoxCountFromValue(int Value)
	{
		int num = (int)Math.Ceiling((float)Math.Min(Value, 100) / 10f);
		Value -= 100;
		if (Value > 0)
		{
			num += Math.Min(Value, 500) / 25;
			Value -= 500;
			if (Value > 0)
			{
				num += Math.Min(Value, 1000) / 100;
				Value -= 1000;
				if (Value > 0)
				{
					num += Math.Min(Value, 10000) / 500;
					Value -= 10000;
					if (Value > 0)
					{
						num += Math.Min(Value, 10000) / 1000;
						Value -= 10000;
					}
				}
			}
		}
		return num;
	}
}
