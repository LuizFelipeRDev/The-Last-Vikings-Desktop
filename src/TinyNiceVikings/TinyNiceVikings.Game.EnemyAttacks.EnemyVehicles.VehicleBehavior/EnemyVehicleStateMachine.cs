using TinyNiceVikings.Game.GameBoat;

namespace TinyNiceVikings.Game.EnemyAttacks.EnemyVehicles.VehicleBehavior;

internal class EnemyVehicleStateMachine
{
	private EnemyVehicleState currentState;

	private EnemyVehicle m_ParentReference;

	public EnemyVehicleStateMachine(EnemyVehicleState StartState, EnemyVehicle parent, ingame_BoatManager _BoatManager)
	{
		m_ParentReference = parent;
		currentState = StartState;
		currentState.StateOnStart(parent, _BoatManager);
	}

	public void Update(float deltaTime, ingame_BoatManager _BoatManager)
	{
		currentState.StateOnUpdate(deltaTime, _BoatManager);
	}

	public void ChangeState(EnemyVehicleState newState, ingame_BoatManager _BoatManager)
	{
		currentState.StateOnEnd(m_ParentReference);
		newState.StateOnStart(m_ParentReference, _BoatManager);
		currentState = newState;
	}
}
