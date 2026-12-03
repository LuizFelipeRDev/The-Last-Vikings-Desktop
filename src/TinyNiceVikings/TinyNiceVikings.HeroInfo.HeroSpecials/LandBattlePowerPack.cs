using System.Collections.Generic;
using TinyNiceVikings.BeachBattle.BattleSimulator;

namespace TinyNiceVikings.HeroInfo.HeroSpecials;

internal class LandBattlePowerPack
{
	public GenericAttackUnit StandAloneAttack_BaseUnitToForStandAloneUse;

	public bool StandAloneAttack_IsMultipliedBUnits;

	public GenericAttackUnit BaseVauesToPermanentlyAddToPlayerArmy;

	public bool BaseVauesToPermanentlyAddToPlayerArmyIsMultipliedByUnits;

	public GenericAttackUnit DebuffValues;

	public bool Debuff_IsMultipliedByEnemyUnits;

	private int XPGenerated;

	public List<AttackChainPair> attack_history_ForDamageOrXPBonus;

	public float AttackPowerBonus;

	private float PrimaryPower;

	public float CostInMana;

	public HeroSkillPrimaryType heroSkillPrimaryType;

	public HeroSkillSecondaryType heroSkillSecondaryType;

	public int HeroLevel;

	public LandBattlePowerPack(float ManaCost, int _HeroLevel)
	{
		HeroLevel = _HeroLevel;
		CostInMana = ManaCost;
		StandAloneAttack_BaseUnitToForStandAloneUse = new GenericAttackUnit();
		BaseVauesToPermanentlyAddToPlayerArmy = new GenericAttackUnit();
		DebuffValues = new GenericAttackUnit();
	}

	public float GetPrimaryStrength()
	{
		return PrimaryPower;
	}

	public float GetmanaCostSpent()
	{
		return CostInMana;
	}

	public void SetUpDebuff(float _Evade, float _Damage, float _Critical, bool IsMultipliedByUnits)
	{
		SetUpBasicPower(_Evade, _Damage, _Critical, IsMultipliedByUnits);
	}

	public void SetUpBasicPower(float _Evade, float _Damage, float _Critical, bool IsMultipliedByUnits)
	{
		StandAloneAttack_BaseUnitToForStandAloneUse.SetUp(_Evade, _Damage, _Critical);
		StandAloneAttack_IsMultipliedBUnits = IsMultipliedByUnits;
		heroSkillSecondaryType = HeroSkillSecondaryType.Attack;
		setHeroSkill(StandAloneAttack_BaseUnitToForStandAloneUse);
	}

	public void SetUpPermanentValueIncrease(float _Evade, float _Damage, float _Critical, bool IsMultipliedByUnits)
	{
		SetUpBasicPower(_Evade, _Damage, _Critical, IsMultipliedByUnits);
	}

	private void setHeroSkill(GenericAttackUnit unit)
	{
		if (unit.AttackDmg > 0f)
		{
			heroSkillPrimaryType = HeroSkillPrimaryType.Attack_Damage;
			PrimaryPower = unit.AttackDmg;
		}
		if (unit.Critical > 0f)
		{
			heroSkillPrimaryType = HeroSkillPrimaryType.Critical;
			PrimaryPower = unit.Critical;
		}
		if (unit.Evade > 0f)
		{
			heroSkillPrimaryType = HeroSkillPrimaryType.Evade;
			PrimaryPower = unit.Evade;
		}
	}
}
