using Microsoft.Xna.Framework;

namespace TinyNiceVikings.Game.EnemyAttacks.LaunchProjectileQueue;

internal class ProjectileDataPair
{
	public EnemyProjectileType projectiletype;

	public Vector2 Origin;

	public bool UsesLocation;

	public int TargetThisSprecificBoatGuy;

	public ProjectileDataPair()
	{
		projectiletype = EnemyProjectileType.None;
	}

	public void SetProjectileDataPair(EnemyProjectileType _projectiletype, Vector2 _Origin, bool _UsesLocation, int _TargetThisSprecificEnemy)
	{
		UsesLocation = _UsesLocation;
		projectiletype = _projectiletype;
		Origin = _Origin;
		TargetThisSprecificBoatGuy = _TargetThisSprecificEnemy;
	}
}
