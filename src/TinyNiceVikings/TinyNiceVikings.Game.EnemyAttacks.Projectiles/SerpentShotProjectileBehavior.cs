using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using SEngine;
using SEngine.Particles;
using TinyNiceVikings.Game.EnemyAttacks.EnemyProjectileComponent;
using TinyNiceVikings.Game.GameBoat;
using TinyNiceVikings.Game.ParticleSystems;
using TinyNiceVikings.TownMenu;

namespace TinyNiceVikings.Game.EnemyAttacks.Projectiles;

internal class SerpentShotProjectileBehavior : EnemyProjectileBehavior
{
	private EnemyProjectileParticleComponent m_ParticleComponent;

	private FireProjectileUpComponent m_FireProjectileUpComponent;

	private AimProjectileDownComponent m_AimProjectileDownComponent;

	private float m_SmokeParticleComponentDisplacementMagnitude = 20f;

	private Vector2 m_SmokeParticleComponentDisplacement;

	private Vector2 OriginLoc;

	private bool StartLocUsed = false;

	public SerpentShotProjectileBehavior(EnemyProjectile enemyprojectile, Vector2 Origin)
	{
		m_ParticleComponent = null;
		m_FireProjectileUpComponent = null;
		m_AimProjectileDownComponent = null;
		OriginLoc = Origin;
		m_FireProjectileUpComponent = FireProjectileUpComponentManager.Singleton.CreateFireProjectileUpComponent();
		FireProjectileUp_Loader.Load_FireProjectileUpComponent(enemyprojectile, m_FireProjectileUpComponent, EnemyProjectileType.Meteor);
		m_AimProjectileDownComponent = AimProjectileDownComponentManager.Singleton.CreateAimProjectileDownComponent();
		m_ParticleComponent = EnemyProjectileParticleComponentManager.Singleton.CreateParticleComponent(EnemyProjectileParticleType.SMOKE, 5);
	}

	private void SetDownShot(EnemyProjectile enemyprojectile, ingame_BoatManager boatmanager)
	{
		EnemyProjectileData.SetDownShot(EnemyProjectileType.Meteor, enemyprojectile);
		SetUpDownShotDefaults();
		AimProjectileDown_Loader.Load_AimProjectileDownComponent(enemyprojectile, m_AimProjectileDownComponent, EnemyProjectileType.Meteor, boatmanager, ref ArrayIndexForTargetGuy);
		m_SmokeParticleComponentDisplacement = (0f - m_SmokeParticleComponentDisplacementMagnitude) * SceneData.PixelScale * enemyprojectile.DirectionNormalized;
		m_ParticleComponent.StartEmission = true;
	}

	public override bool UpdateEnemyProjectile(float DeltaTime, EnemyProjectile enemyprojectile, List<ExplodingThing> explodingthings, ingame_BoatManager boatmanager)
	{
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
				m_FireProjectileUpComponent.FlagForDeletion = true;
				m_AimProjectileDownComponent.FlagForDeletion = true;
				m_ParticleComponent.StartEmission = false;
				m_ParticleComponent.FlagForDeletion = true;
			}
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
			if (!StartLocUsed)
			{
				enemyprojectile.vLocation = BoatLocation + OriginLoc;
				StartLocUsed = true;
			}
			Vector2 touchLocation = RenderMath.TranslateWorldOffsetDistanceToScreenSpace(enemyprojectile.vLocation, enemyprojectile.ZDepth_Inverted);
			touchLocation = RenderMath.TranslateScreenSpaceToWorldSpace(touchLocation);
			enemyprojectile.WorldOffsetDraw(pointspritebatch, AssetContainer.SpriteSheet2, touchLocation, enemyprojectile.scale, enemyprojectile.Rotation);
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
		enemyprojectile.bActive = false;
		enemyprojectile.SetAlpha(AlphaTargetOnly: true, 0.2f, 1f, 0f);
		enemyprojectile.SetAllColours(1f, 0f, 0f);
		m_ParticleComponent.StartEmission = false;
		m_ParticleComponent.FlagForDeletion = true;
		m_FireProjectileUpComponent.FlagForDeletion = true;
		m_AimProjectileDownComponent.FlagForDeletion = true;
	}
}
