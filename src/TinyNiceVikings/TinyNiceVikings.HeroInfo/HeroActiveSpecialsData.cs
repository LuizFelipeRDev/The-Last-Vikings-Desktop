using System.Collections.Generic;

namespace TinyNiceVikings.HeroInfo;

internal class HeroActiveSpecialsData
{
	internal static bool AutoFireIsActive = false;

	internal static float AutoFireRateOfFire = 0f;

	internal static int MoreStartingAmmo = 0;

	internal static int MoreAmmoCapacity = 0;

	internal static float BoatSpeed = 0f;

	internal static float BoatStartingSpeed_Boost = 0f;

	internal static int VikingRespawn_ChanceOf = 0;

	internal static int ValkyrieShield_ChanceOf = 0;

	internal static int WindsOfNjord_ChanceOf = 0;

	internal static int TeleportToNextCity_ChanceOf = 0;

	internal static float GodOfWealthbetterGoldLootDrop_Multiplier = 0f;

	internal static int GodOfWeapons_MoreChanceOfFindingWeapons = 0;

	internal static float GodOfArmies_AddPercentageToRecruits = 0f;

	internal static float BiggerAmmoZone_PercentBigger = 0f;

	internal static float BiggerBoostZone_PercentBigger = 0f;

	internal static float PercentageBoostsAreUpgraded = 0f;

	internal static int PercentChanceOfMassiveDamage = 0;

	internal static int AmmunitionCollectionIncreasedByX = 0;

	internal static int PercentChanceAmmunitionWontBeSpentWhenFiring = 0;

	internal static int EarnPercentMoreResources = 0;

	internal static int PercentageChanceGet10AmmoEveryTimeYouTakeDamage = 0;

	internal static float PercentageExtraDamageAgainstVehiclesAndBosses = 0f;

	internal static float ExtraDamagePerSeat = 0f;

	internal static bool DrawAmmoPointerWithSkill = false;

	internal static bool DrawAmmoBarWithSkill = false;

	internal static bool DrawFireButtonWithHeroSkill = false;

	internal static bool DrawBiggerBoostZone = false;

	internal static bool DrawPurpleOnGoldCollection = false;

	internal static bool GotWeaponInGacha = false;

	internal static bool DrawPurpleOnWeaponCollection = false;

	internal static bool DrawPurpleOnRecruitsCollection = false;

	internal static bool GotRecruitsInGacha = false;

	internal static bool DrawPurpleOnResurceCollection = false;

	internal static bool DrawPurpleAmmoCounter = false;

	internal static bool DrawMassiveDmg = false;

	internal static List<int> ActiveSkillIndexes;

	internal static SimpleSpecialData[] CurrentSpecials;

	internal static int heroSpecial_MerchantSUpport_Barry__SWEEP;

	internal static int heroSpecialThorLigthning;

	internal static void SetUpHeroSpecial(HEROTYPE hero, int HeroLevel, Player player)
	{
		ResetStates();
		ActiveSkillIndexes = new List<int>();
		if (CurrentSpecials == null)
		{
			CurrentSpecials = new SimpleSpecialData[40];
			for (int i = 0; i < CurrentSpecials.Length; i++)
			{
				CurrentSpecials[i] = new SimpleSpecialData();
			}
		}
		for (int j = 0; j < CurrentSpecials.Length; j++)
		{
			CurrentSpecials[j].IsActive = false;
		}
		if (hero != HEROTYPE.None)
		{
			HeroInfoPack heroInfo = HeroData.GetHeroInfo(hero);
			for (int k = 0; k < heroInfo.heroskills.Count; k++)
			{
				switch (heroInfo.heroskills[k].heroskill)
				{
				case HEROSKILL.AmmunitionCollectionIncreasedByX:
					AmmunitionCollectionIncreasedByX = (int)heroInfo.heroskills[k].GetSkillValue(HeroLevel);
					DrawAmmoPointerWithSkill = true;
					break;
				case HEROSKILL.AutoFireRateOfFire:
					AutoFireIsActive = true;
					DrawFireButtonWithHeroSkill = true;
					AutoFireRateOfFire = heroInfo.heroskills[k].GetSkillValue(HeroLevel);
					break;
				case HEROSKILL.BiggerAmmoZone:
					DrawAmmoBarWithSkill = true;
					BiggerAmmoZone_PercentBigger = heroInfo.heroskills[k].GetSkillValue(HeroLevel);
					break;
				case HEROSKILL.BiggerBoostZone:
					BiggerBoostZone_PercentBigger = heroInfo.heroskills[k].GetSkillValue(HeroLevel);
					DrawBiggerBoostZone = true;
					break;
				case HEROSKILL.BoatSpeed__TRAIL:
					BoatSpeed = heroInfo.heroskills[k].GetSkillValue(HeroLevel);
					break;
				case HEROSKILL.BoatStartingSpeed:
					BoatStartingSpeed_Boost = heroInfo.heroskills[k].GetSkillValue(HeroLevel);
					break;
				case HEROSKILL.ChanceAmmunitionWontBeSpentWhenFiring:
					PercentChanceAmmunitionWontBeSpentWhenFiring = (int)heroInfo.heroskills[k].GetSkillValue(HeroLevel);
					break;
				case HEROSKILL.EarnPercentMoreResources_LB:
					EarnPercentMoreResources = (int)heroInfo.heroskills[k].GetSkillValue(HeroLevel);
					DrawPurpleOnResurceCollection = true;
					break;
				case HEROSKILL.GodOfArmies_AddPercentageToRecruits_LB:
					GodOfArmies_AddPercentageToRecruits = (int)heroInfo.heroskills[k].GetSkillValue(HeroLevel);
					DrawPurpleOnRecruitsCollection = true;
					break;
				case HEROSKILL.GodOfWealthbetterGoldLootDrop:
					GodOfWealthbetterGoldLootDrop_Multiplier = heroInfo.heroskills[k].GetSkillValue(HeroLevel);
					DrawPurpleOnGoldCollection = true;
					break;
				case HEROSKILL.GodOfWeapons_MoreChanceOfFindingWeapons:
					GodOfWeapons_MoreChanceOfFindingWeapons = (int)heroInfo.heroskills[k].GetSkillValue(HeroLevel);
					DrawPurpleOnWeaponCollection = true;
					break;
				case HEROSKILL.MoreAmmoCapacity:
					MoreAmmoCapacity = (int)heroInfo.heroskills[k].GetSkillValue(HeroLevel);
					DrawPurpleAmmoCounter = true;
					break;
				case HEROSKILL.MoreStartingAmmo:
					MoreStartingAmmo = (int)heroInfo.heroskills[k].GetSkillValue(HeroLevel);
					break;
				case HEROSKILL.PercentageBoostsAreUpgraded:
					PercentageBoostsAreUpgraded = (int)heroInfo.heroskills[k].GetSkillValue(HeroLevel);
					break;
				case HEROSKILL.PercentageChanceGet10AmmoEveryTimeYouTakeDamage:
					PercentageChanceGet10AmmoEveryTimeYouTakeDamage = (int)heroInfo.heroskills[k].GetSkillValue(HeroLevel);
					break;
				case HEROSKILL.PercentageDamageBoostAgainstVehicles__EXPLOSION_ONHIT:
				{
					float num = (int)heroInfo.heroskills[k].GetSkillValue(HeroLevel);
					num *= 0.01f;
					if (PercentageExtraDamageAgainstVehiclesAndBosses == 0f)
					{
						PercentageExtraDamageAgainstVehiclesAndBosses = 1f;
					}
					PercentageExtraDamageAgainstVehiclesAndBosses += num;
					break;
				}
				case HEROSKILL.ExtraStatIncreasePerBoatSeat__VIKINGPARTICLES:
					ExtraDamagePerSeat = (int)(heroInfo.heroskills[k].GetSkillValue(HeroLevel) * 50f);
					ExtraDamagePerSeat *= player.boatdatamanager.GetMostRecentlySelectedBoatData().SeatsBuilt;
					break;
				case HEROSKILL.LightningSpecialAttack_LB:
					heroSpecialThorLigthning = (int)heroInfo.heroskills[k].GetSkillValue(HeroLevel);
					break;
				case HEROSKILL.PercentChanceOfOneHitKill__EXPLOSION_ONHIT:
					PercentChanceOfMassiveDamage = (int)heroInfo.heroskills[k].GetSkillValue(HeroLevel);
					break;
				case HEROSKILL.TeleportToNextCity:
					TeleportToNextCity_ChanceOf = (int)heroInfo.heroskills[k].GetSkillValue(HeroLevel);
					break;
				case HEROSKILL.VikingRespawn__VIKINGPARTICLES_LB:
					VikingRespawn_ChanceOf = (int)heroInfo.heroskills[k].GetSkillValue(HeroLevel);
					break;
				case HEROSKILL.MerchantSUpport_Barry__SWEEP:
					heroSpecial_MerchantSUpport_Barry__SWEEP = (int)heroInfo.heroskills[k].GetSkillValue(HeroLevel);
					break;
				}
			}
		}
		for (int l = 0; l < ActiveSkillIndexes.Count; l++)
		{
			CurrentSpecials[ActiveSkillIndexes[l]].IsActive = true;
		}
	}

	internal static void ResetStates()
	{
		heroSpecial_MerchantSUpport_Barry__SWEEP = 0;
		AutoFireIsActive = false;
		AutoFireRateOfFire = 0f;
		MoreStartingAmmo = 0;
		MoreAmmoCapacity = 0;
		BoatSpeed = 0f;
		BoatStartingSpeed_Boost = 0f;
		VikingRespawn_ChanceOf = 0;
		ValkyrieShield_ChanceOf = 0;
		WindsOfNjord_ChanceOf = 0;
		TeleportToNextCity_ChanceOf = 0;
		GodOfWealthbetterGoldLootDrop_Multiplier = 0f;
		GodOfWeapons_MoreChanceOfFindingWeapons = 0;
		GodOfArmies_AddPercentageToRecruits = 0f;
		BiggerAmmoZone_PercentBigger = 0f;
		BiggerBoostZone_PercentBigger = 0f;
		PercentageBoostsAreUpgraded = 0f;
		PercentChanceOfMassiveDamage = 0;
		AmmunitionCollectionIncreasedByX = 0;
		PercentChanceAmmunitionWontBeSpentWhenFiring = 0;
		EarnPercentMoreResources = 0;
		PercentageChanceGet10AmmoEveryTimeYouTakeDamage = 0;
		PercentageExtraDamageAgainstVehiclesAndBosses = 0f;
		ExtraDamagePerSeat = 0f;
		heroSpecialThorLigthning = 0;
		DrawAmmoPointerWithSkill = false;
		DrawAmmoBarWithSkill = false;
		DrawFireButtonWithHeroSkill = false;
		DrawBiggerBoostZone = false;
		DrawPurpleOnGoldCollection = false;
		GotWeaponInGacha = false;
		DrawPurpleOnWeaponCollection = false;
		DrawPurpleOnResurceCollection = false;
		DrawPurpleAmmoCounter = false;
		DrawPurpleOnRecruitsCollection = false;
		GotRecruitsInGacha = false;
		DrawMassiveDmg = false;
	}
}
