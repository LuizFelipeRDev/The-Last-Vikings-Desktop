namespace TinyNiceVikings.Game.EnemyAttacks.EnemyVehicles;

internal class MeleeAttack_BehaviorComponent
{
	private enum MELEE_ATTACK_STATE
	{
		ATTACK,
		FINISHED
	}

	private EnemyVehicle m_ParentReference;

	private int m_CurrentState;

	private int m_AttackFrame = 5;

	private bool m_Finished;

	public bool FinishedBehavior => m_ParentReference.AnimationFinished;

	public void Initialize(EnemyVehicle parent)
	{
		m_Finished = false;
		m_ParentReference = parent;
		m_CurrentState = 0;
		if (parent.m_EnemyVehicleType == ENEMY_VEHICLE_TYPE.ENEMY_VEHICLE_KRAKEN_TENTACLE)
		{
			ObjectData enemyVehicleData = EnemyVehicleData_Getter.GetEnemyVehicleData(ENEMY_VEHICLE_BODY_TYPE.ENEMY_VEHICLE_KRAKEN_TENTACLE_SWIPE);
			m_ParentReference.LoadVehicle(enemyVehicleData, _PlayOnlyOnce: true);
		}
	}

	public bool UpdateMeleeAttackBehavior(float deltaTime)
	{
		if (m_ParentReference.Frame >= m_AttackFrame)
		{
			return true;
		}
		return false;
	}
}
