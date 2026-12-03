using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using SEngine.Particles;
using TinyNiceVikings.Game.GameBoat;

namespace TinyNiceVikings.Game.EnemyAttacks.Projectiles;

internal class EnemyProjectileBehavior
{
	public TargetCalculator targetcalculator;

	public int ArrayIndexForTargetGuy;

	public EnemyProjectileBehavior()
	{
		targetcalculator = new TargetCalculator();
	}

	public void SetUpDownShotDefaults()
	{
		ArrayIndexForTargetGuy = -1;
	}

	public virtual bool UpdateEnemyProjectile(float DeltaTime, EnemyProjectile enemyprojectile, List<ExplodingThing> explodingthings, ingame_BoatManager boatmanager)
	{
		return false;
	}

	public virtual void PreDrawEnemyProjectile(SpriteBatch pointspritebatch, EnemyProjectile enemyprojectile, Vector2 BoatLocation)
	{
	}

	public virtual void DrawEnemyProjectile(SpriteBatch pointspritebatch, EnemyProjectile enemyprojectile, Vector2 BoatLocation)
	{
	}

	public virtual void OnDestroy(EnemyProjectile enemyprojectile)
	{
	}
}
