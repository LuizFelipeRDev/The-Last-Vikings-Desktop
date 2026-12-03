using Microsoft.Xna.Framework;
using TinyNiceVikings.HeroInfo;
using TinyNiceVikings.TownMenu.Recruitment.CurrentWeapons;
using TinyNiceVikings.TownMenu.Recruitment.Heroes.HeroIcons;
using TinyNiceVikings.Weapons;

namespace TinyNiceVikings.TownMenu.MercenaryGacha.BarrysStuff;

internal class ThingForFinding
{
	public Vector2 Location;

	private HeroIcon heroicon;

	private WeaponIconWithStats weaponiconwithstats;

	private SimpleWeaponOrHero simpleweaponorhero;

	public ThingForFinding(WeaponGachaPair weapongachapair, Player player)
	{
		simpleweaponorhero = new SimpleWeaponOrHero(weapongachapair.weapontype, player);
	}

	public ThingForFinding(HEROTYPE hero, Player player)
	{
		simpleweaponorhero = new SimpleWeaponOrHero(hero, player);
	}

	public void DrawThingForFinding(Vector2 Offset)
	{
		if (simpleweaponorhero != null)
		{
			simpleweaponorhero.DrawSimpleWeaponOrHero(Offset + Location);
		}
	}
}
