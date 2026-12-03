using TinyNiceVikings.Game.EnemyAttacks.EnemyVehicles.VehicleBehavior.NewBehaviors.Serpent;
using TinyNiceVikings.Game.EnemyAttacks.EnemyVehicles.VehicleData;

namespace TinyNiceVikings.Game.EnemyAttacks.EnemyVehicles.VehicleBehavior.NewBehaviors;

internal class EnemyVehicleBalanceData
{
	public static void SetBalanceData(ENEMY_VEHICLE_TYPE vehicleType, ref EnemyVehicleBehaviorBase enemyVehicleBody)
	{
		switch (vehicleType)
		{
		case ENEMY_VEHICLE_TYPE.ENEMY_VEHICLE_WHALE:
		{
			EnemyVehicleWhaleBehaviour enemyVehicleWhaleBehaviour = enemyVehicleBody as EnemyVehicleWhaleBehaviour;
			enemyVehicleWhaleBehaviour.m_ParentReference.m_Health = EnemyVehicleHealthData.RetrieveHealth(ENEMY_VEHICLE_TYPE.ENEMY_VEHICLE_WHALE);
			enemyVehicleWhaleBehaviour.m_ParentReference.SetHelth(ref enemyVehicleWhaleBehaviour.m_ParentReference.m_Health);
			break;
		}
		case ENEMY_VEHICLE_TYPE.ENEMY_VEHICLE_SERPENT:
		{
			EnemyVehicleSerpentBehaviour enemyVehicleSerpentBehaviour = enemyVehicleBody as EnemyVehicleSerpentBehaviour;
			enemyVehicleSerpentBehaviour.m_TargetIndex = -1;
			enemyVehicleSerpentBehaviour.m_ParentReference.m_Health = EnemyVehicleHealthData.RetrieveHealth(ENEMY_VEHICLE_TYPE.ENEMY_VEHICLE_SERPENT);
			enemyVehicleSerpentBehaviour.m_ParentReference.SetHelth(ref enemyVehicleSerpentBehaviour.m_ParentReference.m_Health);
			break;
		}
		}
	}
}
