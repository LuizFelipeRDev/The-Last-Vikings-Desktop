using System.Collections.Generic;
using TinyNiceVikings.Gashapon.BlackHandGachaGenerator;
using TinyNiceVikings.HeroInfo;

namespace TinyNiceVikings.Weapons;

internal class WeaponGachaListt
{
	internal static List<WeaponGachaPair> AllWeaponsInPremiumGacha;

	internal static List<WeaponGachaPair> UltraRareWeaopnsThatCanBeFoundInTheBlackHandGacha;

	internal static List<WeaponGachaPair> VeryRareWeaopnsThatCanBeFoundInTheBlackHandGacha;

	internal static List<WeaponGachaPair> RareWeaopnsThatCanBeFoundInTheBlackHandGacha;

	internal static List<WeaponGachaPair> NormalWeaponThatCanBeFoundInTheBlackHandGacha;

	internal static void CreateWeapons()
	{
		if (AllWeaponsInPremiumGacha == null)
		{
			AllWeaponsInPremiumGacha = new List<WeaponGachaPair>();
			UltraRareWeaopnsThatCanBeFoundInTheBlackHandGacha = new List<WeaponGachaPair>();
			UltraRareWeaopnsThatCanBeFoundInTheBlackHandGacha.Add(new WeaponGachaPair(Weapon.CrossGoldBow, 20));
			UltraRareWeaopnsThatCanBeFoundInTheBlackHandGacha.Add(new WeaponGachaPair(Weapon.FrostShield, 20));
			UltraRareWeaopnsThatCanBeFoundInTheBlackHandGacha.Add(new WeaponGachaPair(Weapon.Gacha_SunstoneHammer, 20));
			UltraRareWeaopnsThatCanBeFoundInTheBlackHandGacha.Add(new WeaponGachaPair(Weapon.EV_GreenHammer, 20));
			UltraRareWeaopnsThatCanBeFoundInTheBlackHandGacha.Add(new WeaponGachaPair(Weapon.EV_ForkSpear, 20));
			UltraRareWeaopnsThatCanBeFoundInTheBlackHandGacha.Add(new WeaponGachaPair(Weapon.Gacha_WindRazor, 20));
			UltraRareWeaopnsThatCanBeFoundInTheBlackHandGacha.Add(new WeaponGachaPair(Weapon.Gacha_ObsidianReaver, 20));
			UltraRareWeaopnsThatCanBeFoundInTheBlackHandGacha.Add(new WeaponGachaPair(Weapon.Gacha_GoldenLance, 20));
			UltraRareWeaopnsThatCanBeFoundInTheBlackHandGacha.Add(new WeaponGachaPair(Weapon.Gacha_AmethystBlade, 20));
			UltraRareWeaopnsThatCanBeFoundInTheBlackHandGacha.Add(new WeaponGachaPair(Weapon.Gacha_Thorns, 20));
			VeryRareWeaopnsThatCanBeFoundInTheBlackHandGacha = new List<WeaponGachaPair>();
			VeryRareWeaopnsThatCanBeFoundInTheBlackHandGacha.Add(new WeaponGachaPair(Weapon.ArrowSword, 20));
			VeryRareWeaopnsThatCanBeFoundInTheBlackHandGacha.Add(new WeaponGachaPair(Weapon.TornadoAxe, 20));
			VeryRareWeaopnsThatCanBeFoundInTheBlackHandGacha.Add(new WeaponGachaPair(Weapon.Scimitar, 20));
			VeryRareWeaopnsThatCanBeFoundInTheBlackHandGacha.Add(new WeaponGachaPair(Weapon.BlueMace, 20));
			VeryRareWeaopnsThatCanBeFoundInTheBlackHandGacha.Add(new WeaponGachaPair(Weapon.SilverBow, 20));
			RareWeaopnsThatCanBeFoundInTheBlackHandGacha = new List<WeaponGachaPair>();
			RareWeaopnsThatCanBeFoundInTheBlackHandGacha.Add(new WeaponGachaPair(Weapon.BattleAxe, 20));
			RareWeaopnsThatCanBeFoundInTheBlackHandGacha.Add(new WeaponGachaPair(Weapon.Atgeir, 20));
			RareWeaopnsThatCanBeFoundInTheBlackHandGacha.Add(new WeaponGachaPair(Weapon.DragonBow, 20));
			NormalWeaponThatCanBeFoundInTheBlackHandGacha = new List<WeaponGachaPair>();
			NormalWeaponThatCanBeFoundInTheBlackHandGacha.Add(new WeaponGachaPair(Weapon.Zweihander, 20));
		}
	}

	internal static Weapon getWeaponForPremiumGacha(RarityDropType ForceThisRarityDropTypeOrBetter, ref RarityDropType raritytype, bool ForceToJustThisRarity = false)
	{
		CreateWeapons();
		Weapon result = Weapon.None;
		switch (ForceThisRarityDropTypeOrBetter)
		{
		case RarityDropType.Normal:
		{
			if (ForceToJustThisRarity)
			{
				result = getNormalweapon();
				raritytype = RarityDropType.Normal;
				break;
			}
			int num3 = Game1.Rnd.Next(0, 100);
			if (num3 <= HeroGachaList.UltraRare)
			{
				result = GetUltraRareWeapon();
				raritytype = RarityDropType.UltraRare;
			}
			else if (num3 <= HeroGachaList.VeryRare)
			{
				result = GetVeryRareWeapon();
				raritytype = RarityDropType.VeryRare;
			}
			else if (num3 <= HeroGachaList.Rare)
			{
				result = GetRareWeapon();
				raritytype = RarityDropType.Rare;
			}
			else
			{
				result = getNormalweapon();
				raritytype = RarityDropType.Normal;
			}
			break;
		}
		case RarityDropType.Rare:
		{
			if (ForceToJustThisRarity)
			{
				result = GetRareWeapon();
				raritytype = RarityDropType.Rare;
				break;
			}
			int num2 = Game1.Rnd.Next(0, HeroGachaList.Rare);
			if (num2 <= HeroGachaList.UltraRare)
			{
				result = GetUltraRareWeapon();
				raritytype = RarityDropType.UltraRare;
			}
			else if (num2 <= HeroGachaList.VeryRare)
			{
				result = GetVeryRareWeapon();
				raritytype = RarityDropType.VeryRare;
			}
			else
			{
				result = GetRareWeapon();
				raritytype = RarityDropType.Rare;
			}
			break;
		}
		case RarityDropType.VeryRare:
		{
			if (ForceToJustThisRarity)
			{
				result = GetVeryRareWeapon();
				raritytype = RarityDropType.VeryRare;
				break;
			}
			int num = Game1.Rnd.Next(0, HeroGachaList.VeryRare);
			if (num <= HeroGachaList.UltraRare)
			{
				result = GetUltraRareWeapon();
				raritytype = RarityDropType.UltraRare;
			}
			else
			{
				result = GetVeryRareWeapon();
				raritytype = RarityDropType.VeryRare;
			}
			break;
		}
		case RarityDropType.UltraRare:
			result = GetUltraRareWeapon();
			raritytype = RarityDropType.UltraRare;
			break;
		}
		return result;
	}

	private static Weapon getNormalweapon()
	{
		int index = Game1.Rnd.Next(0, NormalWeaponThatCanBeFoundInTheBlackHandGacha.Count);
		return NormalWeaponThatCanBeFoundInTheBlackHandGacha[index].weapontype;
	}

	private static Weapon GetRareWeapon()
	{
		int index = Game1.Rnd.Next(0, RareWeaopnsThatCanBeFoundInTheBlackHandGacha.Count);
		return RareWeaopnsThatCanBeFoundInTheBlackHandGacha[index].weapontype;
	}

	private static Weapon GetVeryRareWeapon()
	{
		int index = Game1.Rnd.Next(0, VeryRareWeaopnsThatCanBeFoundInTheBlackHandGacha.Count);
		return VeryRareWeaopnsThatCanBeFoundInTheBlackHandGacha[index].weapontype;
	}

	private static Weapon GetUltraRareWeapon()
	{
		int index = Game1.Rnd.Next(0, UltraRareWeaopnsThatCanBeFoundInTheBlackHandGacha.Count);
		return UltraRareWeaopnsThatCanBeFoundInTheBlackHandGacha[index].weapontype;
	}
}
