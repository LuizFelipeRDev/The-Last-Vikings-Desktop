namespace TinyNiceVikings.Game.EnemyAttacks.EnemyVehicles.VehicleData;

internal class EnemyVehicleHealthData
{
	public static float RetrieveHealth(ENEMY_VEHICLE_TYPE EnemyVehicle)
	{
		int num = 0;
		switch (EnemyVehicle)
		{
		case ENEMY_VEHICLE_TYPE.ENEMY_VEHICLE_DRAGON:
			num = 25;
			break;
		case ENEMY_VEHICLE_TYPE.ENEMY_VEHICLE_DRAGON_RIDER:
			num = 25;
			break;
		case ENEMY_VEHICLE_TYPE.ENEMY_VEHICLE_GRIFFIN:
			num = 10;
			break;
		case ENEMY_VEHICLE_TYPE.ENEMY_VEHICLE_GRIFFIN_RIDER:
			num = 10;
			break;
		case ENEMY_VEHICLE_TYPE.ENEMY_VEHICLE_KRAKEN:
			num = 40;
			break;
		case ENEMY_VEHICLE_TYPE.ENEMY_VEHICLE_KRAKEN_TENTACLE:
			num = 40;
			break;
		case ENEMY_VEHICLE_TYPE.ENEMY_VEHICLE_PURPLE_DRAGON:
			num = 60;
			break;
		case ENEMY_VEHICLE_TYPE.ENEMY_VEHICLE_PURPLE_DRAGON_RIDER:
			num = 60;
			break;
		case ENEMY_VEHICLE_TYPE.ENEMY_VEHICLE_RIDER:
			num = 3;
			break;
		case ENEMY_VEHICLE_TYPE.ENEMY_VEHICLE_UNICORN:
			num = 100;
			break;
		case ENEMY_VEHICLE_TYPE.ENEMY_VEHICLE_WHALE:
			num = 30;
			break;
		case ENEMY_VEHICLE_TYPE.ENEMY_VEHICLE_SERPENT:
			num = 1;
			break;
		case ENEMY_VEHICLE_TYPE.EV_ENEMY_VEHICLE_ICEGRIFFIN:
			num = 1;
			break;
		case ENEMY_VEHICLE_TYPE.EV_ENEMY_VEHICLE_FIREBONEDRAGON:
			num = 1;
			break;
		}
		return num;
	}
}
