namespace TinyNiceVikings.LandBattles.SpecialAttack.AttackRender.PatternController;

internal class PatternComponent_SpawnTimer
{
	private int TotalToSpawn;

	private float CurrentSpawnTime;

	private float Timer;

	private float SpawnGap;

	public PatternComponent_SpawnTimer(int _TotalToSpawn, float _StartSpawnTime, float _EndSpawnTime)
	{
		TotalToSpawn = _TotalToSpawn;
		CurrentSpawnTime = _StartSpawnTime;
		SpawnGap = _StartSpawnTime - _EndSpawnTime;
		SpawnGap /= _TotalToSpawn;
		Timer = 0f;
	}

	public bool UpdatePatternComponent_SpawnTimer(float DeltaTime)
	{
		bool result = false;
		if (TotalToSpawn > 0)
		{
			Timer -= DeltaTime;
			if (Timer < 0f)
			{
				TotalToSpawn--;
				Timer = CurrentSpawnTime;
				CurrentSpawnTime -= SpawnGap;
				result = true;
			}
		}
		return result;
	}
}
