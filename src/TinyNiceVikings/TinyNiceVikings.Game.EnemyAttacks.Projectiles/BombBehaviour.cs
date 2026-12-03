using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using SEngine;
using SEngine.Particles;
using TinyNiceVikings.Game.EnemyAttacks.EnemyProjectileComponent;
using TinyNiceVikings.Game.GameBoat;
using TinyNiceVikings.Utility;

namespace TinyNiceVikings.Game.EnemyAttacks.Projectiles;

internal class BombBehaviour : EnemyProjectileBehavior
{
	private TrailParticleComponent m_TrailParticleComponent;

	private ExplosionParticleComponent m_ExplosionParticleComponent;

	private FireProjectileUpComponent m_FireProjectileUpComponent;

	private AimProjectileDownComponent m_AimProjectileDownComponent;

	private float m_SinTimer = 0f;

	private float m_MaxOscillationAngle = (float)Math.PI / 4f;

	private float m_OscillationSpeed = 1f;

	public float RotationSpeed;

	public BombBehaviour(EnemyProjectile enemyprojectile)
	{
		m_TrailParticleComponent = null;
		m_ExplosionParticleComponent = null;
		m_FireProjectileUpComponent = null;
		m_AimProjectileDownComponent = null;
		m_SinTimer = 0f;
		m_FireProjectileUpComponent = FireProjectileUpComponentManager.Singleton.CreateFireProjectileUpComponent();
		FireProjectileUp_Loader.Load_FireProjectileUpComponent(enemyprojectile, m_FireProjectileUpComponent, EnemyProjectileType.Bomb);
		m_AimProjectileDownComponent = AimProjectileDownComponentManager.Singleton.CreateAimProjectileDownComponent();
		m_TrailParticleComponent = TrailParticleComponentManager.Singleton.CreateTrailParticleComponent();
		if (m_TrailParticleComponent != null)
		{
			m_TrailParticleComponent.Initialize(enemyprojectile, 0.04f, 0.3f);
		}
		m_ExplosionParticleComponent = ExplosionParticleComponentManager.Singleton.CreateExplosionParticleComponent();
	}

	private void SetDownShot(EnemyProjectile enemyprojectile, ingame_BoatManager boatmanager)
	{
		EnemyProjectileData.SetDownShot(EnemyProjectileType.Bomb, enemyprojectile);
		SetUpDownShotDefaults();
		AimProjectileDown_Loader.Load_AimProjectileDownComponent(enemyprojectile, m_AimProjectileDownComponent, EnemyProjectileType.Bomb, boatmanager, ref ArrayIndexForTargetGuy);
		if (m_TrailParticleComponent != null)
		{
			m_TrailParticleComponent.SetZDepth(0f);
			m_TrailParticleComponent.m_PreDraw = false;
		}
		enemyprojectile.Rotation = (float)UtilityFunction.GetRandomDoubleRange(0f - m_MaxOscillationAngle, m_MaxOscillationAngle);
	}

	private void UpdateBehavior(float deltaTime, EnemyProjectile enemyProjectile)
	{
		float num = SinOscillator.OscillateWithSin(ref m_SinTimer, m_OscillationSpeed, deltaTime);
		enemyProjectile.Rotation = num * m_MaxOscillationAngle;
	}

	public override bool UpdateEnemyProjectile(float DeltaTime, EnemyProjectile enemyprojectile, List<ExplodingThing> explodingthings, ingame_BoatManager boatmanager)
	{
		UpdateBehavior(DeltaTime, enemyprojectile);
		enemyprojectile.UpdateAnimation(DeltaTime);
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
				m_ExplosionParticleComponent.FlagForDeletion = true;
			}
		}
		return m_AimProjectileDownComponent.HitTarget;
	}

	public override void PreDrawEnemyProjectile(SpriteBatch pointspritebatch, EnemyProjectile enemyprojectile, Vector2 BoatLocation)
	{
		if (enemyprojectile.IsGoingUpwards)
		{
			if (m_TrailParticleComponent != null)
			{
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
			}
			enemyprojectile.WorldOffsetDraw(pointspritebatch, AssetContainer.SpriteSheet2, enemyprojectile.vLocation + BoatLocation, enemyprojectile.scale, enemyprojectile.Rotation);
		}
	}

	public override void OnDestroy(EnemyProjectile enemyprojectile)
	{
		enemyprojectile.bActive = false;
		enemyprojectile.SetAlpha(AlphaTargetOnly: true, 0f, 1f, 0f);
		enemyprojectile.SetAllColours(1f, 0f, 0f);
		m_TrailParticleComponent.FlagForDeletion = true;
		m_FireProjectileUpComponent.FlagForDeletion = true;
		m_AimProjectileDownComponent.FlagForDeletion = true;
		m_ExplosionParticleComponent.Explode(enemyprojectile.vLocation);
	}
}
