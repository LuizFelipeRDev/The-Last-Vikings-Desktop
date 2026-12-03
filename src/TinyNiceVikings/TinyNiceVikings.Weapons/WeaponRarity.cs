using TinyNiceVikings.Gashapon.BlackHandGachaGenerator;

namespace TinyNiceVikings.Weapons;

internal class WeaponRarity
{
	internal static RarityDropType getrarity(Weapon weapontype)
	{
		WeaponData.getWeaponPower(weapontype, 0);
		RarityDropType rarity = WeaponData.weaponstrengths[(int)weapontype].rarity;
		return weapontype switch
		{
			_ => rarity, 
		};
	}
}
