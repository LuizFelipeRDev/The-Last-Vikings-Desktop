using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using SEngine.Particles;
using TinyNiceVikings.Game.EnemyAttacks.EnemyProjectileComponent;
using TinyNiceVikings.Game.GameBoat;
using TinyNiceVikings.Game.ParticleSystems;
using TinyNiceVikings.TownMenu;

namespace TinyNiceVikings.Game.EnemyAttacks.Projectiles;

internal class EV_XmasPresentBehaviour : EnemyProjectileBehavior
{
	private enum XMASPRESENT_BEHAVIOR_STATE
	{
		XMASPRESENT_NORMAL,
		XMASPRESENT_DESTROYED
	}

	private EnemyProjectileParticleComponent m_XmasBurstComponent;

	private FireProjectileUpComponent m_FireProjectileUpComponent;

	private AimProjectileDownComponent m_AimProjectileDownComponent;

	private int m_CurrentState = 0;

	private float m_SmokeParticleComponentDisplacementMagnitude = 30f;

	private Vector2 m_SmokeParticleComponentDisplacement;

	private const int m_XmasBurstAmount = 30;

	public EV_XmasPresentBehaviour(EnemyProjectile enemyprojectile)
	{
		m_CurrentState = 0;
		m_FireProjectileUpComponent = null;
		m_AimProjectileDownComponent = null;
		m_XmasBurstComponent = null;
		m_FireProjectileUpComponent = FireProjectileUpComponentManager.Singleton.CreateFireProjectileUpComponent();
		FireProjectileUp_Loader.Load_FireProjectileUpComponent(enemyprojectile, m_FireProjectileUpComponent, EnemyProjectileType.EV_XmasPresent);
		m_AimProjectileDownComponent = AimProjectileDownComponentManager.Singleton.CreateAimProjectileDownComponent();
		m_XmasBurstComponent = EnemyProjectileParticleComponentManager.Singleton.CreateParticleComponent(EnemyProjectileParticleType.EV_RAINBOW_BURST, 0);
		m_XmasBurstComponent.StartEmission = true;
	}

	private void SetDownShot(EnemyProjectile enemyprojectile, ingame_BoatManager boatmanager)
	{
		EnemyProjectileData.SetDownShot(EnemyProjectileType.EV_XmasPresent, enemyprojectile);
		SetUpDownShotDefaults();
		AimProjectileDown_Loader.Load_AimProjectileDownComponent(enemyprojectile, m_AimProjectileDownComponent, EnemyProjectileType.EV_XmasPresent, boatmanager, ref ArrayIndexForTargetGuy);
		m_SmokeParticleComponentDisplacement = (0f - m_SmokeParticleComponentDisplacementMagnitude) * SceneData.PixelScale * enemyprojectile.DirectionNormalized;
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
				}
			}
		}
		else
		{
			enemyprojectile.bActive = false;
			DestroyProjectile(enemyprojectile);
		}
		return m_AimProjectileDownComponent.HitTarget;
	}

	public override void PreDrawEnemyProjectile(SpriteBatch pointspritebatch, EnemyProjectile enemyprojectile, Vector2 BoatLocation)
	{
		if (enemyprojectile.IsGoingUpwards)
		{
			enemyprojectile.WorldOffsetDistanceDraw(pointspritebatch, AssetContainer.EventSheet1, CheckCull: false);
		}
	}

	public override void DrawEnemyProjectile(SpriteBatch pointspritebatch, EnemyProjectile enemyprojectile, Vector2 BoatLocation)
	{
		if (!enemyprojectile.IsGoingUpwards)
		{
			enemyprojectile.WorldOffsetDraw(pointspritebatch, AssetContainer.EventSheet1, enemyprojectile.vLocation + BoatLocation, enemyprojectile.scale, enemyprojectile.Rotation);
		}
	}

	public override void OnDestroy(EnemyProjectile enemyprojectile)
	{
		m_CurrentState = 1;
		if (m_XmasBurstComponent != null)
		{
			m_XmasBurstComponent.UpdateParticleComponentPosition(enemyprojectile.vLocation + m_SmokeParticleComponentDisplacement);
			m_XmasBurstComponent.m_ParticleSystem.emissionRate = 30;
			m_XmasBurstComponent.UpdateParticleComponent(0f);
			m_XmasBurstComponent.m_ParticleSystem.emissionRate = 0;
		}
	}

	private void DestroyProjectile(EnemyProjectile enemyprojectile)
	{
		enemyprojectile.bActive = false;
		enemyprojectile.SetAlpha(AlphaTargetOnly: true, 0f, 1f, 0f);
		enemyprojectile.SetAllColours(1f, 0f, 0f);
		m_FireProjectileUpComponent.FlagForDeletion = true;
		m_AimProjectileDownComponent.FlagForDeletion = true;
	}
}
