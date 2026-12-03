namespace TinyNiceVikings.Game.EnemyAttacks;

internal class SpawnManager
{
	internal static float GetDistanceToNextSpawn(float BoatXPosition)
	{
		return BoatXPosition + 500f;
	}
}
