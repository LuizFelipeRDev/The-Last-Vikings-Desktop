using System;
using TinyNiceVikings.Events.CurrentEvent;
using TinyNiceVikings.TownMenu.World;

namespace TinyNiceVikings.Game.EventStuff;

internal class EventMultiplierHandler
{
	private float DamageTimer;

	private float SpawnRateTimer;

	public float TimeRelainingTimer;

	private float SpawnRateMultiplierMax_SmallNumber;

	private float SecondBetweenSpawnRateCycles;

	private float maximumIncrease;

	private float DamageMultiplierMax;

	private float DamageMultiplierIncrement;

	private float DamageMultiplierCycleTime;

	private int ExtraDamagedPerCycle;

	private EventType eventtype;

	private float WaveBasedMonsterRush_HealthMultiplierPerWave;

	private int WaveBasedMonsterRush_HealthToAddPerWave;

	private float WaveBasedMonsterRush_SpawnMultiplierPerWave;

	private int WaveBasedMonsterRush_NumberOfThingsToKillPerWave;

	private int WaveBasedMonsterRush_NumberOfExtraThingsToKillPerWave;

	private bool WaveBasedMonsterRush_vehiclesCountTowardsTotal;

	private bool WaveBasedMonsterRush_ProjectilesCountTowardsTotal;

	public EventMultiplierHandler(EventHolder eventholder)
	{
		SpawnRateMultiplierMax_SmallNumber = eventholder.MonsterRush.SpawnRateMultiplierMax_IsASmallNumber;
		SecondBetweenSpawnRateCycles = eventholder.MonsterRush.SecondBetweenSpawnRateCycles;
		maximumIncrease = eventholder.MonsterRush.maximumIncrease;
		DamageMultiplierMax = eventholder.MonsterRush.DamageMultiplierMax;
		DamageMultiplierIncrement = eventholder.MonsterRush.DamageMultiplierIncrement;
		DamageMultiplierCycleTime = eventholder.MonsterRush.DamageMultiplierCycleTime;
		ExtraDamagedPerCycle = eventholder.MonsterRush.ExtraDamagedPerCycle;
		WaveWrapManager.SpawnTimeReductionMultipler = 1f;
		WaveWrapManager.ExtraHealthToAddToBaseValue = 0;
		eventtype = eventholder.Coverted_eventtype;
		WaveBasedMonsterRush_HealthMultiplierPerWave = eventholder.Coverted_WaveBasedMonsterRush_HealthMultiplierPerWave;
		WaveBasedMonsterRush_HealthToAddPerWave = eventholder.Coverted_WaveBasedMonsterRush_HealthToAddPerWave;
		WaveBasedMonsterRush_SpawnMultiplierPerWave = eventholder.Coverted_WaveBasedMonsterRush_SpawnMultiplierPerWave;
		WaveBasedMonsterRush_NumberOfThingsToKillPerWave = eventholder.Coverted_WaveBasedMonsterRush_NumberOfThingsToKillPerWave;
		WaveBasedMonsterRush_NumberOfExtraThingsToKillPerWave = eventholder.Coverted_WaveBasedMonsterRush_NumberOfExtraThingsToKillPerWave;
		WaveBasedMonsterRush_vehiclesCountTowardsTotal = eventholder.Converted_WaveBasedMonsterRush_vehiclesCountTowardsTotal;
		WaveBasedMonsterRush_ProjectilesCountTowardsTotal = eventholder.Converted_WaveBasedMonsterRush_ProjectilesCountTowardsTotal;
	}

	public void UpdateEventMultiplierHandler(float DeltaTime)
	{
		SpawnRateTimer += DeltaTime;
		if (SpawnRateTimer > SecondBetweenSpawnRateCycles)
		{
			SpawnRateTimer = 0f;
			float num = Math.Min(maximumIncrease, (WaveWrapManager.SpawnTimeReductionMultipler - SpawnRateMultiplierMax_SmallNumber) * 0.3f);
			WaveWrapManager.SpawnTimeReductionMultipler -= num;
		}
		DamageTimer += DeltaTime;
		if (DamageTimer > DamageMultiplierCycleTime)
		{
			WaveWrapManager.ExtraHealthToAddToBaseValue += ExtraDamagedPerCycle;
			DamageTimer = 0f;
		}
	}
}
