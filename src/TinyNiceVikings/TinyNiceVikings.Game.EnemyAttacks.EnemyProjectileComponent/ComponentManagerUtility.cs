namespace TinyNiceVikings.Game.EnemyAttacks.EnemyProjectileComponent;

internal class ComponentManagerUtility
{
	public static void ResetAllComponentManagers()
	{
		TrailParticleComponentManager.Singleton.Reset();
		ExplosionParticleComponentManager.Singleton.Reset();
		EnemyProjectileParticleComponentManager.Singleton.Reset();
		FireProjectileUpComponentManager.Singleton.Reset();
		AimProjectileDownComponentManager.Singleton.Reset();
	}
}
