using Microsoft.Xna.Framework;
using SEngine;
using TinyNiceVikings.HeroInfo;
using TinyNiceVikings.TownMenu.Recruitment.CurrentWeapons;
using TinyNiceVikings.TownMenu.Recruitment.Heroes.HeroIcons;
using TinyNiceVikings.TownMenu.Recruitment.WeaponsAssignment;
using TinyNiceVikings.Weapons;

namespace TinyNiceVikings.TownMenu.MercenaryGacha.BarrysStuff;

internal class SimpleWeaponOrHero : GameObject
{
	private WeaponImage weaponimage;

	private HeroPortrait hero;

	public SimpleWeaponOrHero(Weapon weapon, Player player)
	{
		DrawRect = new Rectangle(112, 505, 34, 34);
		SetDrawOriginToCentre();
		scale = 3f;
		if (player.inventory.weaponsInventory.WeaponInventoryStatus[(int)weapon].NumberHeldInReserve >= 0)
		{
			weaponimage = new WeaponImage((int)weapon, WeaponIconStatus.Normal);
			fAlpha = 1f;
		}
		else
		{
			weaponimage = new WeaponImage((int)weapon, WeaponIconStatus.PreviouslyDiscovered_HoldingNone);
			fAlpha = 0.5f;
			weaponimage.fAlpha = 0.3f;
		}
	}

	public SimpleWeaponOrHero(HEROTYPE herotypr, Player player)
	{
		DrawRect = new Rectangle(112, 505, 34, 34);
		SetDrawOriginToCentre();
		scale = 3f;
		if (player.herostatusinfo.herostatuses[(int)herotypr].Getherocollectedstatus() != HeroCollectedState.NeverBeenFound)
		{
			hero = new HeroPortrait(herotypr);
			fAlpha = 1f;
		}
		else
		{
			hero = new HeroPortrait(herotypr);
			hero.fAlpha = 0.3f;
			fAlpha = 0.5f;
		}
	}

	public void UpdateSimpleWeaponOrHero()
	{
	}

	public void DrawSimpleWeaponOrHero(Vector2 Offset)
	{
		Draw(AssetContainer.pointspritebatch, AssetContainer.UISheet, Offset, fAlpha);
		if (weaponimage != null)
		{
			weaponimage.DrawWeaponImage(AssetContainer.pointspritebatch, Offset);
		}
		else
		{
			hero.DrawHeroPortrait(AssetContainer.pointspritebatch, Offset);
		}
	}
}
