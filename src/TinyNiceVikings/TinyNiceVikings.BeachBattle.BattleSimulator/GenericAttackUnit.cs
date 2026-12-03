using System;

namespace TinyNiceVikings.BeachBattle.BattleSimulator;

internal class GenericAttackUnit
{
	public float Evade;

	public float AttackDmg;

	public float Critical;

	private int i_Evade;

	private int i_AttackDamage;

	private int i_Critical;

	public void SetUp(float _Evade, float _Damage, float _Critical)
	{
		Evade = _Evade;
		AttackDmg = _Damage;
		Critical = _Critical;
		if (FlagSettings.UseNewRoundingForAttackUnits)
		{
			Evade *= 10f;
			AttackDmg *= 10f;
			Critical *= 10f;
			Evade = (float)Math.Ceiling(Evade);
			AttackDmg = (float)Math.Ceiling(AttackDmg);
			Critical = (float)Math.Ceiling(Critical);
			Evade *= 0.1f;
			AttackDmg *= 0.1f;
			Critical *= 0.1f;
		}
	}

	public float GetTotal()
	{
		return Evade + AttackDmg + Critical;
	}

	internal static void CheckInfiity(GenericAttackUnit attackUnit)
	{
	}

	public void Combine(GenericAttackUnit attackunittocombinewiththisone)
	{
		AttackDmg += attackunittocombinewiththisone.AttackDmg;
		Evade += attackunittocombinewiththisone.Evade;
		Critical += attackunittocombinewiththisone.Critical;
	}
}
