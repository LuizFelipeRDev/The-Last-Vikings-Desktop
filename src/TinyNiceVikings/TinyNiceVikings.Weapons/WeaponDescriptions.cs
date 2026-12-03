using System;
using System.Collections.Generic;
using SEngine.Localization;
using TinyNiceVikings.BeachBattle.BattleSimulator;

namespace TinyNiceVikings.Weapons;

internal class WeaponDescriptions
{
	internal static void GetWeaponDescription(Weapon WeaponType, ref List<string> Text)
	{
		Text.Add(Localization.GetText(2619));
		switch (WeaponType)
		{
		case Weapon.BattleAxe:
			break;
		case Weapon.IronSword:
			break;
		case Weapon.WoodenShield:
			break;
		case Weapon.ShortBow:
			break;
		case Weapon.MetalShield:
			break;
		case Weapon.Mace:
			break;
		case Weapon.SteelSword:
			break;
		case Weapon.Hammer:
			break;
		case Weapon.Scimitar:
			break;
		case Weapon.Spear:
			break;
		case Weapon.LongBow:
			break;
		case Weapon.Dagger:
			break;
		case Weapon.Zweihander:
			break;
		case Weapon.LeafSpear:
			break;
		case Weapon.Glaive:
			break;
		case Weapon.Atgeir:
			break;
		case Weapon.BlackAxe:
			break;
		case Weapon.Skeggox:
			break;
		case Weapon.PurpleAxe:
			break;
		case Weapon.ButterflyAxe:
			break;
		case Weapon.TornadoAxe:
			break;
		case Weapon.ArrowSword:
			break;
		case Weapon.SquareHiltSword:
			break;
		case Weapon.BlackWhiteSword:
			break;
		case Weapon.SilverBow:
			break;
		case Weapon.WoodenBow:
			break;
		case Weapon.DragonBow:
			break;
		case Weapon.CrossGoldBow:
			break;
		case Weapon.RedShield:
			break;
		case Weapon.FrostShield:
			break;
		case Weapon.KiteShield:
			break;
		case Weapon.BlueMace:
			break;
		case Weapon.Tenderiser:
			break;
		case Weapon.EV_RainbowSpear:
			break;
		case Weapon.EV_RubyShield:
			break;
		case Weapon.EV_BlueSpear:
			break;
		case Weapon.EV_DarkHammer:
			break;
		case Weapon.EV_ForkSpear:
			break;
		case Weapon.EV_GreenHammer:
			break;
		case Weapon.EV_DinoAxe:
			break;
		case Weapon.Gacha_GoldenLance:
			break;
		case Weapon.Gacha_AmethystBlade:
			break;
		case Weapon.Gacha_ObsidianReaver:
			break;
		case Weapon.Gacha_SunstoneHammer:
			break;
		case Weapon.Pincer:
			break;
		case Weapon.EV_VirgosAxe:
			break;
		case Weapon.EV_CrystalIceBlade:
			break;
		case Weapon.Gacha_WindRazor:
			break;
		case Weapon.Gacha_LegionGreatShield:
			break;
		case Weapon.Gacha_Thorns:
			break;
		}
	}

	internal static void AddStatsToDescription(Weapon WeaponType, ref List<string> Text, Player player)
	{
		if (player.inventory.weaponsInventory.WeaponInventoryStatus[(int)WeaponType].NumberHeldInReserve != -1)
		{
			bool flag = true;
			if (WeaponData.weaponstrengths[(int)WeaponType] != null)
			{
				GenericAttackUnit weaponAtLevel = WeaponData.weaponstrengths[(int)WeaponType].GetWeaponAtLevel(player.inventory.weaponsInventory.WeaponInventoryStatus[(int)WeaponType].CurrentUpgradeLevel);
				Text.Add(" ");
				Text.Add(Localization.GetText(2620) + Math.Ceiling(weaponAtLevel.AttackDmg));
				Text.Add(Localization.GetText(2621) + Math.Ceiling(weaponAtLevel.Evade));
				Text.Add(Localization.GetText(2622) + Math.Ceiling(weaponAtLevel.Critical));
				Text.Add(" ");
			}
		}
	}
}
