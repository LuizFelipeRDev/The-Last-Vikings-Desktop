using System.Collections.Generic;
using SEngine.Input;

namespace TinyNiceVikings.TownMenu.Recruitment.CurrentWeapons;

internal class WeaponIconManager
{
	private WeaponGridFilter weapongridfilter;

	private List<WeaponIconWithStats> weaponsiconswithstats;

	private ViewType viewtype;

	public WeaponIconManager(ViewType _viewtype, PlayerInventory playerinventory)
	{
		viewtype = _viewtype;
		weapongridfilter = new WeaponGridFilter(_viewtype, playerinventory);
		weaponsiconswithstats = new List<WeaponIconWithStats>();
		for (int i = 0; i < weapongridfilter.TheseIconIndexes.Count; i++)
		{
		}
	}

	public void UpdateWeaponIconManager(TouchInput touchinput)
	{
	}
}
