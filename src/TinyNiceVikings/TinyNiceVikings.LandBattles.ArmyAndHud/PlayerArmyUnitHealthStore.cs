using TinyNiceVikings.BeachBattle.BattleSimulator;

namespace TinyNiceVikings.LandBattles.ArmyAndHud;

internal class PlayerArmyUnitHealthStore
{
	public GenericAttackUnit HealthRemaining;

	private bool Active;

	public PlayerArmyUnitHealthStore(GenericAttackUnit genericattackunit_Tomerge)
	{
		HealthRemaining = new GenericAttackUnit();
		HealthRemaining.Combine(genericattackunit_Tomerge);
	}
}
