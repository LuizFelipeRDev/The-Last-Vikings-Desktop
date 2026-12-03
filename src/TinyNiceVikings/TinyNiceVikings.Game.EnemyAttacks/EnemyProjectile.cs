using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using SEngine;
using SEngine.Particles;
using TinyNiceVikings.Audio;
using TinyNiceVikings.Game.EnemyAttacks.EnemyVehicles;
using TinyNiceVikings.Game.EnemyAttacks.Explosions;
using TinyNiceVikings.Game.EnemyAttacks.Projectiles;
using TinyNiceVikings.Game.GameBoat;
using TinyNiceVikings.TownMenu;
using TinyNiceVikings.Utility;

namespace TinyNiceVikings.Game.EnemyAttacks;

internal class EnemyProjectile : AnimatedGameObject
{
	public bool CanBeHitWithPlayerProjectile;

	public Vector2 DirectionNormalized;

	public float Speed;

	public EnemyProjectileBehaviourManager enemyprojectilebehaviourmanager;

	public bool IsGoingUpwards;

	public float TimerBeforeFlippingToDropState;

	public float m_RotationSpeed;

	private GameObject projectileHighlight;

	private DamageHandler damagehandler;

	private bool IsDestroyed;

	public DamageHandler DamageHandler => damagehandler;

	public EnemyProjectile()
	{
		damagehandler = new DamageHandler();
		enemyprojectilebehaviourmanager = new EnemyProjectileBehaviourManager();
		projectileHighlight = new GameObject();
		projectileHighlight.scale = SceneData.PixelScale;
		scale = SceneData.PixelScale;
	}

	public void DestroyProjectile(ExplosionManager explosionmanager, List<EnemyProjectile> projectiles)
	{
		CanBeHitWithPlayerProjectile = false;
		enemyprojectilebehaviourmanager.Destroy(this);
		explosionmanager.AddNewExplosions(vLocation, ThisWasAGuy: false, damagehandler.projectiletype);
		CheckForCollidableProjectiles(projectiles);
	}

	public void HitThisProjectile(ExplosionManager explosionmanager, List<EnemyProjectile> projectiles, Vector2 boatLocation, Player player, float Damage = -1f, float CoolDownTimeForSpecial = 1f, float OverrideDameg_UsedForPets = -1f)
	{
		if (CanBeHitWithPlayerProjectile && !IsDestroyed)
		{
			SetColours(TargetColoursOnly: false, 0.2f, 1f, 0f, 0f, 1f, 1f, 1f);
			projectileHighlight.SetAlpha(AlphaTargetOnly: false, 0.2f, 1f, 0f);
			IsDestroyed = damagehandler.DoHit(vLocation + boatLocation, Damage, CoolDownTimeForSpecial, OverrideDameg_UsedForPets);
			if (IsDestroyed)
			{
				player.livestats.EnemyProjectilesDestroyed++;
				SoundEffectsManager.PlaySpecificSound(SoundEffectType.Generic_PlayerProjectile_HitEnemy);
				DestroyProjectile(explosionmanager, projectiles);
			}
		}
	}

	internal static void CheckForCollidableProjectiles(List<EnemyProjectile> projectiles)
	{
		TargetCalculator.HasProjectilesToTarget = false;
		for (int i = 0; i < projectiles.Count; i++)
		{
			if (projectiles[i].bActive && projectiles[i].CanBeHitWithPlayerProjectile)
			{
				TargetCalculator.HasProjectilesToTarget = true;
			}
		}
		if (TargetCalculator.HasProjectilesToTarget || TargetCalculator.HasEnemiesToTarget)
		{
			TargetCalculator.SOmethingCanBeHitWithAProjectile = true;
		}
		else
		{
			TargetCalculator.SOmethingCanBeHitWithAProjectile = false;
		}
	}

	internal static void CheckForCollidableVehicles(List<EnemyVehicleContainer> vehicles)
	{
		TargetCalculator.HasEnemiesToTarget = false;
		for (int i = 0; i < vehicles.Count; i++)
		{
			for (int j = 0; j < vehicles[i].m_EnemyVehicleList.Count; j++)
			{
				if (vehicles[i].m_EnemyVehicleList[j].m_CanBeTargeted && vehicles[i].m_EnemyVehicleList[j].bActive && vehicles[i].m_EnemyVehicleList[j].m_Health > 0f)
				{
					TargetCalculator.HasEnemiesToTarget = true;
				}
			}
		}
		if (TargetCalculator.HasEnemiesToTarget || TargetCalculator.HasProjectilesToTarget)
		{
			TargetCalculator.SOmethingCanBeHitWithAProjectile = true;
		}
		else
		{
			TargetCalculator.SOmethingCanBeHitWithAProjectile = false;
		}
	}

	public bool TryToFireNewProjectile(float BoatXPosition, EnemyProjectileType projectile_type, Vector2 LaunchLocation, bool UseLaunchLoaction, int TargetThisSprecificBoatGuy)
	{
		bool result = false;
		if (!bActive)
		{
			m_RotationSpeed = 0f;
			SetAllColours(1f, 1f, 1f);
			IsDestroyed = false;
			SetAlpha(AlphaTargetOnly: false, 0f, 1f, 1f);
			bActive = true;
			result = true;
			vLocation = Vector2.Zero;
			enemyprojectilebehaviourmanager.FireProjectile(projectile_type, this, LaunchLocation, UseLaunchLoaction, TargetThisSprecificBoatGuy);
			damagehandler.ResetDamageHandler(projectile_type);
			projectileHighlight.SetAlpha(AlphaTargetOnly: false, 0f, 0f, 0f);
		}
		return result;
	}

	public bool UpdateEnemyProjectile(float DeltaTime, List<ExplodingThing> explodingthings, ingame_BoatManager boatmanager, ExplosionManager explosionmanager, List<EnemyProjectile> projectiles)
	{
		bool result = false;
		if (bActive)
		{
			result = enemyprojectilebehaviourmanager.UpdateEnemyProjectile(DeltaTime, this, explodingthings, boatmanager, explosionmanager);
			UpdateColours(DeltaTime);
			if (projectileHighlight.fAlpha > 0f)
			{
				projectileHighlight.DrawRect = DrawRect;
				projectileHighlight.DrawOrigin = DrawOrigin;
				projectileHighlight.Rotation = Rotation;
				projectileHighlight.DrawRect.Y += 761;
				projectileHighlight.UpdateColours(DeltaTime);
			}
			if (Orientation.RotationFlippedThisFrame)
			{
				Rotation = UtilityFunction.GetAngleAccordingToScreenSizeFromVector2(DirectionNormalized);
				Rotation -= (float)Math.PI / 2f;
			}
			damagehandler.UpdateDamageHandler(DeltaTime);
			if (IsDestroyed && fAlpha == 0f)
			{
				bActive = false;
				CheckForCollidableProjectiles(projectiles);
			}
		}
		return result;
	}

	public void PreDrawEnemyProject(SpriteBatch pointspritebatch, ingame_BoatManager boatmanager)
	{
		if (bActive)
		{
			enemyprojectilebehaviourmanager.PreDrawEnemyProjectile(pointspritebatch, this, boatmanager);
		}
	}

	public void DrawEnemyProjectile(SpriteBatch pointspritebatch, ingame_BoatManager boatmanager)
	{
		if (bActive)
		{
			enemyprojectilebehaviourmanager.DrawEnemyProjectile(pointspritebatch, this, boatmanager);
			if (projectileHighlight.fAlpha > 0f)
			{
			}
			if (!CanBeHitWithPlayerProjectile && !IsDestroyed)
			{
			}
		}
	}
}
