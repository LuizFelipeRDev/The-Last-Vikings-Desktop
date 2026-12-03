using System.Collections.Generic;
using Microsoft.Xna.Framework;
using SEngine.Localization;
using TinyNiceVikings.BeachBattle.BattleSimulator;
using TinyNiceVikings.Gashapon.BlackHandGachaGenerator;

namespace TinyNiceVikings.Weapons;

internal class WeaponData
{
	internal static float MaximumShieldStrengthForWeapon = 40f;

	internal static float MaximumDamageStrengthForWeapon = 40f;

	internal static float MaximumAccuracyStrengthForWeapon = 40f;

	internal static float MaxNumberOfLevelsForWeaponUpgrades = 5f;

	internal static WeaponStrength[] weaponstrengths;

	internal static WeaponDropData weapondropdata;

	internal static int GetHighestLevelForWeapon()
	{
		return 5;
	}

	internal static RarityDropType GetWeaponRarity(Weapon weapon)
	{
		if (weaponstrengths == null)
		{
			weaponstrengths = new WeaponStrength[51];
		}
		if (weaponstrengths[(int)weapon] == null)
		{
			getWeaponPower(weapon, 0);
		}
		return weaponstrengths[(int)weapon].rarity;
	}

	internal static GenericAttackUnit getWeaponPower(Weapon weapon, int LevelOfWeapon)
	{
		if (weaponstrengths == null)
		{
			weaponstrengths = new WeaponStrength[51];
		}
		if (weaponstrengths[(int)weapon] == null)
		{
			switch (weapon)
			{
			case Weapon.WoodenShield:
				weaponstrengths[(int)weapon] = new WeaponStrength(1f, 0f, 0f, 4f, 0f, 0f, RarityDropType.Normal);
				break;
			case Weapon.IronSword:
				weaponstrengths[(int)weapon] = new WeaponStrength(0f, 1f, 0f, 0f, 3f, 2f, RarityDropType.Normal);
				break;
			case Weapon.BattleAxe:
				weaponstrengths[(int)weapon] = new WeaponStrength(0f, 3f, 0f, 0f, 7f, 0f, RarityDropType.VeryRare);
				break;
			case Weapon.ShortBow:
				weaponstrengths[(int)weapon] = new WeaponStrength(0f, 0.5f, 1.5f, 0f, 2f, 3f, RarityDropType.Normal);
				break;
			case Weapon.MetalShield:
				weaponstrengths[(int)weapon] = new WeaponStrength(2f, 0f, 0f, 5f, 0f, 0f, RarityDropType.Rare);
				break;
			case Weapon.Mace:
				weaponstrengths[(int)weapon] = new WeaponStrength(0f, 2f, 0.5f, 0f, 4f, 1f, RarityDropType.Normal);
				break;
			case Weapon.SteelSword:
				weaponstrengths[(int)weapon] = new WeaponStrength(0f, 1f, 1f, 0f, 4f, 2f, RarityDropType.Rare);
				break;
			case Weapon.Hammer:
				weaponstrengths[(int)weapon] = new WeaponStrength(0f, 3f, 0.5f, 0f, 5f, 2f, RarityDropType.VeryRare);
				break;
			case Weapon.Scimitar:
				weaponstrengths[(int)weapon] = new WeaponStrength(0f, 1f, 4f, 0f, 1f, 9f, RarityDropType.UltraRare);
				break;
			case Weapon.Spear:
				weaponstrengths[(int)weapon] = new WeaponStrength(0f, 1f, 1.5f, 0f, 1f, 5f, RarityDropType.Normal);
				break;
			case Weapon.LongBow:
				weaponstrengths[(int)weapon] = new WeaponStrength(0f, 2f, 2f, 0f, 3f, 4f, RarityDropType.Rare);
				break;
			case Weapon.Dagger:
				weaponstrengths[(int)weapon] = new WeaponStrength(0f, 0.5f, 1f, 0f, 1f, 4f, RarityDropType.Normal);
				break;
			case Weapon.Zweihander:
				weaponstrengths[(int)weapon] = new WeaponStrength(0f, 2f, 1f, 0f, 4f, 3f, RarityDropType.VeryRare);
				break;
			case Weapon.LeafSpear:
				weaponstrengths[(int)weapon] = new WeaponStrength(0f, 1f, 5f, 0f, 2f, 10f, RarityDropType.UltraRare);
				break;
			case Weapon.Glaive:
				weaponstrengths[(int)weapon] = new WeaponStrength(0f, 1f, 2f, 0f, 1f, 6f, RarityDropType.Rare);
				break;
			case Weapon.Atgeir:
				weaponstrengths[(int)weapon] = new WeaponStrength(0f, 1f, 3f, 0f, 1f, 7f, RarityDropType.VeryRare);
				break;
			case Weapon.BlackAxe:
				weaponstrengths[(int)weapon] = new WeaponStrength(0f, 5.5f, 0f, 0f, 10f, 0f, RarityDropType.UltraRare);
				break;
			case Weapon.Skeggox:
				weaponstrengths[(int)weapon] = new WeaponStrength(0f, 2.5f, 0f, 0f, 6f, 0f, RarityDropType.Rare);
				break;
			case Weapon.PurpleAxe:
				weaponstrengths[(int)weapon] = new WeaponStrength(0f, 1.5f, 0f, 0f, 5f, 0f, RarityDropType.Normal);
				break;
			case Weapon.ButterflyAxe:
				weaponstrengths[(int)weapon] = new WeaponStrength(0f, 4f, 0f, 0f, 8f, 0f, RarityDropType.VeryRare);
				break;
			case Weapon.TornadoAxe:
				weaponstrengths[(int)weapon] = new WeaponStrength(0f, 4.5f, 0f, 0f, 9f, 0f, RarityDropType.UltraRare);
				break;
			case Weapon.ArrowSword:
				weaponstrengths[(int)weapon] = new WeaponStrength(0f, 2f, 1.5f, 0f, 4f, 4f, RarityDropType.VeryRare);
				break;
			case Weapon.SquareHiltSword:
				weaponstrengths[(int)weapon] = new WeaponStrength(0f, 2f, 0f, 0f, 3f, 3f, RarityDropType.Normal);
				break;
			case Weapon.BlackWhiteSword:
				weaponstrengths[(int)weapon] = new WeaponStrength(0f, 3f, 2f, 0f, 5f, 4f, RarityDropType.UltraRare);
				break;
			case Weapon.SilverBow:
				weaponstrengths[(int)weapon] = new WeaponStrength(0f, 2f, 3f, 0f, 3f, 5f, RarityDropType.UltraRare);
				break;
			case Weapon.WoodenBow:
				weaponstrengths[(int)weapon] = new WeaponStrength(0f, 1f, 2f, 0f, 2f, 4f, RarityDropType.Normal);
				break;
			case Weapon.DragonBow:
				weaponstrengths[(int)weapon] = new WeaponStrength(0f, 1f, 2.5f, 0f, 2f, 5f, RarityDropType.VeryRare);
				break;
			case Weapon.CrossGoldBow:
				weaponstrengths[(int)weapon] = new WeaponStrength(0f, 2f, 3.5f, 0f, 3f, 6f, RarityDropType.UltraRare);
				break;
			case Weapon.RedShield:
				weaponstrengths[(int)weapon] = new WeaponStrength(2.5f, 0f, 0f, 6f, 0f, 0f, RarityDropType.VeryRare);
				break;
			case Weapon.FrostShield:
				weaponstrengths[(int)weapon] = new WeaponStrength(4f, 0f, 0f, 8f, 0f, 0f, RarityDropType.UltraRare);
				break;
			case Weapon.KiteShield:
				weaponstrengths[(int)weapon] = new WeaponStrength(3f, 0f, 0f, 7f, 0f, 0f, RarityDropType.UltraRare);
				break;
			case Weapon.BlueMace:
				weaponstrengths[(int)weapon] = new WeaponStrength(0f, 3.5f, 1.5f, 0f, 6f, 3f, RarityDropType.UltraRare);
				break;
			case Weapon.Tenderiser:
				weaponstrengths[(int)weapon] = new WeaponStrength(0f, 2.5f, 0.5f, 0f, 5f, 1f, RarityDropType.Rare);
				break;
			case Weapon.EV_DinoAxe:
				weaponstrengths[(int)weapon] = new WeaponStrength(0f, 6f, 0f, 0f, 8f, 3f, RarityDropType.UltraRare);
				break;
			case Weapon.EV_RainbowSpear:
				weaponstrengths[(int)weapon] = new WeaponStrength(2f, 2f, 2f, 5f, 5f, 5f, RarityDropType.UltraRare);
				break;
			case Weapon.EV_ForkSpear:
				weaponstrengths[(int)weapon] = new WeaponStrength(0f, 2f, 4f, 0f, 4f, 7f, RarityDropType.UltraRare);
				break;
			case Weapon.EV_BlueSpear:
				weaponstrengths[(int)weapon] = new WeaponStrength(0f, 2.5f, 3f, 0f, 5f, 6f, RarityDropType.UltraRare);
				break;
			case Weapon.EV_GreenHammer:
				weaponstrengths[(int)weapon] = new WeaponStrength(0f, 4f, 2f, 0f, 6f, 4f, RarityDropType.UltraRare);
				break;
			case Weapon.EV_DarkHammer:
				weaponstrengths[(int)weapon] = new WeaponStrength(0f, 3.5f, 2f, 0f, 7f, 3f, RarityDropType.UltraRare);
				break;
			case Weapon.EV_RubyShield:
				weaponstrengths[(int)weapon] = new WeaponStrength(4.5f, 0f, 0f, 10f, 0f, 0f, RarityDropType.UltraRare);
				break;
			case Weapon.Gacha_GoldenLance:
				weaponstrengths[(int)weapon] = new WeaponStrength(0f, 3f, 3f, 0f, 5f, 7f, RarityDropType.UltraRare);
				break;
			case Weapon.Gacha_AmethystBlade:
				weaponstrengths[(int)weapon] = new WeaponStrength(0f, 3f, 2.5f, 0f, 6f, 4f, RarityDropType.UltraRare);
				break;
			case Weapon.Gacha_ObsidianReaver:
				weaponstrengths[(int)weapon] = new WeaponStrength(0f, 4f, 1f, 0f, 7f, 2f, RarityDropType.UltraRare);
				break;
			case Weapon.Gacha_SunstoneHammer:
				weaponstrengths[(int)weapon] = new WeaponStrength(0f, 3.5f, 2f, 0f, 6.5f, 4f, RarityDropType.UltraRare);
				break;
			case Weapon.Pincer:
				weaponstrengths[(int)weapon] = new WeaponStrength(0.5f, 1.5f, 1f, 1f, 4f, 2f, RarityDropType.Rare);
				break;
			case Weapon.EV_VirgosAxe:
				weaponstrengths[(int)weapon] = new WeaponStrength(0f, 4.5f, 1.5f, 0f, 8f, 3.5f, RarityDropType.UltraRare);
				break;
			case Weapon.EV_CrystalIceBlade:
				weaponstrengths[(int)weapon] = new WeaponStrength(1.5f, 3.5f, 1.5f, 3f, 6f, 3f, RarityDropType.UltraRare);
				break;
			case Weapon.Gacha_WindRazor:
				weaponstrengths[(int)weapon] = new WeaponStrength(0f, 2f, 4f, 0f, 4f, 7.5f, RarityDropType.UltraRare);
				break;
			case Weapon.Gacha_LegionGreatShield:
				weaponstrengths[(int)weapon] = new WeaponStrength(4f, 1f, 0f, 8f, 2.5f, 0f, RarityDropType.UltraRare);
				break;
			case Weapon.Gacha_Thorns:
				weaponstrengths[(int)weapon] = new WeaponStrength(0.5f, 2f, 4.5f, 1.5f, 2f, 7f, RarityDropType.UltraRare);
				break;
			default:
				weaponstrengths[(int)weapon] = new WeaponStrength(0f, 1f, 0f, 2f, 2f, 2f, RarityDropType.Normal);
				break;
			}
		}
		return weaponstrengths[(int)weapon].GetWeaponAtLevel(LevelOfWeapon);
	}

	internal static List<int> GetAllWeaponsForSeaBattleThisTown(int TwonIndex, int Wave)
	{
		if (weapondropdata == null)
		{
			weapondropdata = new WeaponDropData();
		}
		return weapondropdata.GetAllWeaponsThatCanBeFoundInThisSTage(TwonIndex, Wave);
	}

	internal static Weapon GetWeaponDrop(int TwonIndex, int Wave)
	{
		if (weapondropdata == null)
		{
			weapondropdata = new WeaponDropData();
		}
		return weapondropdata.GetWeaponForThisStage(TwonIndex, Wave);
	}

	internal static Rectangle GetWeaponRect(Weapon weapontype, bool IsBrokenVersion = false)
	{
		Rectangle result = new Rectangle(0, 0, 1, 1);
		switch (weapontype)
		{
		case Weapon.BattleAxe:
			result = new Rectangle(1006, 0, 18, 27);
			if (IsBrokenVersion)
			{
				result = new Rectangle(840, 20, 18, 27);
			}
			break;
		case Weapon.WoodenShield:
			result = new Rectangle(982, 0, 23, 22);
			if (IsBrokenVersion)
			{
				result = new Rectangle(816, 20, 23, 22);
			}
			break;
		case Weapon.IronSword:
			result = new Rectangle(959, 0, 22, 22);
			if (IsBrokenVersion)
			{
				result = new Rectangle(793, 20, 22, 22);
			}
			break;
		case Weapon.ShortBow:
			result = new Rectangle(938, 0, 20, 20);
			if (IsBrokenVersion)
			{
				result = new Rectangle(772, 20, 20, 21);
			}
			break;
		case Weapon.MetalShield:
			result = new Rectangle(912, 0, 25, 25);
			if (IsBrokenVersion)
			{
				result = new Rectangle(746, 20, 25, 25);
			}
			break;
		case Weapon.Mace:
			result = new Rectangle(888, 0, 23, 23);
			if (IsBrokenVersion)
			{
				result = new Rectangle(722, 20, 23, 21);
			}
			break;
		case Weapon.SteelSword:
			result = new Rectangle(1002, 28, 22, 22);
			if (IsBrokenVersion)
			{
				result = new Rectangle(838, 47, 22, 23);
			}
			break;
		case Weapon.Hammer:
			result = new Rectangle(978, 23, 23, 23);
			if (IsBrokenVersion)
			{
				result = new Rectangle(814, 43, 23, 21);
			}
			break;
		case Weapon.Scimitar:
			result = new Rectangle(956, 23, 21, 25);
			if (IsBrokenVersion)
			{
				result = new Rectangle(796, 43, 17, 25);
			}
			break;
		case Weapon.Spear:
			result = new Rectangle(932, 25, 23, 23);
			if (IsBrokenVersion)
			{
				result = new Rectangle(772, 43, 23, 18);
			}
			break;
		case Weapon.LongBow:
			result = new Rectangle(906, 26, 25, 25);
			if (IsBrokenVersion)
			{
				result = new Rectangle(698, 20, 23, 25);
			}
			break;
		case Weapon.Dagger:
			result = new Rectangle(886, 24, 19, 19);
			if (IsBrokenVersion)
			{
				result = new Rectangle(678, 20, 19, 19);
			}
			break;
		case Weapon.Zweihander:
			result = new Rectangle(861, 19, 24, 24);
			if (IsBrokenVersion)
			{
				result = new Rectangle(653, 20, 24, 24);
			}
			break;
		case Weapon.LeafSpear:
			result = new Rectangle(764, 71, 25, 25);
			if (IsBrokenVersion)
			{
				result = new Rectangle(528, 182, 16, 21);
			}
			break;
		case Weapon.Glaive:
			result = new Rectangle(790, 71, 25, 26);
			if (IsBrokenVersion)
			{
				result = new Rectangle(572, 158, 22, 16);
			}
			break;
		case Weapon.Atgeir:
			result = new Rectangle(816, 71, 27, 25);
			if (IsBrokenVersion)
			{
				result = new Rectangle(549, 157, 22, 20);
			}
			break;
		case Weapon.BlackAxe:
			result = new Rectangle(844, 71, 19, 25);
			if (IsBrokenVersion)
			{
				result = new Rectangle(546, 232, 19, 26);
			}
			break;
		case Weapon.Skeggox:
			result = new Rectangle(774, 98, 15, 24);
			if (IsBrokenVersion)
			{
				result = new Rectangle(620, 156, 15, 20);
			}
			break;
		case Weapon.PurpleAxe:
			result = new Rectangle(791, 98, 21, 26);
			if (IsBrokenVersion)
			{
				result = new Rectangle(595, 178, 22, 25);
			}
			break;
		case Weapon.ButterflyAxe:
			result = new Rectangle(813, 98, 17, 27);
			if (IsBrokenVersion)
			{
				result = new Rectangle(615, 230, 20, 26);
			}
			break;
		case Weapon.TornadoAxe:
			result = new Rectangle(831, 98, 26, 24);
			if (IsBrokenVersion)
			{
				result = new Rectangle(592, 231, 22, 25);
			}
			break;
		case Weapon.ArrowSword:
			result = new Rectangle(734, 157, 24, 24);
			if (IsBrokenVersion)
			{
				result = new Rectangle(595, 157, 24, 20);
			}
			break;
		case Weapon.SquareHiltSword:
			result = new Rectangle(733, 183, 25, 25);
			if (IsBrokenVersion)
			{
				result = new Rectangle(584, 205, 25, 25);
			}
			break;
		case Weapon.BlackWhiteSword:
			result = new Rectangle(734, 208, 24, 24);
			if (IsBrokenVersion)
			{
				result = new Rectangle(570, 178, 24, 26);
			}
			break;
		case Weapon.SilverBow:
			result = new Rectangle(706, 157, 26, 26);
			if (IsBrokenVersion)
			{
				result = new Rectangle(560, 205, 23, 26);
			}
			break;
		case Weapon.WoodenBow:
			result = new Rectangle(711, 184, 21, 21);
			if (IsBrokenVersion)
			{
				result = new Rectangle(546, 182, 23, 22);
			}
			break;
		case Weapon.DragonBow:
			result = new Rectangle(707, 206, 25, 25);
			if (IsBrokenVersion)
			{
				result = new Rectangle(566, 232, 25, 25);
			}
			break;
		case Weapon.CrossGoldBow:
			result = new Rectangle(706, 232, 26, 26);
			if (IsBrokenVersion)
			{
				result = new Rectangle(610, 205, 25, 25);
			}
			break;
		case Weapon.RedShield:
			result = new Rectangle(681, 206, 25, 25);
			if (IsBrokenVersion)
			{
				result = new Rectangle(475, 157, 25, 25);
			}
			break;
		case Weapon.FrostShield:
			result = new Rectangle(663, 157, 25, 25);
			if (IsBrokenVersion)
			{
				result = new Rectangle(502, 157, 25, 25);
			}
			break;
		case Weapon.KiteShield:
			result = new Rectangle(689, 157, 16, 26);
			if (IsBrokenVersion)
			{
				result = new Rectangle(618, 178, 17, 26);
			}
			break;
		case Weapon.BlueMace:
			result = new Rectangle(636, 157, 26, 26);
			if (IsBrokenVersion)
			{
				result = new Rectangle(530, 158, 18, 24);
			}
			break;
		case Weapon.Tenderiser:
			result = new Rectangle(689, 184, 21, 21);
			if (IsBrokenVersion)
			{
				result = new Rectangle(540, 206, 19, 22);
			}
			break;
		case Weapon.EV_RainbowSpear:
			result = new Rectangle(494, 211, 26, 26);
			if (IsBrokenVersion)
			{
				result = new Rectangle(636, 208, 18, 22);
			}
			break;
		case Weapon.EV_RubyShield:
			result = new Rectangle(660, 184, 19, 24);
			if (IsBrokenVersion)
			{
				result = new Rectangle(655, 235, 24, 23);
			}
			break;
		case Weapon.EV_BlueSpear:
			result = new Rectangle(655, 209, 25, 25);
			if (IsBrokenVersion)
			{
				result = new Rectangle(521, 211, 18, 23);
			}
			break;
		case Weapon.EV_DarkHammer:
			result = new Rectangle(636, 184, 23, 23);
			if (IsBrokenVersion)
			{
				result = new Rectangle(636, 231, 18, 27);
			}
			break;
		case Weapon.EV_ForkSpear:
			result = new Rectangle(733, 233, 26, 26);
			if (IsBrokenVersion)
			{
				result = new Rectangle(636, 208, 18, 22);
			}
			break;
		case Weapon.EV_GreenHammer:
			result = new Rectangle(500, 238, 21, 21);
			if (IsBrokenVersion)
			{
				result = new Rectangle(522, 245, 15, 21);
			}
			break;
		case Weapon.EV_DinoAxe:
			result = new Rectangle(688, 232, 17, 27);
			if (IsBrokenVersion)
			{
				result = new Rectangle(507, 183, 20, 27);
			}
			break;
		case Weapon.Gacha_GoldenLance:
			result = new Rectangle(759, 185, 23, 23);
			if (IsBrokenVersion)
			{
				result = new Rectangle(759, 209, 24, 24);
			}
			break;
		case Weapon.Gacha_AmethystBlade:
			result = new Rectangle(760, 234, 14, 25);
			if (IsBrokenVersion)
			{
				result = new Rectangle(490, 183, 16, 23);
			}
			break;
		case Weapon.Gacha_ObsidianReaver:
			result = new Rectangle(141, 105, 24, 26);
			if (IsBrokenVersion)
			{
				result = new Rectangle(115, 105, 25, 22);
			}
			break;
		case Weapon.Gacha_SunstoneHammer:
			result = new Rectangle(784, 200, 15, 25);
			if (IsBrokenVersion)
			{
				result = new Rectangle(775, 234, 17, 24);
			}
			break;
		case Weapon.Pincer:
			result = new Rectangle(93, 105, 21, 22);
			if (IsBrokenVersion)
			{
				result = new Rectangle(70, 105, 22, 22);
			}
			break;
		case Weapon.EV_VirgosAxe:
			result = new Rectangle(555, 430, 26, 27);
			if (IsBrokenVersion)
			{
				result = new Rectangle(528, 430, 26, 27);
			}
			break;
		case Weapon.EV_CrystalIceBlade:
			result = new Rectangle(148, 132, 17, 24);
			if (IsBrokenVersion)
			{
				result = new Rectangle(760, 97, 14, 24);
			}
			break;
		case Weapon.Gacha_WindRazor:
			result = new Rectangle(501, 430, 26, 27);
			if (IsBrokenVersion)
			{
				result = new Rectangle(450, 157, 24, 26);
			}
			break;
		case Weapon.Gacha_LegionGreatShield:
			result = new Rectangle(652, 436, 24, 25);
			if (IsBrokenVersion)
			{
				result = new Rectangle(627, 436, 24, 25);
			}
			break;
		case Weapon.Gacha_Thorns:
			result = new Rectangle(474, 430, 26, 26);
			if (IsBrokenVersion)
			{
				result = new Rectangle(587, 390, 22, 27);
			}
			break;
		}
		return result;
	}

	internal static int GetNumberOfBattlesThisWeaponSurvivesFor(Weapon weapon)
	{
		int result = 2;
		switch (weapon)
		{
		case Weapon.BattleAxe:
			result = 9;
			break;
		case Weapon.Hammer:
			result = 13;
			break;
		case Weapon.IronSword:
			result = 5;
			break;
		case Weapon.Mace:
			result = 7;
			break;
		case Weapon.MetalShield:
			result = 9;
			break;
		case Weapon.Scimitar:
			result = 9;
			break;
		case Weapon.ShortBow:
			result = 5;
			break;
		case Weapon.Spear:
			result = 6;
			break;
		case Weapon.SteelSword:
			result = 9;
			break;
		case Weapon.WoodenShield:
			result = 6;
			break;
		case Weapon.LongBow:
			result = 9;
			break;
		case Weapon.Dagger:
			result = 5;
			break;
		case Weapon.Zweihander:
			result = 10;
			break;
		case Weapon.LeafSpear:
			result = 10;
			break;
		case Weapon.Glaive:
			result = 7;
			break;
		case Weapon.Atgeir:
			result = 8;
			break;
		case Weapon.BlackAxe:
			result = 12;
			break;
		case Weapon.Skeggox:
			result = 7;
			break;
		case Weapon.PurpleAxe:
			result = 5;
			break;
		case Weapon.ButterflyAxe:
			result = 10;
			break;
		case Weapon.TornadoAxe:
			result = 11;
			break;
		case Weapon.ArrowSword:
			result = 11;
			break;
		case Weapon.SquareHiltSword:
			result = 7;
			break;
		case Weapon.BlackWhiteSword:
			result = 12;
			break;
		case Weapon.SilverBow:
			result = 11;
			break;
		case Weapon.WoodenBow:
			result = 7;
			break;
		case Weapon.DragonBow:
			result = 10;
			break;
		case Weapon.CrossGoldBow:
			result = 12;
			break;
		case Weapon.RedShield:
			result = 12;
			break;
		case Weapon.FrostShield:
			result = 15;
			break;
		case Weapon.KiteShield:
			result = 14;
			break;
		case Weapon.BlueMace:
			result = 15;
			break;
		case Weapon.Tenderiser:
			result = 10;
			break;
		case Weapon.EV_RainbowSpear:
			result = 10;
			break;
		case Weapon.EV_RubyShield:
			result = 15;
			break;
		case Weapon.EV_BlueSpear:
			result = 10;
			break;
		case Weapon.EV_DarkHammer:
			result = 15;
			break;
		case Weapon.EV_ForkSpear:
			result = 10;
			break;
		case Weapon.EV_GreenHammer:
			result = 25;
			break;
		case Weapon.EV_DinoAxe:
			result = 12;
			break;
		case Weapon.Gacha_GoldenLance:
			result = 12;
			break;
		case Weapon.Gacha_AmethystBlade:
			result = 12;
			break;
		case Weapon.Gacha_ObsidianReaver:
			result = 12;
			break;
		case Weapon.Gacha_SunstoneHammer:
			result = 12;
			break;
		case Weapon.Pincer:
			result = 12;
			break;
		case Weapon.EV_VirgosAxe:
			result = 12;
			break;
		case Weapon.EV_CrystalIceBlade:
			result = 12;
			break;
		case Weapon.Gacha_WindRazor:
			result = 12;
			break;
		case Weapon.Gacha_LegionGreatShield:
			result = 12;
			break;
		case Weapon.Gacha_Thorns:
			result = 12;
			break;
		}
		return result;
	}

	internal static string GetWeaponName(Weapon weapontype)
	{
		string result = "dummy";
		switch (weapontype)
		{
		case Weapon.BattleAxe:
			result = Localization.GetText(2624);
			break;
		case Weapon.Hammer:
			result = Localization.GetText(2625);
			break;
		case Weapon.IronSword:
			result = Localization.GetText(2626);
			break;
		case Weapon.Mace:
			result = Localization.GetText(2627);
			break;
		case Weapon.MetalShield:
			result = Localization.GetText(2628);
			break;
		case Weapon.Scimitar:
			result = Localization.GetText(2629);
			break;
		case Weapon.ShortBow:
			result = Localization.GetText(2630);
			break;
		case Weapon.Spear:
			result = Localization.GetText(2631);
			break;
		case Weapon.SteelSword:
			result = Localization.GetText(2632);
			break;
		case Weapon.WoodenShield:
			result = Localization.GetText(2633);
			break;
		case Weapon.LongBow:
			result = Localization.GetText(2634);
			break;
		case Weapon.Dagger:
			result = Localization.GetText(2635);
			break;
		case Weapon.Zweihander:
			result = Localization.GetText(2636);
			break;
		case Weapon.LeafSpear:
			result = Localization.GetText(2637);
			break;
		case Weapon.Glaive:
			result = Localization.GetText(2638);
			break;
		case Weapon.Atgeir:
			result = Localization.GetText(2639);
			break;
		case Weapon.BlackAxe:
			result = Localization.GetText(2640);
			break;
		case Weapon.Skeggox:
			result = Localization.GetText(2641);
			break;
		case Weapon.PurpleAxe:
			result = Localization.GetText(2642);
			break;
		case Weapon.ButterflyAxe:
			result = Localization.GetText(2643);
			break;
		case Weapon.TornadoAxe:
			result = Localization.GetText(2644);
			break;
		case Weapon.ArrowSword:
			result = Localization.GetText(2645);
			break;
		case Weapon.SquareHiltSword:
			result = Localization.GetText(2646);
			break;
		case Weapon.BlackWhiteSword:
			result = Localization.GetText(2647);
			break;
		case Weapon.SilverBow:
			result = Localization.GetText(2648);
			break;
		case Weapon.WoodenBow:
			result = Localization.GetText(2649);
			break;
		case Weapon.DragonBow:
			result = Localization.GetText(2650);
			break;
		case Weapon.CrossGoldBow:
			result = Localization.GetText(2651);
			break;
		case Weapon.RedShield:
			result = Localization.GetText(2652);
			break;
		case Weapon.FrostShield:
			result = Localization.GetText(2653);
			break;
		case Weapon.KiteShield:
			result = Localization.GetText(2654);
			break;
		case Weapon.BlueMace:
			result = Localization.GetText(2655);
			break;
		case Weapon.Tenderiser:
			result = Localization.GetText(2656);
			break;
		case Weapon.EV_RainbowSpear:
			result = Localization.GetText(2657);
			break;
		case Weapon.EV_RubyShield:
			result = Localization.GetText(2658);
			break;
		case Weapon.EV_BlueSpear:
			result = Localization.GetText(2659);
			break;
		case Weapon.EV_DarkHammer:
			result = Localization.GetText(2660);
			break;
		case Weapon.EV_ForkSpear:
			result = Localization.GetText(2661);
			break;
		case Weapon.EV_GreenHammer:
			result = Localization.GetText(2662);
			break;
		case Weapon.EV_DinoAxe:
			result = Localization.GetText(2663);
			break;
		case Weapon.Gacha_GoldenLance:
			result = Localization.GetText(2664);
			break;
		case Weapon.Gacha_AmethystBlade:
			result = Localization.GetText(2665);
			break;
		case Weapon.Gacha_ObsidianReaver:
			result = Localization.GetText(2666);
			break;
		case Weapon.Gacha_SunstoneHammer:
			result = Localization.GetText(2667);
			break;
		case Weapon.Pincer:
			result = Localization.GetText(2668);
			break;
		case Weapon.EV_VirgosAxe:
			result = Localization.GetText(2669);
			break;
		case Weapon.EV_CrystalIceBlade:
			result = Localization.GetText(2670);
			break;
		case Weapon.Gacha_WindRazor:
			result = Localization.GetText(2671);
			break;
		case Weapon.Gacha_LegionGreatShield:
			result = Localization.GetText(2672);
			break;
		case Weapon.Gacha_Thorns:
			result = Localization.GetText(2673);
			break;
		}
		return result;
	}

	internal static void GetWeaponRepairCost(Weapon weapontype, out int goldCost, out int hacksilverCost)
	{
		goldCost = 100;
		hacksilverCost = 2;
	}

	internal static void GetWeaponSaleCost(Weapon weapontype, out int goldCost)
	{
		goldCost = 50;
	}
}
