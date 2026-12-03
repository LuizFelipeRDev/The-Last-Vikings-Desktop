using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using SEngine.Particles;
using TinyNiceVikings.Game.EnemyAttacks.EnemyProjectileComponent;
using TinyNiceVikings.Game.GameBoat;

namespace TinyNiceVikings.Game.EnemyAttacks.Projectiles;

internal class EV_Griffin_IceRockBehaviour : EnemyProjectileBehavior
{
	private int m_GriffinIndex = -1;

	private int m_FireDisplacementIndex = -1;

	private AimProjectileDownComponent m_AimProjectileDownComponent;

	private ExplosionParticleComponent m_ExplosionParticleComponent;

	public EV_Griffin_IceRockBehaviour(EnemyProjectile enemyprojectile, Vector2 Origin, bool FireFromOrigin, int TargetThisSprecificBoatGuy)
	{
		ArrayIndexForTargetGuy = TargetThisSprecificBoatGuy;
		m_AimProjectileDownComponent = null;
		m_AimProjectileDownComponent = AimProjectileDownComponentManager.Singleton.CreateAimProjectileDownComponent();
		enemyprojectile.IsGoingUpwards = true;
		m_ExplosionParticleComponent = ExplosionParticleComponentManager.Singleton.CreateExplosionParticleComponent();
		enemyprojectile.vLocation = Origin;
	}

	public void SetEV_GriffinIndex(int _GriffinIndex)
	{
		m_GriffinIndex = _GriffinIndex;
	}

	public void SetFireDisplacementIndex(int _Index)
	{
		m_FireDisplacementIndex = _Index;
	}

	private void SetDownShot(EnemyProjectile enemyprojectile, ingame_BoatManager boatmanager)
	{
		EnemyProjectileData.SetDownShot(EnemyProjectileType.EV_Griffin_IceRock, enemyprojectile);
		AimProjectileDown_Loader.Load_AimProjectileDownComponent(enemyprojectile, m_AimProjectileDownComponent, EnemyProjectileType.EV_Griffin_IceRock, boatmanager, ref ArrayIndexForTargetGuy, m_GriffinIndex, m_FireDisplacementIndex);
	}

	public override bool UpdateEnemyProjectile(float DeltaTime, EnemyProjectile enemyprojectile, List<ExplodingThing> explodingthings, ingame_BoatManager boatmanager)
	{
		bool result = false;
		enemyprojectile.UpdateAnimation(DeltaTime);
		if (!enemyprojectile.IsGoingUpwards)
		{
			m_AimProjectileDownComponent.UpdateAimProjectileDownComponent(DeltaTime, boatmanager.ingameboatpositioncontroller.boat.BoatPosition);
			if (m_AimProjectileDownComponent.HitTarget)
			{
				enemyprojectile.bActive = false;
				result = true;
				m_AimProjectileDownComponent.FlagForDeletion = true;
				m_ExplosionParticleComponent.FlagForDeletion = true;
			}
		}
		else
		{
			SetDownShot(enemyprojectile, boatmanager);
		}
		return result;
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
		enemyprojectile.bActive = false;
		enemyprojectile.SetAlpha(AlphaTargetOnly: true, 0f, 1f, 0f);
		enemyprojectile.SetAllColours(1f, 0f, 0f);
		m_AimProjectileDownComponent.FlagForDeletion = true;
		m_ExplosionParticleComponent.Explode(enemyprojectile.vLocation, EXPLOSION_PARTICLE_TYPE.EV_EXPLOSION_PARTICLE_ICEROCK);
	}
}
