using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using SEngine.Particles;
using TinyNiceVikings.Game.EnemyAttacks.EnemyProjectileComponent;
using TinyNiceVikings.Game.GameBoat;
using TinyNiceVikings.Game.ParticleSystems;
using TinyNiceVikings.TownMenu;

namespace TinyNiceVikings.Game.EnemyAttacks.Projectiles;

internal class GhostWispBehaviour : EnemyProjectileBehavior
{
	private enum GHOSTWISP_BEHAVIOR_STATE
	{
		GHOSTWISP_NORMAL,
		GHOSTWISP_DESTROYED
	}

	private EnemyProjectileParticleComponent m_ParticleComponent;

	private EnemyProjectileParticleComponent m_GhostBurstComponent;

	private FireProjectileUpComponent m_FireProjectileUpComponent;

	private AimProjectileDownComponent m_AimProjectileDownComponent;

	private int m_CurrentState = 0;

	private float m_SmokeParticleComponentDisplacementMagnitude = 30f;

	private Vector2 m_SmokeParticleComponentDisplacement;

	private const int m_GhostBurstAmount = 30;

	public GhostWispBehaviour(EnemyProjectile enemyprojectile)
	{
		m_CurrentState = 0;
		m_ParticleComponent = null;
		m_FireProjectileUpComponent = null;
		m_AimProjectileDownComponent = null;
		m_GhostBurstComponent = null;
		m_FireProjectileUpComponent = FireProjectileUpComponentManager.Singleton.CreateFireProjectileUpComponent();
		FireProjectileUp_Loader.Load_FireProjectileUpComponent(enemyprojectile, m_FireProjectileUpComponent, EnemyProjectileType.GhostWisp);
		m_AimProjectileDownComponent = AimProjectileDownComponentManager.Singleton.CreateAimProjectileDownComponent();
		m_ParticleComponent = EnemyProjectileParticleComponentManager.Singleton.CreateParticleComponent(EnemyProjectileParticleType.BLUE_ESSENCE, 5);
		m_GhostBurstComponent = EnemyProjectileParticleComponentManager.Singleton.CreateParticleComponent(EnemyProjectileParticleType.BLUE_BURST, 0);
		m_GhostBurstComponent.StartEmission = true;
	}

	private void SetDownShot(EnemyProjectile enemyprojectile, ingame_BoatManager boatmanager)
	{
		EnemyProjectileData.SetDownShot(EnemyProjectileType.GhostWisp, enemyprojectile);
		SetUpDownShotDefaults();
		AimProjectileDown_Loader.Load_AimProjectileDownComponent(enemyprojectile, m_AimProjectileDownComponent, EnemyProjectileType.GhostWisp, boatmanager, ref ArrayIndexForTargetGuy);
		m_SmokeParticleComponentDisplacement = (0f - m_SmokeParticleComponentDisplacementMagnitude) * SceneData.PixelScale * enemyprojectile.DirectionNormalized;
		m_ParticleComponent.StartEmission = true;
	}

	public override bool UpdateEnemyProjectile(float DeltaTime, EnemyProjectile enemyprojectile, List<ExplodingThing> explodingthings, ingame_BoatManager boatmanager)
	{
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
					m_FireProjectileUpComponent.FlagForDeletion = true;
					m_AimProjectileDownComponent.FlagForDeletion = true;
					m_ParticleComponent.FlagForDeletion = true;
					m_ParticleComponent.StartEmission = false;
					m_GhostBurstComponent.StartEmission = false;
				}
			}
		}
		else
		{
			enemyprojectile.bActive = false;
			DestroyProjectile(enemyprojectile);
		}
		if (m_ParticleComponent != null)
		{
			m_ParticleComponent.UpdateParticleComponentPosition(enemyprojectile.vLocation + m_SmokeParticleComponentDisplacement);
		}
		return m_AimProjectileDownComponent.HitTarget;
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
			enemyprojectile.WorldOffsetDraw(pointspritebatch, AssetContainer.SpriteSheet2, enemyprojectile.vLocation + BoatLocation, enemyprojectile.scale, enemyprojectile.Rotation);
		}
	}

	public override void OnDestroy(EnemyProjectile enemyprojectile)
	{
		m_CurrentState = 1;
		m_ParticleComponent.StartEmission = false;
		if (m_GhostBurstComponent != null)
		{
			m_GhostBurstComponent.UpdateParticleComponentPosition(enemyprojectile.vLocation + m_SmokeParticleComponentDisplacement);
			m_GhostBurstComponent.m_ParticleSystem.emissionRate = 30;
			m_GhostBurstComponent.UpdateParticleComponent(0f);
			m_GhostBurstComponent.m_ParticleSystem.emissionRate = 0;
			m_GhostBurstComponent.StartEmission = false;
		}
	}

	private void DestroyProjectile(EnemyProjectile enemyprojectile)
	{
		enemyprojectile.bActive = false;
		enemyprojectile.SetAlpha(AlphaTargetOnly: true, 0f, 1f, 0f);
		enemyprojectile.SetAllColours(1f, 0f, 0f);
		m_ParticleComponent.StartEmission = false;
		m_GhostBurstComponent.StartEmission = false;
		m_ParticleComponent.FlagForDeletion = true;
		m_FireProjectileUpComponent.FlagForDeletion = true;
		m_AimProjectileDownComponent.FlagForDeletion = true;
	}
}
