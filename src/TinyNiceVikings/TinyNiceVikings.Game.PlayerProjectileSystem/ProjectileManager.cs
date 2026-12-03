using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using SEngine;
using TinyNiceVikings.Game.EnemyAttacks;
using TinyNiceVikings.Game.EnemyAttacks.EnemyVehicles;
using TinyNiceVikings.Game.EnemyAttacks.Explosions;
using TinyNiceVikings.Game.WaterSplashSystem;
using TinyNiceVikings.Utility;
using TinyNiceVikings.Weapons;

namespace TinyNiceVikings.Game.PlayerProjectileSystem;

internal class ProjectileManager
{
	internal static float CurrentProjectileDamage;

	private List<PlayerProjectile> m_ProjectileList;

	private List<Vector2Int> m_WeaponSelectionList;

	private const int m_MaxProjectiles = 256;

	private int m_CurrentIndex;

	public ProjectileManager(Player player)
	{
		player.playerarmy.VallidateArmy(player);
		CurrentProjectileDamage = player.playerarmy.armyinBoat.PrimaryUnit.AttackDmg;
		m_ProjectileList = new List<PlayerProjectile>();
		m_WeaponSelectionList = new List<Vector2Int>();
		for (int i = 0; i < 256; i++)
		{
			m_ProjectileList.Add(new PlayerProjectile());
		}
	}

	public void PopulateWeaponList(List<Vector2Int> weaponList)
	{
		List<Weapon> list = new List<Weapon>();
		for (int i = 0; i < weaponList.Count; i++)
		{
			if (weaponList[i].X != -1)
			{
				Vector2Int vector2Int = new Vector2Int(weaponList[i].X, weaponList[i].Y);
				if (PlayerProjectileUtility.Check_ThrowableWeapon((Weapon)vector2Int.X))
				{
					m_WeaponSelectionList.Add(vector2Int);
				}
			}
		}
		if (m_WeaponSelectionList.Count == 0)
		{
			m_WeaponSelectionList.Add(new Vector2Int(51, 0));
		}
	}

	private PlayerProjectile CreateProjectile(Vector2 origin, Weapon weaponType, float WaterLineOffset)
	{
		if (m_CurrentIndex < m_ProjectileList.Count)
		{
			PlayerProjectile playerProjectile = m_ProjectileList[m_CurrentIndex];
			playerProjectile.vLocation = origin;
			playerProjectile.SetUp_Projectile(weaponType, WaterLineOffset);
			m_CurrentIndex++;
			return playerProjectile;
		}
		PlayerProjectile playerProjectile2 = new PlayerProjectile();
		playerProjectile2.vLocation = origin;
		playerProjectile2.SetUp_Projectile(weaponType, WaterLineOffset);
		m_ProjectileList.Add(playerProjectile2);
		m_CurrentIndex++;
		return playerProjectile2;
	}

	private void DeleteProjectile(int deletedIndex)
	{
		if (m_CurrentIndex > 0 && deletedIndex < m_CurrentIndex)
		{
			m_CurrentIndex--;
			m_ProjectileList[deletedIndex].Delete();
			UtilityFunction.SwapListElements(m_ProjectileList, deletedIndex, m_CurrentIndex);
		}
	}

	private int FindEnemyProjectileToFireAt(List<EnemyProjectile> enemyproj)
	{
		int result = -1;
		EnemyProjectile enemyProjectile = null;
		List<int> list = new List<int>();
		for (int i = 0; i < enemyproj.Count; i++)
		{
			if (enemyproj[i].bActive && enemyproj[i].CanBeHitWithPlayerProjectile)
			{
				list.Add(i);
			}
		}
		if (list.Count != 0)
		{
			int index = Game1.Rnd.Next(0, list.Count);
			result = list[index];
		}
		return result;
	}

	public void FireProjectile(Vector2 Origin, List<EnemyProjectile> enemyproj, bool WillHit, float boatVelocity, Weapon OverrideWeapon = Weapon.None, float WaterSlpahHeightOffset = -200f, float WaterLineOffset = 10f, float Damage = -1f)
	{
		Weapon weaponType = OverrideWeapon;
		if (OverrideWeapon == Weapon.None)
		{
			weaponType = (Weapon)m_WeaponSelectionList[Game1.Rnd.Next(0, m_WeaponSelectionList.Count)].X;
		}
		if (GameFlags.IsValentines)
		{
			weaponType = ((Game1.Rnd.Next(0, 2) != 0) ? Weapon.PET_Heart : Weapon.EV_Roses);
		}
		AttackDefenitionCalculator.GetAttackData();
		int num = FindEnemyProjectileToFireAt(enemyproj);
		EnemyProjectile enemyProjectile = null;
		bool flag = true;
		if (num != -1)
		{
			enemyProjectile = enemyproj[num];
			Vector2 vector = Vector2.Zero;
			if (!WillHit)
			{
				int num2 = Game1.Rnd.Next(0, 1);
				vector = new Vector2(0f, 75f);
				if (num2 == 0)
				{
					vector *= -1f;
				}
			}
			PlayerProjectile playerProjectile = CreateProjectile(Origin, weaponType, WaterLineOffset);
			playerProjectile.AimProjectile(enemyProjectile.vLocation + vector, enemyProjectile.DirectionNormalized * enemyProjectile.Speed, num, enemyProjectile, -1, Damage);
			flag = false;
		}
		else if (EnemyVehicleManager.Singleton.ListSize > 0)
		{
			num = -1;
			EnemyVehicleContainer enemyVehicleContainer = null;
			EnemyVehicle enemyVehicle = null;
			int num3 = -1;
			for (int i = 0; i < EnemyVehicleManager.Singleton.ListSize; i++)
			{
				enemyVehicleContainer = EnemyVehicleManager.Singleton.m_EnemyVehicleContainerList[i];
				if (!enemyVehicleContainer.CanBeTargeted)
				{
					continue;
				}
				num = i;
				for (int num4 = enemyVehicleContainer.m_EnemyVehicleList.Count - 1; num4 >= 0; num4--)
				{
					if (enemyVehicleContainer.m_EnemyVehicleList[num4].m_CanBeTargeted && !enemyVehicleContainer.m_EnemyVehicleList[num4].m_TrueDeath)
					{
						enemyVehicle = enemyVehicleContainer.m_EnemyVehicleList[num4];
						num3 = num4;
						break;
					}
				}
				break;
			}
			if (num != -1 && num3 != -1)
			{
				PlayerProjectile playerProjectile2 = CreateProjectile(Origin, weaponType, WaterLineOffset);
				playerProjectile2.AimProjectile(enemyVehicle.vLocation + enemyVehicle.GetTargetAtOffset(), enemyVehicle.m_Velocity + enemyVehicle.m_VelocityOffset, num, enemyVehicle, num3);
				UtilityFunction.AddFlag(ref playerProjectile2.m_Flag, 16u);
				flag = false;
			}
		}
		if (flag)
		{
			PlayerProjectile playerProjectile3 = CreateProjectile(Origin, weaponType, WaterLineOffset);
			playerProjectile3.AimProjectile(GetRandomTargetLocation(new Vector2(40f, 20f), Origin + new Vector2(150f, WaterSlpahHeightOffset)), Vector2.Zero);
		}
	}

	private Vector2 GetRandomTargetLocation(Vector2 randomRange, Vector2 targetLocation)
	{
		Vector2 vector = new Vector2(0f - 0.5f * randomRange.X + (float)Game1.Rnd.NextDouble() * randomRange.X, 0f - 0.5f * randomRange.Y + (float)Game1.Rnd.NextDouble() * randomRange.Y);
		targetLocation += vector;
		return targetLocation;
	}

	public void UpdateProjectileManager(float deltaTime, Vector2 boatLocation, List<EnemyProjectile> enemyprojectiles, ExplosionManager explosionmanager, Player player)
	{
		int num = 0;
		while (num < m_CurrentIndex)
		{
			int num2 = m_ProjectileList[num].UpdatePlayerProjectile(deltaTime, boatLocation);
			if (num2 != -1)
			{
				if (m_ProjectileList[num].TargetAtVehicle)
				{
					float damageReceived = CurrentProjectileDamage;
					if (m_ProjectileList[num].OverrideDamgeWithThis > -1f)
					{
						damageReceived = m_ProjectileList[num].OverrideDamgeWithThis;
					}
					EnemyVehicleManager.Singleton.m_EnemyVehicleContainerList[num2].VehicleTakeDamage(m_ProjectileList[num].m_ProjectileData.m_TargetSubIndex, damageReceived, boatLocation);
				}
				else
				{
					enemyprojectiles[num2].HitThisProjectile(explosionmanager, enemyprojectiles, boatLocation, player, -1f, 1f, m_ProjectileList[num].OverrideDamgeWithThis);
				}
			}
			if (m_ProjectileList[num].Get_IsDead())
			{
				DeleteProjectile(num);
			}
			else
			{
				num++;
			}
		}
		WaterSplashManagerWorld.Singleton.UpdateWaterSplashManager(deltaTime);
		ContrailParticleManager.Singleton().UpdateContrailParticleManager(deltaTime);
	}

	public void DrawProjectileManager(SpriteBatch pointspritebatch, Vector2 boatLocation)
	{
		ContrailParticleManager.Singleton().DrawContrailParticleManager(pointspritebatch);
		for (int i = 0; i < m_CurrentIndex; i++)
		{
			m_ProjectileList[i].DrawPlayerProjectile(pointspritebatch, boatLocation);
		}
		WaterSplashManagerWorld.Singleton.DrawWaterSplashManager(pointspritebatch);
	}
}
