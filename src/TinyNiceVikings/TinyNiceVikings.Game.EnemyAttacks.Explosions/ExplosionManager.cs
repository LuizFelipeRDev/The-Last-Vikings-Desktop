using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace TinyNiceVikings.Game.EnemyAttacks.Explosions;

internal class ExplosionManager
{
	private List<Explosion> explosions;

	public ExplosionManager()
	{
		explosions = new List<Explosion>();
		for (int i = 0; i < 15; i++)
		{
			Explosion item = new Explosion();
			explosions.Add(item);
		}
	}

	public void AddNewExplosions(Vector2 PositionInWorldSpace, bool ThisWasAGuy, EnemyProjectileType enemyprojectilestype = EnemyProjectileType.None)
	{
		bool flag = false;
		foreach (Explosion explosion in explosions)
		{
			if (!flag)
			{
				flag = explosion.TryToMakeNewExplosion(PositionInWorldSpace, ThisWasAGuy, enemyprojectilestype);
			}
		}
	}

	public void UpdateExplosionManager(float DeltaTime)
	{
		foreach (Explosion explosion in explosions)
		{
			explosion.UpdateExplosions(DeltaTime);
		}
	}

	public void DrawExplosionManager(SpriteBatch pointspritebatch, Vector2 BoatPosition)
	{
		int num = 0;
		foreach (Explosion explosion in explosions)
		{
			if (explosion.bActive)
			{
				num++;
			}
			explosion.DrawExplosion(pointspritebatch, BoatPosition);
		}
		if (num > 0)
		{
			num = num;
		}
	}
}
