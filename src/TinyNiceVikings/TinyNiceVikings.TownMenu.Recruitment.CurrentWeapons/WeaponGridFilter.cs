using System.Collections.Generic;
using TinyNiceVikings.Weapons;

namespace TinyNiceVikings.TownMenu.Recruitment.CurrentWeapons;

internal class WeaponGridFilter
{
	public List<int> TheseIconIndexes;

	public ViewType viewtype;

	public WeaponGridFilter(ViewType _viewtype, PlayerInventory playerinventory)
	{
		TheseIconIndexes = new List<int>();
		viewtype = _viewtype;
		List<int> weaponDisplayIndexesForStore = WeaponDisplayOrderHandler.GetWeaponDisplayIndexesForStore(playerinventory);
		switch (viewtype)
		{
		case ViewType.Equipped:
		{
			for (int l = 0; l < playerinventory.weaponsInventory.WeaponInventoryStatus.Length; l++)
			{
				if (playerinventory.weaponsInventory.WeaponInventoryStatus[l].IsCurrentlyInUse)
				{
					TheseIconIndexes.Add(l);
				}
			}
			break;
		}
		case ViewType.WeaponsRack_All:
		{
			for (int j = 0; j < weaponDisplayIndexesForStore.Count; j++)
			{
				TheseIconIndexes.Add(weaponDisplayIndexesForStore[j]);
			}
			break;
		}
		case ViewType.WeaponsRack_Held:
		{
			for (int k = 0; k < playerinventory.weaponsInventory.WeaponInventoryStatus.Length; k++)
			{
				if (playerinventory.weaponsInventory.WeaponInventoryStatus[k].NumberHeldInReserve >= 0)
				{
					TheseIconIndexes.Add(k);
				}
			}
			break;
		}
		default:
		{
			for (int i = 0; i < playerinventory.weaponsInventory.WeaponInventoryStatus.Length; i++)
			{
				TheseIconIndexes.Add(i);
			}
			break;
		}
		}
	}
}
