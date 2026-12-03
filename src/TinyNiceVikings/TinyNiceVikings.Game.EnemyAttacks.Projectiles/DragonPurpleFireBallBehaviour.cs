using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using SEngine.Particles;
using TinyNiceVikings.Game.EnemyAttacks.EnemyProjectileComponent;
using TinyNiceVikings.Game.GameBoat;
using TinyNiceVikings.Game.ParticleSystems;
using TinyNiceVikings.TownMenu;

namespace TinyNiceVikings.Game.EnemyAttacks.Projectiles;

internal class DragonPurpleFireBallBehaviour : EnemyProjectileBehavior
{
	private int m_DragonIndex = -1;

	private int m_FireDisplacementIndex = -1;

	private EnemyProjectileParticleComponent m_ParticleComponent;

	private AimProjectileDownComponent m_AimProjectileDownComponent;

	private bool HasAlreadyHitPlayer;

	private float m_SmokeParticleComponentDisplacementMagnitude = 20f;

	private Vector2 m_SmokeParticleComponentDisplacement;

	public void SetFireDisplacementIndex(int _Index)
	{
		m_FireDisplacementIndex = _Index;
	}

	public DragonPurpleFireBallBehaviour(EnemyProjectile enemyprojectile, Vector2 Origin, bool FireFromOrigin)
	{
		m_ParticleComponent = null;
		m_AimProjectileDownComponent = null;
		m_ParticleComponent = EnemyProjectileParticleComponentManager.Singleton.CreateParticleComponent(EnemyProjectileParticleType.PURPLE_ESSENCE, 5);
		m_AimProjectileDownComponent = AimProjectileDownComponentManager.Singleton.CreateAimProjectileDownComponent();
		enemyprojectile.IsGoingUpwards = true;
		enemyprojectile.vLocation = Origin;
	}

	public void SetDragonIndex(int dragonIndex)
	{
		m_DragonIndex = dragonIndex;
	}

	private void SetDownShot(EnemyProjectile enemyprojectile, ingame_BoatManager boatmanager)
	{
		EnemyProjectileData.SetDownShot(EnemyProjectileType.Dragon_Purple_Fireball, enemyprojectile);
		HasAlreadyHitPlayer = false;
		SetUpDownShotDefaults();
		AimProjectileDown_Loader.Load_AimProjectileDownComponent(enemyprojectile, m_AimProjectileDownComponent, EnemyProjectileType.Dragon_Purple_Fireball, boatmanager, ref ArrayIndexForTargetGuy, m_DragonIndex, m_FireDisplacementIndex);
		m_ParticleComponent.StartEmission = true;
		m_SmokeParticleComponentDisplacement = (0f - m_SmokeParticleComponentDisplacementMagnitude) * SceneData.PixelScale * enemyprojectile.DirectionNormalized;
	}

	public override bool UpdateEnemyProjectile(float DeltaTime, EnemyProjectile enemyprojectile, List<ExplodingThing> explodingthings, ingame_BoatManager boatmanager)
	{
		bool flag = false;
		enemyprojectile.UpdateAnimation(DeltaTime);
		if (!enemyprojectile.IsGoingUpwards)
		{
			m_AimProjectileDownComponent.UpdateAimProjectileDownComponent(DeltaTime, boatmanager.ingameboatpositioncontroller.boat.BoatPosition);
			if (m_AimProjectileDownComponent.HitTarget && !HasAlreadyHitPlayer)
			{
				HasAlreadyHitPlayer = true;
				flag = true;
				enemyprojectile.bActive = false;
			}
		}
		else
		{
			SetDownShot(enemyprojectile, boatmanager);
		}
		if (m_ParticleComponent != null)
		{
			m_ParticleComponent.UpdateParticleComponentPosition(enemyprojectile.vLocation + m_SmokeParticleComponentDisplacement);
			if (flag)
			{
				m_ParticleComponent.StartEmission = false;
				m_ParticleComponent.FlagForDeletion = true;
				m_AimProjectileDownComponent.FlagForDeletion = true;
			}
		}
		return flag;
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
		m_ParticleComponent.StartEmission = false;
		m_ParticleComponent.FlagForDeletion = true;
		m_FireDisplacementIndex = -1;
		m_DragonIndex = -1;
		m_AimProjectileDownComponent.FlagForDeletion = true;
	}
}
