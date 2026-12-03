using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using PixelCharacter;
using TinyNiceVikings.Game.PlayerProjectileSystem;
using TinyNiceVikings.Weapons;

namespace TinyNiceVikings.BeachBattle.PVPBattleDisplay.ArmyBoatAndBattle;

internal class PVPBattleProjectileManager
{
	private const float POOL_SIZE = 128f;

	private List<PlayerProjectile> projectilePool;

	private int currentIndex = 0;

	public List<Character> targetsToKill;

	public PVPBattleProjectileManager()
	{
		projectilePool = new List<PlayerProjectile>();
		for (int i = 0; (float)i < 128f; i++)
		{
			projectilePool.Add(new PlayerProjectile());
		}
		targetsToKill = new List<Character>();
	}

	private PlayerProjectile CreateProjectile(Vector2 origin, Weapon weaponType)
	{
		int count = projectilePool.Count;
		for (int i = 0; i < count; i++)
		{
			if (projectilePool[currentIndex].Get_IsDead() || projectilePool[currentIndex].m_Flag == 0)
			{
				PlayerProjectile playerProjectile = projectilePool[currentIndex];
				playerProjectile.SetUp_Projectile(weaponType, 20f);
				playerProjectile.vLocation = origin;
				currentIndex++;
				currentIndex %= projectilePool.Count;
				return playerProjectile;
			}
		}
		PlayerProjectile playerProjectile2 = new PlayerProjectile();
		playerProjectile2.SetUp_Projectile(weaponType, 20f);
		playerProjectile2.vLocation = origin;
		projectilePool.Add(playerProjectile2);
		return playerProjectile2;
	}

	public void FirePorjectileAtBarricade(Vector2 Origin, Weapon weaponType, Vector2 targetPos)
	{
		CreateProjectile(Origin, weaponType)?.AimProjectile(targetPos, Vector2.Zero, 0);
	}

	public void UpdateProjectileManager_ForBaricade(float DeltaTime, out bool BarricadeWasHit, out Vector2 HitLocation)
	{
		HitLocation = Vector2.Zero;
		BarricadeWasHit = false;
		for (int i = 0; i < projectilePool.Count; i++)
		{
			if (!projectilePool[i].Get_IsDead() && projectilePool[i].m_Flag != 0)
			{
				int num = projectilePool[i].UpdatePlayerProjectile(DeltaTime, Vector2.Zero, IsForBarricade: true);
				if (num != -1)
				{
					BarricadeWasHit = true;
					HitLocation = projectilePool[i].vLocation;
				}
				PlayerProjectile.CheckProjectileIsNotUnderground_AndKillIt(projectilePool[i]);
			}
		}
		ContrailParticleManager.Singleton().UpdateContrailParticleManager(DeltaTime);
	}

	public void FireProjectileToMiss(Vector2 Origin, Weapon weaponType, Vector2 targetPos)
	{
		CreateProjectile(Origin, weaponType)?.AimProjectile(targetPos, Vector2.Zero);
	}

	public void FireProjectileToKill(Vector2 Origin, Weapon weaponType, Character target)
	{
		PlayerProjectile playerProjectile = CreateProjectile(Origin, weaponType);
		if (playerProjectile != null)
		{
			int count = targetsToKill.Count;
			targetsToKill.Add(target);
			Vector2 vLocation = target.vLocation;
			vLocation.Y -= 40f;
			playerProjectile.AimProjectile(vLocation, Vector2.Zero, count, target);
			playerProjectile.WillKillEnemy = true;
			playerProjectile.Enemy_Target_UID = target.SpecialUseInt;
			return;
		}
		throw new Exception("POSSIBLE FUTURE BUG!!!! FIX!");
	}

	public void UpdatePVPBattleProjectileManager(float DeltaTime, out List<Character> deadTargets, bool EveryoneWhoShouldBeKilledHasBeen)
	{
		deadTargets = new List<Character>();
		int num = 0;
		for (int i = 0; i < projectilePool.Count; i++)
		{
			if (projectilePool[i].Enemy_Target_UID > 0 && projectilePool[i].m_Flag == 0)
			{
				bool flag = true;
				num++;
			}
			if (projectilePool[i].Get_IsDead() || projectilePool[i].m_Flag == 0)
			{
				continue;
			}
			int num2 = projectilePool[i].UpdatePlayerProjectile(DeltaTime, Vector2.Zero);
			if (num2 != -1 && !EveryoneWhoShouldBeKilledHasBeen)
			{
				if (targetsToKill[num2].SpecialUseInt != projectilePool[i].Enemy_Target_UID)
				{
				}
				deadTargets.Add(targetsToKill[num2]);
			}
			PlayerProjectile.CheckProjectileIsNotUnderground_AndKillIt(projectilePool[i]);
		}
		ContrailParticleManager.Singleton().UpdateContrailParticleManager(DeltaTime);
	}

	public void DrawPVPBattleProjectileManager(SpriteBatch pointspritebatch)
	{
		ContrailParticleManager.Singleton().DrawContrailParticleManager(pointspritebatch);
		for (int i = 0; i < projectilePool.Count; i++)
		{
			if (!projectilePool[i].Get_IsDead() && projectilePool[i].m_Flag != 0)
			{
				projectilePool[i].DrawPlayerProjectile(pointspritebatch, Vector2.Zero);
			}
		}
	}
}
