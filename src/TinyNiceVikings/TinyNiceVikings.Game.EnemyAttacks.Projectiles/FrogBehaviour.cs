using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using SEngine.Particles;
using TinyNiceVikings.Game.EnemyAttacks.EnemyProjectileComponent;
using TinyNiceVikings.Game.GameBoat;
using TinyNiceVikings.Game.WaterSplashSystem;
using TinyNiceVikings.Utility;

namespace TinyNiceVikings.Game.EnemyAttacks.Projectiles;

internal class FrogBehaviour : EnemyProjectileBehavior
{
	private enum FROG_BEHAVIOUR_STATE
	{
		FROG_NORMAL,
		FROG_SPINNING_AWAY
	}

	private TrailParticleComponent m_TrailParticleComponent;

	private FireProjectileUpComponent m_FireProjectileUpComponent;

	private AimProjectileDownComponent m_AimProjectileDownComponent;

	private int m_CurrentState = 0;

	private Vector2 m_SpinAwayVelocity;

	private float m_SpinAwaySpeed;

	private float m_WaterLevel = -20f;

	private float m_Gravity = 1000f;

	private float RotationSpeed;

	public FrogBehaviour(EnemyProjectile enemyprojectile)
	{
		m_SpinAwayVelocity = Vector2.Zero;
		m_SpinAwaySpeed = 0f;
		m_CurrentState = 0;
		m_TrailParticleComponent = null;
		m_FireProjectileUpComponent = null;
		m_AimProjectileDownComponent = null;
		m_FireProjectileUpComponent = FireProjectileUpComponentManager.Singleton.CreateFireProjectileUpComponent();
		FireProjectileUp_Loader.Load_FireProjectileUpComponent(enemyprojectile, m_FireProjectileUpComponent, EnemyProjectileType.Frog);
		m_AimProjectileDownComponent = AimProjectileDownComponentManager.Singleton.CreateAimProjectileDownComponent();
		m_TrailParticleComponent = TrailParticleComponentManager.Singleton.CreateTrailParticleComponent();
		if (m_TrailParticleComponent != null)
		{
			m_TrailParticleComponent.Initialize(enemyprojectile, 1f, 0.1f);
		}
		RotationSpeed = Game1.Rnd.Next(20, 40);
		RotationSpeed *= 0.01f;
		if (Game1.Rnd.Next(0, 2) == 0)
		{
			RotationSpeed = 0f - RotationSpeed;
		}
	}

	private void SetDownShot(EnemyProjectile enemyprojectile, ingame_BoatManager boatmanager)
	{
		EnemyProjectileData.SetDownShot(EnemyProjectileType.Frog, enemyprojectile);
		SetUpDownShotDefaults();
		AimProjectileDown_Loader.Load_AimProjectileDownComponent(enemyprojectile, m_AimProjectileDownComponent, EnemyProjectileType.Frog, boatmanager, ref ArrayIndexForTargetGuy);
		if (m_TrailParticleComponent != null)
		{
			m_TrailParticleComponent.SetZDepth(0f);
			m_TrailParticleComponent.m_PreDraw = false;
			enemyprojectile.Rotation = Game1.Rnd.Next(0, 300);
			enemyprojectile.Rotation *= 0.1f;
		}
	}

	private void UpdateBehavior(float deltaTime, EnemyProjectile enemyProjectile)
	{
		enemyProjectile.Rotation += deltaTime * RotationSpeed;
	}

	public override bool UpdateEnemyProjectile(float DeltaTime, EnemyProjectile enemyprojectile, List<ExplodingThing> explodingthings, ingame_BoatManager boatmanager)
	{
		UpdateBehavior(DeltaTime, enemyprojectile);
		enemyprojectile.UpdateAnimation(DeltaTime);
		if (m_CurrentState == 0)
		{
			if (enemyprojectile.IsGoingUpwards)
			{
				m_FireProjectileUpComponent.UpdateFireProjectileUpComponent(DeltaTime);
				if (m_FireProjectileUpComponent.ReadyToEnd)
				{
					SetDownShot(enemyprojectile, boatmanager);
				}
			}
			else
			{
				m_AimProjectileDownComponent.UpdateAimProjectileDownComponent(DeltaTime, boatmanager.ingameboatpositioncontroller.boat.BoatPosition);
				if (m_AimProjectileDownComponent.HitTarget)
				{
					enemyprojectile.bActive = false;
					m_TrailParticleComponent.FlagForDeletion = true;
					m_FireProjectileUpComponent.FlagForDeletion = true;
					m_AimProjectileDownComponent.FlagForDeletion = true;
				}
			}
			return m_AimProjectileDownComponent.HitTarget;
		}
		if (m_CurrentState == 1)
		{
			if (enemyprojectile.vLocation.Y > m_WaterLevel)
			{
				enemyprojectile.bActive = false;
				DestroyProjectile(enemyprojectile);
				WaterSplashManagerWorld.Singleton.CreateWaterSplash(enemyprojectile.vLocation + boatmanager.ingameboatpositioncontroller.boat.BoatPosition);
			}
			m_SpinAwayVelocity.Y += m_Gravity * DeltaTime;
			enemyprojectile.vLocation += m_SpinAwayVelocity * DeltaTime;
		}
		return false;
	}

	public override void PreDrawEnemyProjectile(SpriteBatch pointspritebatch, EnemyProjectile enemyprojectile, Vector2 BoatLocation)
	{
		if (enemyprojectile.IsGoingUpwards)
		{
			if (m_TrailParticleComponent != null)
			{
				m_TrailParticleComponent.DrawTrailParticleComponent_WorldOffsetDistanceDraw(pointspritebatch, Vector2.Zero);
			}
			enemyprojectile.WorldOffsetDistanceDraw(pointspritebatch, AssetContainer.SpriteSheet2, CheckCull: false);
		}
	}

	public override void DrawEnemyProjectile(SpriteBatch pointspritebatch, EnemyProjectile enemyprojectile, Vector2 BoatLocation)
	{
		if (!enemyprojectile.IsGoingUpwards)
		{
			if (m_TrailParticleComponent != null)
			{
				m_TrailParticleComponent.DrawTrailParticleComponent_WorldOffsetDraw(pointspritebatch, BoatLocation);
			}
			enemyprojectile.WorldOffsetDraw(pointspritebatch, AssetContainer.SpriteSheet2, enemyprojectile.vLocation + BoatLocation, enemyprojectile.scale, enemyprojectile.Rotation);
		}
	}

	public void SpinAway(EnemyProjectile _EnemyProjectile)
	{
		m_CurrentState = 1;
		m_SpinAwaySpeed = 800f;
		RotationSpeed *= 3f;
		float randomFloatRange = UtilityFunction.GetRandomFloatRange((float)Math.PI * -9f / 20f, -(float)Math.PI / 5f);
		m_SpinAwayVelocity = UtilityFunction.GetVector2FromAngle(randomFloatRange);
		m_SpinAwayVelocity *= m_SpinAwaySpeed;
	}

	public override void OnDestroy(EnemyProjectile enemyprojectile)
	{
		SpinAway(enemyprojectile);
	}

	private void DestroyProjectile(EnemyProjectile enemyprojectile)
	{
		enemyprojectile.bActive = false;
		enemyprojectile.SetAlpha(AlphaTargetOnly: true, 0f, 1f, 0f);
		enemyprojectile.SetAllColours(1f, 0f, 0f);
		m_TrailParticleComponent.FlagForDeletion = true;
		m_FireProjectileUpComponent.FlagForDeletion = true;
		m_AimProjectileDownComponent.FlagForDeletion = true;
	}
}
