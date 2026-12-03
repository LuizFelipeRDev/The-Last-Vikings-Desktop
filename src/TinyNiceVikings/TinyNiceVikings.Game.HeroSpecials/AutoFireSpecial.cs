using Microsoft.Xna.Framework;
using SEngine;
using TinyNiceVikings.Game.EnemyAttacks;
using TinyNiceVikings.Game.PlayerProjectileSystem;
using TinyNiceVikings.Weapons;

namespace TinyNiceVikings.Game.HeroSpecials;

internal class AutoFireSpecial
{
	public float repeatTimer;

	public int AmmoCount;

	private float Timer;

	public AutoFireSpecial(float _RateOfFire, int Ammo = -1)
	{
		AmmoCount = Ammo;
		repeatTimer = _RateOfFire;
		Timer = repeatTimer;
	}

	public bool UpdateAutoFireSpecial(float DeltaTime, Vector2 LocationInWorldSpace, ProjectileManager projectilemanager, EnemyAttackManager enemyattackmanager, float Speed, float YSplash, float WaterLineOffset, float Damage)
	{
		bool result = false;
		if (AmmoCount != 0)
		{
			Timer -= DeltaTime;
			if (Timer <= 0f)
			{
				AmmoCount--;
				Timer = repeatTimer;
				LocationInWorldSpace.X -= Sengine.WorldOriginandScale.X;
				result = true;
				projectilemanager.FireProjectile(LocationInWorldSpace, enemyattackmanager.projectiles, WillHit: true, Speed, Weapon.Spear, YSplash, WaterLineOffset, Damage);
			}
		}
		return result;
	}
}
