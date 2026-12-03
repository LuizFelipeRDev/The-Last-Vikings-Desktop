using TinyNiceVikings.Events.CurrentEvent;
using TinyNiceVikings.Game.EnemyAttacks.EnemyVehicles;
using TinyNiceVikings.Game.EventStuff;
using TinyNiceVikings.TownMenu.RoutePicker;

namespace TinyNiceVikings.Game.EnemyAttacks.WaveController;

internal class WaveComponentManager
{
	private TimedSpawnManager timedspawnmanagerForProjectiles;

	private bool BlockAllSpawns;

	private int TotalCntForRandomProjectile;

	private int ProjectileCounter;

	private int ProjectilesSpwanedCounter;

	private WaveManagerConstructionData waveconstructiondata;

	private EventMultiplierHandler eventmultipliers;

	private bool VehiclesSpawning;

	private TimedSpawnManager timedspawnmanagerForvehicles;

	public WaveComponentManager(WaveManagerConstructionData _waveconstructiondata, Player player)
	{
		waveconstructiondata = _waveconstructiondata;
		if (player.stats.TotalRaidsAttempted == 0)
		{
			BlockAllSpawns = true;
		}
		SetUp();
	}

	public WaveComponentManager(EventHolder eventholder, Player player)
	{
		waveconstructiondata = eventholder.MonsterRush;
		eventmultipliers = new EventMultiplierHandler(eventholder);
		SetUp();
	}

	private void SetUp()
	{
		TotalCntForRandomProjectile = 0;
		for (int i = 0; i < waveconstructiondata.ProjectileRandomWeight.Length; i++)
		{
			TotalCntForRandomProjectile += waveconstructiondata.ProjectileRandomWeight[i];
		}
		timedspawnmanagerForProjectiles = new TimedSpawnManager(waveconstructiondata.MinimimSpawnTimeForProjectile, waveconstructiondata.MaxSpawnTimeForProjectile);
		VehiclesSpawning = false;
		if (waveconstructiondata.enemyvehicles.Length != 0)
		{
			VehiclesSpawning = true;
			timedspawnmanagerForvehicles = new TimedSpawnManager(waveconstructiondata.MinSpawnTimeForVehicle, waveconstructiondata.MaxSpawnTimeForVehicle);
		}
	}

	public void UpdateWaveComponentManager(ref ENEMY_VEHICLE_TYPE enemyvehicletospawn, ref EnemyProjectileType enemyprojectiletype, float DeltaTIme, bool GameIsOver, float DeltaTime)
	{
		if (BlockAllSpawns)
		{
			return;
		}
		if (RouteSelectionManager.currentlyselectedRoute == Route.WorldBoss)
		{
			eventmultipliers.UpdateEventMultiplierHandler(DeltaTime);
		}
		if (timedspawnmanagerForProjectiles.UpdateSpawnManger(GameIsOver, DeltaTIme))
		{
			if (waveconstructiondata.UseRandomWeightForRandom_NotCyclic_Projectiles)
			{
				int num = Game1.Rnd.Next(0, TotalCntForRandomProjectile);
				for (int i = 0; i < waveconstructiondata.ProjectileRandomWeight.Length; i++)
				{
					if (enemyprojectiletype == EnemyProjectileType.None)
					{
						num -= waveconstructiondata.ProjectileRandomWeight[i];
						if (num <= 0)
						{
							enemyprojectiletype = waveconstructiondata.enemyprojectiletypes[i];
						}
					}
				}
			}
			else
			{
				enemyprojectiletype = waveconstructiondata.enemyprojectiletypes[ProjectileCounter];
				ProjectilesSpwanedCounter--;
				if (ProjectilesSpwanedCounter <= 0)
				{
					ProjectileCounter++;
					if (ProjectileCounter > waveconstructiondata.ProjectileRandomWeight.Length)
					{
						ProjectileCounter = 0;
					}
					ProjectilesSpwanedCounter = waveconstructiondata.ProjectileRandomWeight[0];
				}
			}
		}
		if (VehiclesSpawning)
		{
			bool flag = false;
			if (EnemyVehicleManager.m_CurrentContainerIndex < waveconstructiondata.MaxActiveVehicles)
			{
				flag = true;
			}
			bool flag2 = false;
			if (flag)
			{
				flag2 = timedspawnmanagerForvehicles.UpdateSpawnManger(GameIsOver, DeltaTIme);
			}
			if (flag2)
			{
				int num2 = Game1.Rnd.Next(0, waveconstructiondata.enemyvehicles.Length);
				enemyvehicletospawn = waveconstructiondata.enemyvehicles[num2];
			}
		}
	}
}
