using System.Collections.Generic;
using Microsoft.Xna.Framework;
using TinyNiceVikings.Game.EnemyAttacks.LaunchProjectileQueue;

namespace TinyNiceVikings.Game.EnemyAttacks;

internal class EnemyProjectileLauncher
{
	internal static int NumberOfProjectilesWaitingToLaunched = 0;

	internal static List<ProjectileDataPair> projectiledatapairs;

	public static int CurrentArrayIndex;

	internal static void ResetLauncher()
	{
		NumberOfProjectilesWaitingToLaunched = 0;
		if (projectiledatapairs != null)
		{
			for (int i = 0; i < projectiledatapairs.Count; i++)
			{
				projectiledatapairs[i].projectiletype = EnemyProjectileType.None;
			}
		}
	}

	internal static void LaunchEnemyProjectile(EnemyProjectileType enemyprojectiletype, Vector2 Origin, bool IsFiredFromSpecificLocation, int TargettedEnemy = -1)
	{
		if (projectiledatapairs == null)
		{
			projectiledatapairs = new List<ProjectileDataPair>();
		}
		if (projectiledatapairs.Count < NumberOfProjectilesWaitingToLaunched + 1)
		{
			ProjectileDataPair projectileDataPair = new ProjectileDataPair();
			projectileDataPair.SetProjectileDataPair(enemyprojectiletype, Origin, IsFiredFromSpecificLocation, TargettedEnemy);
			projectiledatapairs.Add(projectileDataPair);
			NumberOfProjectilesWaitingToLaunched++;
			if (CurrentArrayIndex == -1)
			{
				CurrentArrayIndex = 0;
			}
			return;
		}
		bool flag = false;
		for (int i = 0; i < projectiledatapairs.Count; i++)
		{
			if (!flag && projectiledatapairs[i].projectiletype == EnemyProjectileType.None)
			{
				projectiledatapairs[i].SetProjectileDataPair(enemyprojectiletype, Origin, IsFiredFromSpecificLocation, TargettedEnemy);
				NumberOfProjectilesWaitingToLaunched++;
				flag = true;
				if (CurrentArrayIndex == -1)
				{
					CurrentArrayIndex = i;
				}
			}
		}
	}

	internal static void ConfirmShot()
	{
		projectiledatapairs[CurrentArrayIndex].projectiletype = EnemyProjectileType.None;
		NumberOfProjectilesWaitingToLaunched--;
		if (NumberOfProjectilesWaitingToLaunched == 0)
		{
			CurrentArrayIndex = -1;
			return;
		}
		CurrentArrayIndex = -1;
		for (int i = 0; i < projectiledatapairs.Count; i++)
		{
			if (CurrentArrayIndex == -1 && projectiledatapairs[i].projectiletype != EnemyProjectileType.None)
			{
				CurrentArrayIndex = i;
			}
		}
	}
}
