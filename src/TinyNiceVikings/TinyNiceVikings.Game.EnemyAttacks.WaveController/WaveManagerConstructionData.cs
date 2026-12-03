using System;
using TinyNiceVikings.Game.EnemyAttacks.EnemyVehicles;
using TinyNiceVikings.TownMenu.World;

namespace TinyNiceVikings.Game.EnemyAttacks.WaveController;

internal class WaveManagerConstructionData
{
	public EnemyProjectileType[] enemyprojectiletypes;

	public int[] ProjectileRandomWeight;

	public bool UseRandomWeightForRandom_NotCyclic_Projectiles;

	public float MinimimSpawnTimeForProjectile;

	public float MaxSpawnTimeForProjectile;

	public ENEMY_VEHICLE_TYPE[] enemyvehicles;

	public int[] EnemyvehicleRandomWeight;

	public float MinSpawnTimeForVehicle;

	public float MaxSpawnTimeForVehicle;

	public int MaxActiveVehicles;

	public int[] VehicleRandomWeight;

	public bool UseVEHICLERandomWeightForRandom_NotCyclic_Projectiles;

	public WaveManagerConstructionData()
	{
	}

	public WaveManagerConstructionData(EnemyProjectileType[] _enemyprojectiletypes, int[] _ProjectileRandomWeight, float _MinimimSpawnTimeForProjectile, float _MaxSpawnTimeForProjectile, bool _UseRandomWeightForRandom_NotCyclic, ENEMY_VEHICLE_TYPE[] _enemyvehicles, float _MinSpawnTimeForVehicle, float _MaxSpawnTimeForVehicle, int _MaxActiveVehicles)
	{
		SetUp(_enemyprojectiletypes, _ProjectileRandomWeight, _MinimimSpawnTimeForProjectile, _MaxSpawnTimeForProjectile, _UseRandomWeightForRandom_NotCyclic, _enemyvehicles, _MinSpawnTimeForVehicle, _MaxSpawnTimeForVehicle, _MaxActiveVehicles);
	}

	public void SetUp(EnemyProjectileType[] _enemyprojectiletypes, int[] _ProjectileRandomWeight, float _MinimimSpawnTimeForProjectile, float _MaxSpawnTimeForProjectile, bool _UseRandomWeightForRandom_NotCyclic, ENEMY_VEHICLE_TYPE[] _enemyvehicles, float _MinSpawnTimeForVehicle, float _MaxSpawnTimeForVehicle, int _MaxActiveVehicles, int[] _enemyvehiclesRandomWeight = null)
	{
		if (_enemyprojectiletypes.Length != _ProjectileRandomWeight.Length)
		{
			throw new Exception("LENGTHS MUST BE THE SAME");
		}
		if (_enemyvehiclesRandomWeight == null)
		{
			_enemyvehiclesRandomWeight = new int[_enemyvehicles.Length];
			for (int i = 0; i < _enemyvehiclesRandomWeight.Length; i++)
			{
				_enemyvehiclesRandomWeight[i] = 100;
			}
		}
		if (_enemyvehiclesRandomWeight.Length != _enemyvehicles.Length)
		{
		}
		enemyprojectiletypes = _enemyprojectiletypes;
		ProjectileRandomWeight = _ProjectileRandomWeight;
		UseRandomWeightForRandom_NotCyclic_Projectiles = _UseRandomWeightForRandom_NotCyclic;
		MinimimSpawnTimeForProjectile = _MinimimSpawnTimeForProjectile;
		MaxSpawnTimeForProjectile = _MaxSpawnTimeForProjectile;
		enemyvehicles = _enemyvehicles;
		MinSpawnTimeForVehicle = _MinSpawnTimeForVehicle;
		MaxSpawnTimeForVehicle = _MaxSpawnTimeForVehicle;
		MaxActiveVehicles = _MaxActiveVehicles;
		EnemyvehicleRandomWeight = _enemyvehiclesRandomWeight;
	}

	public WaveManagerConstructionData(WaveManagerConstructionData wavetocopy)
	{
		enemyprojectiletypes = wavetocopy.enemyprojectiletypes;
		ProjectileRandomWeight = wavetocopy.ProjectileRandomWeight;
		UseRandomWeightForRandom_NotCyclic_Projectiles = wavetocopy.UseRandomWeightForRandom_NotCyclic_Projectiles;
		MinimimSpawnTimeForProjectile = wavetocopy.MinimimSpawnTimeForProjectile;
		MaxSpawnTimeForProjectile = wavetocopy.MaxSpawnTimeForProjectile;
		enemyvehicles = wavetocopy.enemyvehicles;
		MinSpawnTimeForVehicle = wavetocopy.MinSpawnTimeForVehicle;
		MaxSpawnTimeForVehicle = wavetocopy.MaxSpawnTimeForVehicle;
		MaxActiveVehicles = wavetocopy.MaxActiveVehicles;
		VehicleRandomWeight = wavetocopy.VehicleRandomWeight;
	}

	public void ModifyForThisStage()
	{
		MinimimSpawnTimeForProjectile *= WaveWrapManager.SpawnTimeReductionMultipler;
		MaxSpawnTimeForProjectile *= WaveWrapManager.SpawnTimeReductionMultipler;
		MinSpawnTimeForVehicle *= WaveWrapManager.SpawnTimeReductionMultipler;
		MaxSpawnTimeForVehicle *= WaveWrapManager.SpawnTimeReductionMultipler;
		MaxActiveVehicles += (int)Math.Floor((float)WaveWrapManager.CurrentWave / 3f);
	}
}
