using System;
using TinyNiceVikings.BeachBattle.BattleSimulator;
using TinyNiceVikings.Gashapon.BlackHandGachaGenerator;

namespace TinyNiceVikings.Weapons;

internal class WeaponStrength
{
	private float Defense;

	private float AttackDmg;

	private float Critical;

	private float MaxDefense;

	private float MaxAttackDmg;

	private float MaxCritical;

	public RarityDropType rarity;

	public WeaponStrength(float _Defence, float _Damage, float _Critical, float _MaxDefense, float _MaxAttackDmg, float _MaxCritical, RarityDropType _rarity)
	{
		Defense = _Defence;
		AttackDmg = _Damage;
		Critical = _Critical;
		MaxDefense = _MaxDefense;
		MaxAttackDmg = _MaxAttackDmg;
		MaxCritical = _MaxCritical;
		rarity = _rarity;
		if (FlagSettings.UseNewRoundingForAttackUnits)
		{
			Defense = (float)Math.Ceiling(Defense * 10f);
			AttackDmg = (float)Math.Ceiling(AttackDmg * 10f);
			Critical = (float)Math.Round(Critical * 10f);
			MaxDefense = (float)Math.Ceiling(MaxDefense * 10f);
			MaxAttackDmg = (float)Math.Ceiling(MaxAttackDmg * 10f);
			MaxCritical = (float)Math.Ceiling(MaxCritical * 10f);
		}
	}

	public GenericAttackUnit GetWeaponAtLevel(float LevelToGet)
	{
		GenericAttackUnit genericAttackUnit = new GenericAttackUnit();
		genericAttackUnit.SetUp(Defense + (MaxDefense - Defense) / WeaponData.MaxNumberOfLevelsForWeaponUpgrades * LevelToGet, AttackDmg + (MaxAttackDmg - AttackDmg) / WeaponData.MaxNumberOfLevelsForWeaponUpgrades * LevelToGet, Critical + (MaxCritical - Critical) / WeaponData.MaxNumberOfLevelsForWeaponUpgrades * LevelToGet);
		return genericAttackUnit;
	}
}
