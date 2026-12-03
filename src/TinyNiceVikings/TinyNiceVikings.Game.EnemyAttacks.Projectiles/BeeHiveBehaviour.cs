using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using SEngine.Particles;
using TinyNiceVikings.Game.EnemyAttacks.EnemyProjectileComponent;
using TinyNiceVikings.Game.GameBoat;
using TinyNiceVikings.TownMenu;

namespace TinyNiceVikings.Game.EnemyAttacks.Projectiles;

internal class BeeHiveBehaviour : EnemyProjectileBehavior
{
	private FireProjectileUpComponent m_FireProjectileUpComponent;

	private AimProjectileDownComponent m_AimProjectileDownComponent;

	private SwarmComponent m_SwarmComponent;

	private float m_SmokeParticleComponentDisplacementMagnitude = 20f;

	private Vector2 m_SmokeParticleComponentDisplacement;

	public BeeHiveBehaviour(EnemyProjectile enemyprojectile)
	{
		m_FireProjectileUpComponent = null;
		m_AimProjectileDownComponent = null;
		m_SwarmComponent = null;
		m_FireProjectileUpComponent = FireProjectileUpComponentManager.Singleton.CreateFireProjectileUpComponent();
		FireProjectileUp_Loader.Load_FireProjectileUpComponent(enemyprojectile, m_FireProjectileUpComponent, EnemyProjectileType.Bee_Hive);
		m_AimProjectileDownComponent = AimProjectileDownComponentManager.Singleton.CreateAimProjectileDownComponent();
		m_SwarmComponent = SwarmComponentManager.Singleton.CreateSwarmComponent();
	}

	private void SetDownShot(EnemyProjectile enemyprojectile, ingame_BoatManager boatmanager)
	{
		EnemyProjectileData.SetDownShot(EnemyProjectileType.Bee_Hive, enemyprojectile);
		SetUpDownShotDefaults();
		AimProjectileDown_Loader.Load_AimProjectileDownComponent(enemyprojectile, m_AimProjectileDownComponent, EnemyProjectileType.Bee_Hive, boatmanager, ref ArrayIndexForTargetGuy);
		m_SwarmComponent.Initialize(enemyprojectile, SwarmObjectDataGetter.GetSwarmObjectData(SWARM_OBJECT_TYPE.BEE));
		m_SmokeParticleComponentDisplacement = (0f - m_SmokeParticleComponentDisplacementMagnitude) * SceneData.PixelScale * enemyprojectile.DirectionNormalized;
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
				m_SwarmComponent.ScatterSwarm();
			}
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
		enemyprojectile.bActive = false;
		enemyprojectile.SetAlpha(AlphaTargetOnly: true, 0.2f, 1f, 0f);
		enemyprojectile.SetAllColours(1f, 0f, 0f);
		m_FireProjectileUpComponent.FlagForDeletion = true;
		m_AimProjectileDownComponent.FlagForDeletion = true;
		m_SwarmComponent.ScatterSwarm();
	}
}
