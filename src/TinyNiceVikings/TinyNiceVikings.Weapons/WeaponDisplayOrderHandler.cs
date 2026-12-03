using System.Collections.Generic;

namespace TinyNiceVikings.Weapons;

internal class WeaponDisplayOrderHandler
{
	internal static List<int> GetWeaponDisplayIndexesForStore(PlayerInventory playerinventory)
	{
		List<int> list = new List<int>();
		for (int i = 0; i < 33; i++)
		{
			list.Add(i);
		}
		list.Add(40);
		list.Add(41);
		list.Add(42);
		list.Add(43);
		list.Add(44);
		list.Add(47);
		list.Add(48);
		list.Add(49);
		if (playerinventory.weaponsInventory.WeaponInventoryStatus[33].NumberHeldInReserve >= 0)
		{
			list.Add(33);
		}
		if (playerinventory.weaponsInventory.WeaponInventoryStatus[34].NumberHeldInReserve >= 0)
		{
			list.Add(34);
		}
		if (playerinventory.weaponsInventory.WeaponInventoryStatus[35].NumberHeldInReserve >= 0)
		{
			list.Add(35);
		}
		if (playerinventory.weaponsInventory.WeaponInventoryStatus[36].NumberHeldInReserve >= 0)
		{
			list.Add(36);
		}
		if (playerinventory.weaponsInventory.WeaponInventoryStatus[37].NumberHeldInReserve >= 0)
		{
			list.Add(37);
		}
		if (playerinventory.weaponsInventory.WeaponInventoryStatus[38].NumberHeldInReserve >= 0)
		{
			list.Add(38);
		}
		if (playerinventory.weaponsInventory.WeaponInventoryStatus[39].NumberHeldInReserve >= 0)
		{
			list.Add(39);
		}
		if (playerinventory.weaponsInventory.WeaponInventoryStatus[45].NumberHeldInReserve >= 0)
		{
			list.Add(45);
		}
		if (playerinventory.weaponsInventory.WeaponInventoryStatus[46].NumberHeldInReserve >= 0)
		{
			list.Add(46);
		}
		return list;
	}
}
