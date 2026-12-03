namespace TinyNiceVikings.Weapons;

internal class WeaponGachaPair
{
	public int GachaRarity;

	public Weapon weapontype;

	public WeaponGachaPair(Weapon _weapontype, int _GachaRarity)
	{
		GachaRarity = _GachaRarity;
		weapontype = _weapontype;
	}
}
