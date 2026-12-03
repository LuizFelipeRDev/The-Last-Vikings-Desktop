using TinyNiceVikings.Game.EnemyAttacks;
using TinyNiceVikings.Game.EnemyAttacks.EnemyVehicles;
using TinyNiceVikings.Game.EnemyAttacks.WaveController;

namespace TinyNiceVikings.Events.CurrentEvent;

internal class Event_WaveManagerConstructionData : WaveManagerConstructionData
{
	public float SpawnRateMultiplierMax_IsASmallNumber;

	public float SecondBetweenSpawnRateCycles;

	public float maximumIncrease;

	public float DamageMultiplierMax;

	public float DamageMultiplierIncrement;

	public float DamageMultiplierCycleTime;

	public int ExtraDamagedPerCycle;

	public float WaveBasedMonsterRush_SpawnTimeMultiplierPerWave;

	public float WaveBasedMonsterRush_HealthMultiplierPerWave;

	public float WaveBasedMonsterRush_AdditionalHealthPerWave;

	public int WaveBasedMonsterRush_NumberOfThingsToKillPerWave;

	public int WaveBasedMonsterRush_NumberOfExtraThingsToKillPerWave;

	public bool WaveBasedMonsterRush_VehiclesCountTowardsTotal;

	public bool WaveBasedMonsterRush_ProjectilesCountTowardsTotal;

	public int TotalHealthForBoss;

	public EventType eventtype;

	public Event_WaveManagerConstructionData(EnemyProjectileType[] _enemyprojectiletypes, int[] _ProjectileRandomWeight, float _MinimimSpawnTimeForProjectile, float _MaxSpawnTimeForProjectile, bool _UseRandomWeightForRandom_NotCyclic, ENEMY_VEHICLE_TYPE[] _enemyvehicles, float _MinSpawnTimeForVehicle, float _MaxSpawnTimeForVehicle, int _MaxActiveVehicles, float _SpawnRateMultiplierMax_IsSmallNumber = 0.2f, float _SecondBetweenSpawnRateCycles = 10f, float _maximumIncrease = 0.5f, float _DamageMultiplierMax = 1000f, float _DamageMultiplierIncrement = 10f, float _DamageMultiplierCycleTime = 5f, int _ExtraDamagedPerCycle = 5)
	{
		eventtype = EventType.Survival;
		SpawnRateMultiplierMax_IsASmallNumber = _SpawnRateMultiplierMax_IsSmallNumber;
		SecondBetweenSpawnRateCycles = _SecondBetweenSpawnRateCycles;
		maximumIncrease = _maximumIncrease;
		DamageMultiplierMax = _DamageMultiplierMax;
		DamageMultiplierIncrement = _DamageMultiplierIncrement;
		DamageMultiplierCycleTime = _DamageMultiplierCycleTime;
		ExtraDamagedPerCycle = _ExtraDamagedPerCycle;
		SetUp(_enemyprojectiletypes, _ProjectileRandomWeight, _MinimimSpawnTimeForProjectile, _MaxSpawnTimeForProjectile, _UseRandomWeightForRandom_NotCyclic, _enemyvehicles, _MinSpawnTimeForVehicle, _MaxSpawnTimeForVehicle, _MaxActiveVehicles);
	}

	public Event_WaveManagerConstructionData(EnemyProjectileType[] _enemyprojectiletypes, int[] _ProjectileRandomWeight, float _MinimimSpawnTimeForProjectile, float _MaxSpawnTimeForProjectile, bool _UseRandomWeightForRandom_NotCyclic, ENEMY_VEHICLE_TYPE[] _enemyvehicles, float _MinSpawnTimeForVehicle, float _MaxSpawnTimeForVehicle, int _MaxActiveVehicles, float _WaveBasedMonsterRush_SpawnTimeMultiplierPerWave, float _WaveBasedMonsterRush_HealthMultiplierPerWave, float _WaveBasedMonsterRush_AdditionalHealthPerWave, int _WaveBasedMonsterRush_NumberOfThingsToKillPerWave, int _WaveBasedMonsterRush_NumberOfExtraThingsToKillPerWave, bool _WaveBasedMonsterRush_VehiclesCountTowardsTotal, bool _WaveBasedMonsterRush_ProjectilesCountTowardsTotal, int[] vehicleWeights)
	{
		eventtype = EventType.WaveBasedMonsterRush;
		WaveBasedMonsterRush_SpawnTimeMultiplierPerWave = _WaveBasedMonsterRush_SpawnTimeMultiplierPerWave;
		WaveBasedMonsterRush_HealthMultiplierPerWave = _WaveBasedMonsterRush_HealthMultiplierPerWave;
		WaveBasedMonsterRush_AdditionalHealthPerWave = _WaveBasedMonsterRush_AdditionalHealthPerWave;
		WaveBasedMonsterRush_NumberOfThingsToKillPerWave = _WaveBasedMonsterRush_NumberOfThingsToKillPerWave;
		WaveBasedMonsterRush_NumberOfExtraThingsToKillPerWave = _WaveBasedMonsterRush_NumberOfExtraThingsToKillPerWave;
		WaveBasedMonsterRush_VehiclesCountTowardsTotal = _WaveBasedMonsterRush_VehiclesCountTowardsTotal;
		WaveBasedMonsterRush_ProjectilesCountTowardsTotal = _WaveBasedMonsterRush_ProjectilesCountTowardsTotal;
		SetUp(_enemyprojectiletypes, _ProjectileRandomWeight, _MinimimSpawnTimeForProjectile, _MaxSpawnTimeForProjectile, _UseRandomWeightForRandom_NotCyclic, _enemyvehicles, _MinSpawnTimeForVehicle, _MaxSpawnTimeForVehicle, _MaxActiveVehicles, vehicleWeights);
	}

	internal static int GetHealthForThisBoss(int Level_StartAtZero, int BasicHealth)
	{
		int num = BasicHealth;
		if (Level_StartAtZero > 0)
		{
			num += BasicHealth * 2;
		}
		if (Level_StartAtZero > 1)
		{
			num += BasicHealth * 3;
		}
		if (Level_StartAtZero > 2)
		{
			num += BasicHealth * 4;
		}
		if (Level_StartAtZero > 3)
		{
			num += BasicHealth * 4;
		}
		if (Level_StartAtZero > 5)
		{
			num += BasicHealth * 5;
		}
		if (Level_StartAtZero > 5)
		{
			for (int i = 5; i < Level_StartAtZero; i++)
			{
				num += BasicHealth * 3;
				num += (int)((float)num + 0.25f);
			}
		}
		return num;
	}
}
