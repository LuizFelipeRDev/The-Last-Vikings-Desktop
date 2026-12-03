using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using SEngine;
using SEngine.Particles;
using TinyNiceVikings.Game.EnemyAttacks.EnemyProjectileComponent;
using TinyNiceVikings.Game.GameBoat;
using TinyNiceVikings.Game.ParticleSystems;
using TinyNiceVikings.Game.WaterSplashSystem;
using TinyNiceVikings.TownMenu;
using TinyNiceVikings.Utility;

namespace TinyNiceVikings.Game.EnemyAttacks.Projectiles;

internal class ChickenBehaviour : EnemyProjectileBehavior
{
	private enum CHICKEN_BEHAVIOR_STATE
	{
		CHICKEN_NORMAL,
		CHICKEN_SPINNING_AWAY,
		CHICKEN_SWIMMING
	}

	private EnemyProjectileParticleComponent m_ParticleComponent;

	private EnemyProjectileParticleComponent m_FeatherBurstComponent;

	private FireProjectileUpComponent m_FireProjectileUpComponent;

	private AimProjectileDownComponent m_AimProjectileDownComponent;

	private float m_ParticleComponentDisplacementMagnitude = 5f;

	private Vector2 m_ParticleComponentDisplacement;

	private int m_CurrentState = 0;

	private Vector2 m_SpinAwayVelocity;

	private float m_SpinAwaySpeed;

	private float m_WaterLevel = 0f;

	private float m_Gravity = 1500f;

	private const int m_FeatherBurstAmount = 80;

	private float RotationSpeed;

	public ChickenBehaviour(EnemyProjectile enemyprojectile)
	{
		m_SpinAwayVelocity = Vector2.Zero;
		m_SpinAwaySpeed = 0f;
		m_CurrentState = 0;
		m_FireProjectileUpComponent = null;
		m_AimProjectileDownComponent = null;
		m_FeatherBurstComponent = null;
		m_ParticleComponent = null;
		m_FireProjectileUpComponent = FireProjectileUpComponentManager.Singleton.CreateFireProjectileUpComponent();
		FireProjectileUp_Loader.Load_FireProjectileUpComponent(enemyprojectile, m_FireProjectileUpComponent, EnemyProjectileType.Chicken);
		m_AimProjectileDownComponent = AimProjectileDownComponentManager.Singleton.CreateAimProjectileDownComponent();
		m_ParticleComponent = EnemyProjectileParticleComponentManager.Singleton.CreateParticleComponent(EnemyProjectileParticleType.CHICKEN_FEATHER, 2);
		m_FeatherBurstComponent = EnemyProjectileParticleComponentManager.Singleton.CreateParticleComponent(EnemyProjectileParticleType.FEATHER_BURST, 0);
		m_FeatherBurstComponent.StartEmission = true;
		RotationSpeed = 0f;
	}

	private void SetDownShot(EnemyProjectile enemyprojectile, ingame_BoatManager boatmanager)
	{
		EnemyProjectileData.SetDownShot(EnemyProjectileType.Chicken, enemyprojectile);
		SetUpDownShotDefaults();
		AimProjectileDown_Loader.Load_AimProjectileDownComponent(enemyprojectile, m_AimProjectileDownComponent, EnemyProjectileType.Chicken, boatmanager, ref ArrayIndexForTargetGuy);
		m_ParticleComponentDisplacement = (0f - m_ParticleComponentDisplacementMagnitude) * SceneData.PixelScale * enemyprojectile.DirectionNormalized;
		m_ParticleComponent.StartEmission = true;
	}

	private void UpdateBehavior(float deltaTime, EnemyProjectile enemyProjectile)
	{
		enemyProjectile.Rotation += deltaTime * RotationSpeed;
	}

	private void DetachFromBoat(EnemyProjectile enemyprojectile, Vector2 boatLocation)
	{
		enemyprojectile.vLocation += boatLocation;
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
					m_FeatherBurstComponent.StartEmission = false;
					m_ParticleComponent.StartEmission = false;
				}
			}
			if (m_ParticleComponent != null)
			{
				m_ParticleComponent.UpdateParticleComponentPosition(enemyprojectile.vLocation + m_ParticleComponentDisplacement);
			}
			if (enemyprojectile.vLocation.Y > m_WaterLevel)
			{
				m_SpinAwayVelocity.X = 0f;
				m_SpinAwayVelocity.Y = 0f;
				enemyprojectile.vLocation.Y = m_WaterLevel;
				RotationSpeed = 0f;
				enemyprojectile.Rotation = 0f;
				enemyprojectile.SetUpAnimation(new Rectangle(538, 260, 28, 15), 6, StartOnRandomFrame: true, 0.2f, 0.2f, Game1.Rnd);
				WaterSplashManagerWorld.Singleton.CreateWaterSplash(enemyprojectile.vLocation + boatmanager.ingameboatpositioncontroller.boat.BoatPosition);
				DetachFromBoat(enemyprojectile, boatmanager.ingameboatpositioncontroller.boat.BoatPosition);
				m_CurrentState = 2;
			}
			return m_AimProjectileDownComponent.HitTarget;
		}
		if (m_CurrentState == 1)
		{
			if (enemyprojectile.vLocation.Y > m_WaterLevel)
			{
				m_SpinAwayVelocity.X = 0f;
				m_SpinAwayVelocity.Y = 0f;
				enemyprojectile.vLocation.Y = m_WaterLevel;
				RotationSpeed = 0f;
				enemyprojectile.Rotation = 0f;
				enemyprojectile.SetUpAnimation(new Rectangle(538, 260, 28, 15), 6, StartOnRandomFrame: true, 0.2f, 0.2f, Game1.Rnd);
				WaterSplashManagerWorld.Singleton.CreateWaterSplash(enemyprojectile.vLocation + boatmanager.ingameboatpositioncontroller.boat.BoatPosition);
				DetachFromBoat(enemyprojectile, boatmanager.ingameboatpositioncontroller.boat.BoatPosition);
				m_CurrentState = 2;
			}
			else
			{
				m_SpinAwayVelocity.Y += m_Gravity * DeltaTime;
				enemyprojectile.vLocation += m_SpinAwayVelocity * DeltaTime;
			}
		}
		else if (m_CurrentState == 2)
		{
			Vector2 vLocation = enemyprojectile.vLocation;
			if (RenderMath.TranslateWorldSpaceToScreenSpace(vLocation).X < (float)enemyprojectile.DrawRect.Width * (0f - enemyprojectile.scale))
			{
				enemyprojectile.bActive = false;
				DestroyProjectile(enemyprojectile);
			}
			enemyprojectile.vLocation += m_SpinAwayVelocity * DeltaTime;
		}
		return false;
	}

	public override void PreDrawEnemyProjectile(SpriteBatch pointspritebatch, EnemyProjectile enemyprojectile, Vector2 BoatLocation)
	{
		if (enemyprojectile.IsGoingUpwards)
		{
			enemyprojectile.WorldOffsetDistanceDraw(pointspritebatch, AssetContainer.SpriteSheet2, CheckCull: false);
		}
	}

	public override void DrawEnemyProjectile(SpriteBatch pointspritebatch, EnemyProjectile enemyprojectile, Vector2 BoatLocation)
	{
		if (!enemyprojectile.IsGoingUpwards)
		{
			Vector2 vector = Vector2.Zero;
			if (m_CurrentState != 2)
			{
				vector = BoatLocation;
			}
			enemyprojectile.WorldOffsetDraw(pointspritebatch, AssetContainer.SpriteSheet2, enemyprojectile.vLocation + vector, enemyprojectile.scale, enemyprojectile.Rotation);
		}
	}

	public void SpinAway(EnemyProjectile _EnemyProjectile)
	{
		m_CurrentState = 1;
		m_SpinAwaySpeed = 1000f;
		RotationSpeed = 1f;
		float randomFloatRange = UtilityFunction.GetRandomFloatRange((float)Math.PI * -9f / 20f, -(float)Math.PI / 5f);
		m_SpinAwayVelocity = UtilityFunction.GetVector2FromAngle(randomFloatRange);
		m_SpinAwayVelocity *= m_SpinAwaySpeed;
	}

	public override void OnDestroy(EnemyProjectile enemyprojectile)
	{
		SpinAway(enemyprojectile);
		m_ParticleComponent.StartEmission = false;
		if (m_FeatherBurstComponent != null)
		{
			m_FeatherBurstComponent.UpdateParticleComponentPosition(enemyprojectile.vLocation + m_ParticleComponentDisplacement);
			m_FeatherBurstComponent.m_ParticleSystem.emissionRate = 80;
			m_FeatherBurstComponent.UpdateParticleComponent(0f);
			m_FeatherBurstComponent.m_ParticleSystem.emissionRate = 0;
			m_FeatherBurstComponent.StartEmission = false;
		}
	}

	private void DestroyProjectile(EnemyProjectile enemyprojectile)
	{
		enemyprojectile.bActive = false;
		enemyprojectile.SetAlpha(AlphaTargetOnly: true, 0f, 1f, 0f);
		enemyprojectile.SetAllColours(1f, 0f, 0f);
		m_ParticleComponent.StartEmission = false;
		m_ParticleComponent.FlagForDeletion = true;
		m_FireProjectileUpComponent.FlagForDeletion = true;
		m_AimProjectileDownComponent.FlagForDeletion = true;
		m_FeatherBurstComponent.StartEmission = false;
	}
}
