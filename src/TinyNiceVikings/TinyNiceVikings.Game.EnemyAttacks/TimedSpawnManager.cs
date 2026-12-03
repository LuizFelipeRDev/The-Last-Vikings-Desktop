using TinyNiceVikings.TownMenu.World;

namespace TinyNiceVikings.Game.EnemyAttacks;

internal class TimedSpawnManager
{
	private float SpawnTimer;

	private int SpawnTimeMin;

	private int SpawnTimeMax;

	private float NextSpawnTime;

	public TimedSpawnManager(float MinimumTime, float MaximumTime)
	{
		SpawnTimeMin = (int)(MinimumTime * 100f);
		SpawnTimeMax = (int)(MaximumTime * 100f);
		SetNewSpawn();
	}

	private void SetNewSpawn()
	{
		NextSpawnTime = Game1.Rnd.Next((int)((float)SpawnTimeMin * WaveWrapManager.SpawnTimeReductionMultipler), (int)((float)SpawnTimeMax * WaveWrapManager.SpawnTimeReductionMultipler));
		NextSpawnTime *= 0.01f;
		if (NextSpawnTime < 1f)
		{
			NextSpawnTime = 1f;
		}
		SpawnTimer = 0f;
	}

	public bool UpdateSpawnManger(bool GameIsOver, float DeltaTime)
	{
		bool result = false;
		SpawnTimer += DeltaTime;
		if (SpawnTimer > NextSpawnTime)
		{
			result = true;
			SetNewSpawn();
		}
		return result;
	}
}
