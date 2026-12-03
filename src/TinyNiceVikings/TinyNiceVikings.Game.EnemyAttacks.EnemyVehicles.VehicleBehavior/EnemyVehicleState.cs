using TinyNiceVikings.Game.EnemyAttacks.EnemyVehicles.VehicleBehavior.NewBehaviors;
using TinyNiceVikings.Game.GameBoat;

namespace TinyNiceVikings.Game.EnemyAttacks.EnemyVehicles.VehicleBehavior;

internal abstract class EnemyVehicleState
{
	public bool m_Finished = false;

	public BehaviorList.BehaviorType m_BehaviorType;

	public bool FinishedBehavior => m_Finished;

	public EnemyVehicleState()
	{
	}

	public abstract void StateOnStart(EnemyVehicle parent, ingame_BoatManager _BoatManager);

	public abstract void StateOnUpdate(float deltaTime, ingame_BoatManager _BoatManager);

	public abstract void StateOnEnd(EnemyVehicle parent);
}
