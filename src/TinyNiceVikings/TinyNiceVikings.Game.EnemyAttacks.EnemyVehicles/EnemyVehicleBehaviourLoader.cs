using TinyNiceVikings.Game.EnemyAttacks.EnemyVehicles.VehicleBehavior.NewBehaviors;
using TinyNiceVikings.Game.EnemyAttacks.EnemyVehicles.VehicleBehavior.NewBehaviors.Serpent;

namespace TinyNiceVikings.Game.EnemyAttacks.EnemyVehicles;

internal class EnemyVehicleBehaviourLoader
{
	public static EnemyVehicleBehaviour GetBehavior(ENEMY_VEHICLE_TYPE vehicleType)
	{
		EnemyVehicleBehaviour result = null;
		switch (vehicleType)
		{
		case ENEMY_VEHICLE_TYPE.ENEMY_VEHICLE_DRAGON:
			result = new DragonBehaviour();
			break;
		case ENEMY_VEHICLE_TYPE.ENEMY_VEHICLE_KRAKEN_TENTACLE:
			result = new KrakenTentacleBehaviour();
			break;
		case ENEMY_VEHICLE_TYPE.ENEMY_VEHICLE_GRIFFIN:
			result = new GriffinBehavior();
			break;
		case ENEMY_VEHICLE_TYPE.ENEMY_VEHICLE_PURPLE_DRAGON:
			result = new PurpleDragonBehaviour();
			break;
		case ENEMY_VEHICLE_TYPE.ENEMY_VEHICLE_UNICORN:
			result = new UnicornBehavior();
			break;
		case ENEMY_VEHICLE_TYPE.ENEMY_VEHICLE_GRIFFIN_RIDER:
			result = new GriffinBehavior();
			break;
		case ENEMY_VEHICLE_TYPE.ENEMY_VEHICLE_DRAGON_RIDER:
			result = new DragonBehaviour();
			break;
		case ENEMY_VEHICLE_TYPE.ENEMY_VEHICLE_PURPLE_DRAGON_RIDER:
			result = new PurpleDragonBehaviour();
			break;
		case ENEMY_VEHICLE_TYPE.ENEMY_VEHICLE_WHALE:
			result = new EnemyVehicleWhaleBehaviour();
			break;
		case ENEMY_VEHICLE_TYPE.ENEMY_VEHICLE_RIDER:
			result = new RiderBehaviour();
			break;
		case ENEMY_VEHICLE_TYPE.ENEMY_VEHICLE_SERPENT:
			result = new EnemyVehicleSerpentBehaviour();
			break;
		case ENEMY_VEHICLE_TYPE.ENEMY_VEHICLE_WHALE_ARMOR:
			result = new WhaleArmor();
			break;
		case ENEMY_VEHICLE_TYPE.ENEMY_VEHICLE_EXAMPLE:
			result = new EnemyVehicleExampleBehavior();
			break;
		case ENEMY_VEHICLE_TYPE.EV_ENEMY_VEHICLE_ICEGRIFFIN:
			result = new EV_IceGriffinBehavior();
			break;
		case ENEMY_VEHICLE_TYPE.EV_ENEMY_VEHICLE_FIREBONEDRAGON:
			result = new EV_FireBoneDragonBehaviour();
			break;
		}
		return result;
	}
}
