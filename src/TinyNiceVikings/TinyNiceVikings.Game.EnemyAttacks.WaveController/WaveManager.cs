using TinyNiceVikings.Events.CurrentEvent;
using TinyNiceVikings.Game.EnemyAttacks.EnemyVehicles;
using TinyNiceVikings.TownMenu.RoutePicker;
using TinyNiceVikings.WorldLayout;

namespace TinyNiceVikings.Game.EnemyAttacks.WaveController;

internal class WaveManager
{
	internal static bool ProjectileFired;

	private WaveComponentManager wavecomponentmanager;

	private ENEMY_VEHICLE_TYPE[] enemyveiclestospawn;

	public WaveManager(Player player, EventHolder eventholder)
	{
		if (RouteSelectionManager.currentlyselectedRoute == Route.WorldBoss)
		{
			wavecomponentmanager = new WaveComponentManager(eventholder, player);
		}
		else
		{
			wavecomponentmanager = new WaveComponentManager(EnemyProjectilesWaveData.getThisWaveData(EnemyProjectilesWaveData.currenttown), player);
		}
	}

	public void UpdateWaveManager(ref ENEMY_VEHICLE_TYPE enemyvehicletospawn, ref EnemyProjectileType enemyprojectiletype, float DeltaTIme, Player player, bool GameIsOver)
	{
		if (EnemyProjectilesWaveData.NewTownSpawned && RouteSelectionManager.currentlyselectedRoute != Route.WorldBoss)
		{
			EnemyProjectilesWaveData.NewTownSpawned = false;
			wavecomponentmanager = new WaveComponentManager(EnemyProjectilesWaveData.getThisWaveData(EnemyProjectilesWaveData.currenttown), player);
		}
		wavecomponentmanager.UpdateWaveComponentManager(ref enemyvehicletospawn, ref enemyprojectiletype, DeltaTIme, GameIsOver, DeltaTIme);
	}
}
