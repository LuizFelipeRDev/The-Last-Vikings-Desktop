using Microsoft.Xna.Framework;
using SEngine.Localization;

namespace TinyNiceVikings.HeroInfo.HeroSpecials;

internal class HeroSpecialsLandBattle
{
	internal static Rectangle GlowyButtonSurround = new Rectangle(240, 356, 54, 54);

	internal static Rectangle ButtonSurround = new Rectangle(295, 356, 46, 46);

	internal static Rectangle ButtonFrame = default(Rectangle);

	internal static string GetHeroSkillPrimaryTypeToString(HeroSkillPrimaryType type, ref Rectangle DrawRect)
	{
		string result = "";
		switch (type)
		{
		case HeroSkillPrimaryType.Critical:
			result = Localization.GetText(345);
			DrawRect = new Rectangle(322, 410, 17, 16);
			break;
		case HeroSkillPrimaryType.Attack_Damage:
			result = Localization.GetText(719);
			DrawRect = new Rectangle(286, 410, 17, 16);
			break;
		case HeroSkillPrimaryType.Evade:
			result = Localization.GetText(429);
			DrawRect = new Rectangle(304, 410, 17, 16);
			break;
		case HeroSkillPrimaryType.SpeedUpBar:
			result = Localization.GetText(720);
			DrawRect = new Rectangle(268, 410, 17, 16);
			break;
		}
		return result;
	}

	internal static Rectangle GetHeroSkillPrimaryTypeToRecatangle(HeroSkillPrimaryType type, bool IsOn)
	{
		Rectangle result = new Rectangle(0, 0, 0, 0);
		switch (type)
		{
		case HeroSkillPrimaryType.Critical:
			result = new Rectangle(322, 410, 17, 16);
			if (!IsOn)
			{
				result.X = 291;
				result.Y = 339;
			}
			break;
		case HeroSkillPrimaryType.Attack_Damage:
			result = new Rectangle(286, 410, 17, 16);
			if (!IsOn)
			{
				result.X = 255;
				result.Y = 339;
			}
			break;
		case HeroSkillPrimaryType.Evade:
			result = new Rectangle(304, 410, 17, 16);
			if (!IsOn)
			{
				result.X = 291;
				result.Y = 339;
			}
			break;
		}
		return result;
	}

	internal static string GetHeroSkillSecondaryTypeToSTring(HeroSkillSecondaryType type)
	{
		string result = "";
		switch (type)
		{
		case HeroSkillSecondaryType.Attack:
			result = "STRIKE";
			break;
		case HeroSkillSecondaryType.Debuff:
			result = "ENEMY DOWN";
			break;
		case HeroSkillSecondaryType.PowerUp:
			result = "POWER UP";
			break;
		}
		return result;
	}

	internal static string GetHeroSpecialsDescriptionLandBattle(HeroInfoPack heroinfo, Player player, int HeroIndex, HEROSKILL heroskill)
	{
		LandBattlePowerPack landBattleAttackPower = GetLandBattleAttackPower(heroskill, player.herostatusinfo.herostatuses[HeroIndex].GetAsscensionLevel());
		Rectangle DrawRect = new Rectangle(0, 0, 1, 1);
		string text = HeroSpecials_Descriptions.GetHEROSKILLToHeading(heroskill) + Localization.GetText(724);
		text += GetHeroSkillPrimaryTypeToString(landBattleAttackPower.heroSkillPrimaryType, ref DrawRect);
		text = text + Localization.GetText(725) + (int)landBattleAttackPower.CostInMana;
		return text + Localization.GetText(726) + (int)(landBattleAttackPower.GetPrimaryStrength() * 10f);
	}

	internal static bool IsThisHeroSkillALandBattleSkill(HEROSKILL heroskill)
	{
		bool result = false;
		switch (heroskill)
		{
		case HEROSKILL.VikingRespawn__VIKINGPARTICLES_LB:
			result = true;
			break;
		case HEROSKILL.ValkyrieShield__SHIELD_LB:
			result = true;
			break;
		case HEROSKILL.WindsOfNjord__TRAIL_LB:
			result = true;
			break;
		case HEROSKILL.GodOfArmies_AddPercentageToRecruits_LB:
			result = true;
			break;
		case HEROSKILL.GodOfFire_FireSpecialAttack_LB:
			result = true;
			break;
		case HEROSKILL.GodOfWater_WaterSpecialAttack_LB:
			result = true;
			break;
		case HEROSKILL.EarnPercentMoreResources_LB:
			result = true;
			break;
		case HEROSKILL.LightningSpecialAttack_LB:
			result = true;
			break;
		case HEROSKILL.MeteeorStorm_LB:
			result = true;
			break;
		case HEROSKILL.FloralBarrage_LB:
			result = true;
			break;
		case HEROSKILL.Trident_Wave_LB:
			result = true;
			break;
		case HEROSKILL.AxeCrescendo_LB:
			result = true;
			break;
		case HEROSKILL.MoonPull_LB:
			result = true;
			break;
		case HEROSKILL.CanonStrike_LB:
			result = true;
			break;
		case HEROSKILL.RainOfSpiders_LB:
			result = true;
			break;
		case HEROSKILL.VortextOfShadows_LB:
			result = true;
			break;
		case HEROSKILL.FireWave_LB:
			result = true;
			break;
		case HEROSKILL.Nordicalypse_LB:
			result = true;
			break;
		case HEROSKILL.CrossOver_LB:
			result = true;
			break;
		case HEROSKILL.MoreManaEarned_LB:
			result = true;
			break;
		case HEROSKILL.MoreManaCapacity_LB:
			result = true;
			break;
		}
		return result;
	}

	internal static bool IsThisHeroSkillPassiveLandBattle(HEROSKILL heroskill)
	{
		bool result = false;
		switch (heroskill)
		{
		case HEROSKILL.GodOfWealthbetterGoldLootDrop:
			result = true;
			break;
		case HEROSKILL.GodOfArmies_AddPercentageToRecruits_LB:
			result = true;
			break;
		case HEROSKILL.EarnPercentMoreResources_LB:
			result = true;
			break;
		case HEROSKILL.MoreManaEarned_LB:
			result = true;
			break;
		case HEROSKILL.MoreManaCapacity_LB:
			result = true;
			break;
		}
		return result;
	}

	internal static Rectangle GetSpecialDrawRect(HEROSKILL heroskill)
	{
		Rectangle result = new Rectangle(345, 339, 36, 36);
		switch (heroskill)
		{
		case HEROSKILL.VikingRespawn__VIKINGPARTICLES_LB:
			result = new Rectangle(419, 339, 36, 36);
			break;
		case HEROSKILL.ValkyrieShield__SHIELD_LB:
			result = new Rectangle(456, 339, 36, 36);
			break;
		case HEROSKILL.WindsOfNjord__TRAIL_LB:
			result = new Rectangle(382, 413, 36, 36);
			break;
		case HEROSKILL.GodOfFire_FireSpecialAttack_LB:
			result = new Rectangle(419, 413, 36, 36);
			break;
		case HEROSKILL.GodOfWater_WaterSpecialAttack_LB:
			result = new Rectangle(604, 339, 36, 36);
			break;
		case HEROSKILL.LightningSpecialAttack_LB:
			result = new Rectangle(530, 339, 36, 36);
			break;
		case HEROSKILL.MeteeorStorm_LB:
			result = new Rectangle(345, 376, 36, 36);
			break;
		case HEROSKILL.FloralBarrage_LB:
			result = new Rectangle(530, 376, 36, 36);
			break;
		case HEROSKILL.Trident_Wave_LB:
			result = new Rectangle(382, 376, 36, 36);
			break;
		case HEROSKILL.AxeCrescendo_LB:
			result = new Rectangle(493, 339, 36, 36);
			break;
		case HEROSKILL.MoonPull_LB:
			result = new Rectangle(456, 376, 36, 36);
			break;
		case HEROSKILL.CanonStrike_LB:
			result = new Rectangle(419, 376, 36, 36);
			break;
		case HEROSKILL.RainOfSpiders_LB:
			result = new Rectangle(493, 376, 36, 36);
			break;
		case HEROSKILL.VortextOfShadows_LB:
			result = new Rectangle(567, 376, 36, 36);
			break;
		case HEROSKILL.FireWave_LB:
			result = new Rectangle(604, 376, 36, 36);
			break;
		case HEROSKILL.Nordicalypse_LB:
			result = new Rectangle(641, 339, 36, 36);
			break;
		case HEROSKILL.CrossOver_LB:
			result = new Rectangle(641, 376, 36, 36);
			break;
		case HEROSKILL.MoreManaEarned_LB:
			result = new Rectangle(345, 413, 36, 36);
			break;
		}
		return result;
	}

	internal static LandBattlePowerPack GetLandBattleAttackPower(HEROSKILL heroskill, int _herolevel)
	{
		float num = _herolevel;
		num *= 2f;
		float num2 = GetCostForSpecial(heroskill);
		LandBattlePowerPack landBattlePowerPack = new LandBattlePowerPack(num2, _herolevel);
		num2 *= 1f;
		float num3 = 2f;
		switch (heroskill)
		{
		case HEROSKILL.GodOfFire_FireSpecialAttack_LB:
			landBattlePowerPack.SetUpBasicPower(0f, 0f, num2 * 0.8f + num2 * 0.2f * (float)_herolevel, IsMultipliedByUnits: true);
			break;
		case HEROSKILL.GodOfWater_WaterSpecialAttack_LB:
			landBattlePowerPack.SetUpPermanentValueIncrease(0f, 0f, num2 * 0.3f * num3 + num2 * 0.2f * (float)_herolevel * num3, IsMultipliedByUnits: true);
			break;
		case HEROSKILL.MeteeorStorm_LB:
			landBattlePowerPack.SetUpBasicPower(0f, 0f, num2 * 0.5f + num2 * 0.4f * (float)_herolevel, IsMultipliedByUnits: true);
			break;
		case HEROSKILL.FireWave_LB:
			landBattlePowerPack.SetUpDebuff(0f, 0f, num2 * 0.8f + num2 * 0.2f * (float)_herolevel, IsMultipliedByUnits: true);
			break;
		case HEROSKILL.VortextOfShadows_LB:
			landBattlePowerPack.SetUpPermanentValueIncrease(0f, 0f, num2 * 0.1f * num3 + num2 * 0.3f * num3 * (float)_herolevel, IsMultipliedByUnits: true);
			break;
		case HEROSKILL.Trident_Wave_LB:
			landBattlePowerPack.SetUpBasicPower(num2 * 0.8f + num2 * 0.2f * (float)_herolevel, 0f, 0f, IsMultipliedByUnits: true);
			break;
		case HEROSKILL.ValkyrieShield__SHIELD_LB:
			landBattlePowerPack.SetUpDebuff(num2 * 0.8f + num2 * 0.2f * (float)_herolevel, 0f, 0f, IsMultipliedByUnits: true);
			break;
		case HEROSKILL.WindsOfNjord__TRAIL_LB:
			landBattlePowerPack.SetUpPermanentValueIncrease(num3 * num2 * 0.3f + num3 * num2 * 0.2f * (float)_herolevel, 0f, 0f, IsMultipliedByUnits: true);
			break;
		case HEROSKILL.FloralBarrage_LB:
			landBattlePowerPack.SetUpDebuff(num2 * 0.15f * num3 + num2 * 0.35f * (float)_herolevel * num3, 0f, 0f, IsMultipliedByUnits: true);
			break;
		case HEROSKILL.RainOfSpiders_LB:
			landBattlePowerPack.SetUpBasicPower(num2 * 0.6f + num2 * 0.3f * (float)_herolevel, 0f, 0f, IsMultipliedByUnits: true);
			break;
		case HEROSKILL.AxeCrescendo_LB:
			landBattlePowerPack.SetUpPermanentValueIncrease(0f, num3 * num2 * 0.2f + num2 * 0.3f * (float)_herolevel * num3, 0f, IsMultipliedByUnits: false);
			break;
		case HEROSKILL.CanonStrike_LB:
			landBattlePowerPack.SetUpBasicPower(0f, num2 * 0.8f + num2 * 0.2f * (float)_herolevel, 0f, IsMultipliedByUnits: true);
			break;
		case HEROSKILL.MoonPull_LB:
			landBattlePowerPack.SetUpBasicPower(0f, num2 * 0.4f + num2 * 0.5f * (float)_herolevel, 0f, IsMultipliedByUnits: true);
			break;
		case HEROSKILL.Nordicalypse_LB:
			landBattlePowerPack.SetUpDebuff(0f, num3 * num2 * 0.2f + num2 * 0.3f * (float)_herolevel * num3, 0f, IsMultipliedByUnits: true);
			break;
		case HEROSKILL.CrossOver_LB:
			landBattlePowerPack.SetUpDebuff(0f, num3 * num2 * 0.1f + num2 * 0.4f * (float)_herolevel * num3, 0f, IsMultipliedByUnits: false);
			break;
		}
		return landBattlePowerPack;
	}

	internal static int GetCostForSpecial(HEROSKILL heroskill)
	{
		int result = 100;
		switch (heroskill)
		{
		case HEROSKILL.ValkyrieShield__SHIELD_LB:
			result = 50;
			break;
		case HEROSKILL.WindsOfNjord__TRAIL_LB:
			result = 30;
			break;
		case HEROSKILL.GodOfFire_FireSpecialAttack_LB:
			result = 40;
			break;
		case HEROSKILL.GodOfWater_WaterSpecialAttack_LB:
			result = 60;
			break;
		case HEROSKILL.EarnPercentMoreResources_LB:
			result = 50;
			break;
		case HEROSKILL.LightningSpecialAttack_LB:
			result = 33;
			break;
		case HEROSKILL.MeteeorStorm_LB:
			result = 60;
			break;
		case HEROSKILL.FloralBarrage_LB:
			result = 50;
			break;
		case HEROSKILL.Trident_Wave_LB:
			result = 30;
			break;
		case HEROSKILL.AxeCrescendo_LB:
			result = 40;
			break;
		case HEROSKILL.MoonPull_LB:
			result = 60;
			break;
		case HEROSKILL.CanonStrike_LB:
			result = 30;
			break;
		case HEROSKILL.RainOfSpiders_LB:
			result = 50;
			break;
		case HEROSKILL.VortextOfShadows_LB:
			result = 60;
			break;
		case HEROSKILL.FireWave_LB:
			result = 40;
			break;
		case HEROSKILL.Nordicalypse_LB:
			result = 40;
			break;
		case HEROSKILL.CrossOver_LB:
			result = 33;
			break;
		}
		return result;
	}
}
