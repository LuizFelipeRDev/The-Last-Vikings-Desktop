using SEngine.Localization;
using TinyNiceVikings.HeroInfo.HeroSpecials;

namespace TinyNiceVikings.HeroInfo;

internal class HeroSpecials_Descriptions
{
	internal static string GetHEROSKILLToHeading(HEROSKILL skill)
	{
		string result = "THIS HERO HAS NO SPECIAL ABILITIES";
		switch (skill)
		{
		case HEROSKILL.AutoFireRateOfFire:
			result = Localization.GetText(463);
			break;
		case HEROSKILL.MoreStartingAmmo:
			result = Localization.GetText(464);
			break;
		case HEROSKILL.MoreAmmoCapacity:
			result = Localization.GetText(465);
			break;
		case HEROSKILL.BoatSpeed__TRAIL:
			result = Localization.GetText(466);
			break;
		case HEROSKILL.BoatStartingSpeed:
			result = Localization.GetText(467);
			break;
		case HEROSKILL.VikingRespawn__VIKINGPARTICLES_LB:
			result = Localization.GetText(468);
			break;
		case HEROSKILL.ValkyrieShield__SHIELD_LB:
			result = Localization.GetText(469);
			break;
		case HEROSKILL.WindsOfNjord__TRAIL_LB:
			result = Localization.GetText(470);
			break;
		case HEROSKILL.TeleportToNextCity:
			result = Localization.GetText(471);
			break;
		case HEROSKILL.GodOfWealthbetterGoldLootDrop:
			result = Localization.GetText(472);
			break;
		case HEROSKILL.GodOfWeapons_MoreChanceOfFindingWeapons:
			result = Localization.GetText(473);
			break;
		case HEROSKILL.GodOfArmies_AddPercentageToRecruits_LB:
			result = Localization.GetText(474);
			break;
		case HEROSKILL.GodOfFire_FireSpecialAttack_LB:
			result = Localization.GetText(475);
			break;
		case HEROSKILL.GodOfWater_WaterSpecialAttack_LB:
			result = Localization.GetText(476);
			break;
		case HEROSKILL.BiggerAmmoZone:
			result = Localization.GetText(477);
			break;
		case HEROSKILL.BiggerBoostZone:
			result = Localization.GetText(478);
			break;
		case HEROSKILL.PercentageBoostsAreUpgraded:
			result = Localization.GetText(479);
			break;
		case HEROSKILL.ChanceAmmunitionWontBeSpentWhenFiring:
			result = Localization.GetText(480);
			break;
		case HEROSKILL.PercentageChanceGet10AmmoEveryTimeYouTakeDamage:
			result = Localization.GetText(481);
			break;
		case HEROSKILL.EarnPercentMoreResources_LB:
			result = Localization.GetText(482);
			break;
		case HEROSKILL.PercentageDamageBoostAgainstVehicles__EXPLOSION_ONHIT:
			result = Localization.GetText(483);
			break;
		case HEROSKILL.PercentageBoatDonotStopWhenMissRow__TRAIL:
			result = Localization.GetText(484);
			break;
		case HEROSKILL.AmmunitionCollectionIncreasedByX:
			result = Localization.GetText(485);
			break;
		case HEROSKILL.LightningSpecialAttack_LB:
			result = Localization.GetText(486);
			break;
		case HEROSKILL.PercentChanceOfOneHitKill__EXPLOSION_ONHIT:
			result = Localization.GetText(487);
			break;
		case HEROSKILL.ExtraStatIncreasePerBoatSeat__VIKINGPARTICLES:
			result = Localization.GetText(488);
			break;
		case HEROSKILL.MerchantSUpport_Barry__SWEEP:
			result = Localization.GetText(489);
			break;
		case HEROSKILL.MeteeorStorm_LB:
			result = Localization.GetText(490);
			break;
		case HEROSKILL.FloralBarrage_LB:
			result = Localization.GetText(491);
			break;
		case HEROSKILL.Trident_Wave_LB:
			result = Localization.GetText(492);
			break;
		case HEROSKILL.AxeCrescendo_LB:
			result = Localization.GetText(493);
			break;
		case HEROSKILL.MoonPull_LB:
			result = Localization.GetText(494);
			break;
		case HEROSKILL.CanonStrike_LB:
			result = Localization.GetText(495);
			break;
		case HEROSKILL.RainOfSpiders_LB:
			result = Localization.GetText(496);
			break;
		case HEROSKILL.FireWave_LB:
			result = Localization.GetText(497);
			break;
		case HEROSKILL.Nordicalypse_LB:
			result = Localization.GetText(498);
			break;
		case HEROSKILL.VortextOfShadows_LB:
			result = Localization.GetText(499);
			break;
		case HEROSKILL.CrossOver_LB:
			result = Localization.GetText(500);
			break;
		}
		return result;
	}

	internal static string GetHeroSpecialsDescription(HeroInfoPack heroinfo, Player player, int HeroIndex)
	{
		string text = "";
		for (int i = 0; i < heroinfo.heroskills.Count; i++)
		{
			switch (heroinfo.heroskills[i].heroskill)
			{
			case HEROSKILL.AutoFireRateOfFire:
				text += string.Format(Localization.GetText(501), (int)heroinfo.heroskills[i].GetSkillValue(player.herostatusinfo.herostatuses[HeroIndex].GetAsscensionLevel()));
				break;
			case HEROSKILL.MoreStartingAmmo:
				text += string.Format(Localization.GetText(503), (int)heroinfo.heroskills[i].GetSkillValue(player.herostatusinfo.herostatuses[HeroIndex].GetAsscensionLevel()));
				break;
			case HEROSKILL.MoreAmmoCapacity:
				text += string.Format(Localization.GetText(504), (int)heroinfo.heroskills[i].GetSkillValue(player.herostatusinfo.herostatuses[HeroIndex].GetAsscensionLevel()));
				break;
			case HEROSKILL.BoatSpeed__TRAIL:
				text += string.Format(Localization.GetText(505), (int)heroinfo.heroskills[i].GetSkillValue(player.herostatusinfo.herostatuses[HeroIndex].GetAsscensionLevel()));
				break;
			case HEROSKILL.BoatStartingSpeed:
				text += string.Format(Localization.GetText(507), (int)heroinfo.heroskills[i].GetSkillValue(player.herostatusinfo.herostatuses[HeroIndex].GetAsscensionLevel()));
				break;
			case HEROSKILL.VikingRespawn__VIKINGPARTICLES_LB:
				text += string.Format(Localization.GetText(509), (int)heroinfo.heroskills[i].GetSkillValue(player.herostatusinfo.herostatuses[HeroIndex].GetAsscensionLevel()));
				break;
			case HEROSKILL.ValkyrieShield__SHIELD_LB:
				text += HeroSpecialsLandBattle.GetHeroSpecialsDescriptionLandBattle(heroinfo, player, HeroIndex, HEROSKILL.ValkyrieShield__SHIELD_LB);
				break;
			case HEROSKILL.WindsOfNjord__TRAIL_LB:
				text += HeroSpecialsLandBattle.GetHeroSpecialsDescriptionLandBattle(heroinfo, player, HeroIndex, HEROSKILL.WindsOfNjord__TRAIL_LB);
				break;
			case HEROSKILL.TeleportToNextCity:
				text += string.Format(Localization.GetText(511), (int)heroinfo.heroskills[i].GetSkillValue(player.herostatusinfo.herostatuses[HeroIndex].GetAsscensionLevel()));
				break;
			case HEROSKILL.GodOfWealthbetterGoldLootDrop:
				text += string.Format(Localization.GetText(513), (int)heroinfo.heroskills[i].GetSkillValue(player.herostatusinfo.herostatuses[HeroIndex].GetAsscensionLevel()));
				break;
			case HEROSKILL.GodOfWeapons_MoreChanceOfFindingWeapons:
				text += string.Format(Localization.GetText(515), (int)heroinfo.heroskills[i].GetSkillValue(player.herostatusinfo.herostatuses[HeroIndex].GetAsscensionLevel()));
				break;
			case HEROSKILL.GodOfArmies_AddPercentageToRecruits_LB:
				text += string.Format(Localization.GetText(517), (int)heroinfo.heroskills[i].GetSkillValue(player.herostatusinfo.herostatuses[HeroIndex].GetAsscensionLevel()));
				break;
			case HEROSKILL.GodOfFire_FireSpecialAttack_LB:
				text += HeroSpecialsLandBattle.GetHeroSpecialsDescriptionLandBattle(heroinfo, player, HeroIndex, HEROSKILL.GodOfFire_FireSpecialAttack_LB);
				break;
			case HEROSKILL.GodOfWater_WaterSpecialAttack_LB:
				text += HeroSpecialsLandBattle.GetHeroSpecialsDescriptionLandBattle(heroinfo, player, HeroIndex, HEROSKILL.GodOfWater_WaterSpecialAttack_LB);
				break;
			case HEROSKILL.BiggerAmmoZone:
				text += string.Format(Localization.GetText(519), (int)heroinfo.heroskills[i].GetSkillValue(player.herostatusinfo.herostatuses[HeroIndex].GetAsscensionLevel()));
				break;
			case HEROSKILL.BiggerBoostZone:
				text += string.Format(Localization.GetText(521), (int)heroinfo.heroskills[i].GetSkillValue(player.herostatusinfo.herostatuses[HeroIndex].GetAsscensionLevel()));
				break;
			case HEROSKILL.PercentageBoostsAreUpgraded:
				text += string.Format(Localization.GetText(523), (int)heroinfo.heroskills[i].GetSkillValue(player.herostatusinfo.herostatuses[HeroIndex].GetAsscensionLevel()));
				break;
			case HEROSKILL.ChanceAmmunitionWontBeSpentWhenFiring:
				text += string.Format(Localization.GetText(525), (int)heroinfo.heroskills[i].GetSkillValue(player.herostatusinfo.herostatuses[HeroIndex].GetAsscensionLevel()));
				break;
			case HEROSKILL.PercentageChanceGet10AmmoEveryTimeYouTakeDamage:
				text += string.Format(Localization.GetText(526), (int)heroinfo.heroskills[i].GetSkillValue(player.herostatusinfo.herostatuses[HeroIndex].GetAsscensionLevel()));
				break;
			case HEROSKILL.EarnPercentMoreResources_LB:
				text += string.Format(Localization.GetText(527), (int)heroinfo.heroskills[i].GetSkillValue(player.herostatusinfo.herostatuses[HeroIndex].GetAsscensionLevel()));
				break;
			case HEROSKILL.PercentageDamageBoostAgainstVehicles__EXPLOSION_ONHIT:
				text += Localization.GetText(529);
				break;
			case HEROSKILL.PercentageBoatDonotStopWhenMissRow__TRAIL:
				text += string.Format(Localization.GetText(530), (int)heroinfo.heroskills[i].GetSkillValue(player.herostatusinfo.herostatuses[HeroIndex].GetAsscensionLevel()));
				break;
			case HEROSKILL.AmmunitionCollectionIncreasedByX:
				text += string.Format(Localization.GetText(531), (int)heroinfo.heroskills[i].GetSkillValue(player.herostatusinfo.herostatuses[HeroIndex].GetAsscensionLevel()));
				break;
			case HEROSKILL.LightningSpecialAttack_LB:
				text += Localization.GetText(533);
				break;
			case HEROSKILL.PercentChanceOfOneHitKill__EXPLOSION_ONHIT:
				text += string.Format(Localization.GetText(534), (int)heroinfo.heroskills[i].GetSkillValue(player.herostatusinfo.herostatuses[HeroIndex].GetAsscensionLevel()));
				break;
			case HEROSKILL.ExtraStatIncreasePerBoatSeat__VIKINGPARTICLES:
				text += string.Format(Localization.GetText(535), (int)heroinfo.heroskills[i].GetSkillValue(player.herostatusinfo.herostatuses[HeroIndex].GetAsscensionLevel()));
				break;
			case HEROSKILL.MerchantSUpport_Barry__SWEEP:
				text += string.Format(Localization.GetText(537), (int)heroinfo.heroskills[i].GetSkillValue(player.herostatusinfo.herostatuses[HeroIndex].GetAsscensionLevel()));
				break;
			case HEROSKILL.MeteeorStorm_LB:
				text += HeroSpecialsLandBattle.GetHeroSpecialsDescriptionLandBattle(heroinfo, player, HeroIndex, HEROSKILL.MeteeorStorm_LB);
				break;
			case HEROSKILL.FloralBarrage_LB:
				text += HeroSpecialsLandBattle.GetHeroSpecialsDescriptionLandBattle(heroinfo, player, HeroIndex, HEROSKILL.FloralBarrage_LB);
				break;
			case HEROSKILL.Trident_Wave_LB:
				text += HeroSpecialsLandBattle.GetHeroSpecialsDescriptionLandBattle(heroinfo, player, HeroIndex, HEROSKILL.Trident_Wave_LB);
				break;
			case HEROSKILL.AxeCrescendo_LB:
				text += HeroSpecialsLandBattle.GetHeroSpecialsDescriptionLandBattle(heroinfo, player, HeroIndex, HEROSKILL.AxeCrescendo_LB);
				break;
			case HEROSKILL.MoonPull_LB:
				text += HeroSpecialsLandBattle.GetHeroSpecialsDescriptionLandBattle(heroinfo, player, HeroIndex, HEROSKILL.MoonPull_LB);
				break;
			case HEROSKILL.CanonStrike_LB:
				text += HeroSpecialsLandBattle.GetHeroSpecialsDescriptionLandBattle(heroinfo, player, HeroIndex, HEROSKILL.CanonStrike_LB);
				break;
			case HEROSKILL.RainOfSpiders_LB:
				text += HeroSpecialsLandBattle.GetHeroSpecialsDescriptionLandBattle(heroinfo, player, HeroIndex, HEROSKILL.RainOfSpiders_LB);
				break;
			case HEROSKILL.VortextOfShadows_LB:
				text += HeroSpecialsLandBattle.GetHeroSpecialsDescriptionLandBattle(heroinfo, player, HeroIndex, HEROSKILL.VortextOfShadows_LB);
				break;
			case HEROSKILL.FireWave_LB:
				text += HeroSpecialsLandBattle.GetHeroSpecialsDescriptionLandBattle(heroinfo, player, HeroIndex, HEROSKILL.FireWave_LB);
				break;
			case HEROSKILL.Nordicalypse_LB:
				text += HeroSpecialsLandBattle.GetHeroSpecialsDescriptionLandBattle(heroinfo, player, HeroIndex, HEROSKILL.Nordicalypse_LB);
				break;
			case HEROSKILL.CrossOver_LB:
				text += HeroSpecialsLandBattle.GetHeroSpecialsDescriptionLandBattle(heroinfo, player, HeroIndex, HEROSKILL.CrossOver_LB);
				break;
			case HEROSKILL.MoreManaEarned_LB:
				text += Localization.GetText(539);
				break;
			case HEROSKILL.MoreManaCapacity_LB:
				text += Localization.GetText(540);
				break;
			}
			text += "~";
		}
		if (text == "")
		{
			text = "THIS HERO HAS NO SPECIAL ABILITIES";
		}
		return text;
	}
}
