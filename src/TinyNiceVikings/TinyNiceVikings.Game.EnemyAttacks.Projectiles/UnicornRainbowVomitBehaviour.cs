using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using SEngine.Particles;
using TinyNiceVikings.Game.EnemyAttacks.EnemyProjectileComponent;
using TinyNiceVikings.Game.GameBoat;
using TinyNiceVikings.Game.ParticleSystems;

namespace TinyNiceVikings.Game.EnemyAttacks.Projectiles;

internal class UnicornRainbowVomitBehaviour : EnemyProjectileBehavior
{
	private int m_UnicornIndex = -1;

	private int m_FireDisplacementIndex = -1;

	private AimProjectileDownComponent m_AimProjectileDownComponent;

	private ExplosionParticleComponent m_ExplosionParticleComponent;

	private EnemyProjectileParticleComponent m_ParticleComponent;

	public UnicornRainbowVomitBehaviour(EnemyProjectile enemyprojectile, Vector2 Origin, bool FireFromOrigin, int TargetThisSprecificBoatGuy)
	{
		ArrayIndexForTargetGuy = TargetThisSprecificBoatGuy;
		m_AimProjectileDownComponent = null;
		m_AimProjectileDownComponent = AimProjectileDownComponentManager.Singleton.CreateAimProjectileDownComponent();
		enemyprojectile.IsGoingUpwards = true;
		m_ExplosionParticleComponent = ExplosionParticleComponentManager.Singleton.CreateExplosionParticleComponent();
		m_ParticleComponent = EnemyProjectileParticleComponentManager.Singleton.CreateParticleComponent(EnemyProjectileParticleType.RAINBOW, 5);
		enemyprojectile.vLocation = Origin;
	}

	public void SetUnicornIndex(int _UnicornIndex)
	{
		m_UnicornIndex = _UnicornIndex;
	}

	public void SetFireDisplacementIndex(int _Index)
	{
		m_FireDisplacementIndex = _Index;
	}

	private void SetDownShot(EnemyProjectile enemyprojectile, ingame_BoatManager boatmanager)
	{
		EnemyProjectileData.SetDownShot(EnemyProjectileType.Unicorn_Rainbow_Vomit, enemyprojectile);
		AimProjectileDown_Loader.Load_AimProjectileDownComponent(enemyprojectile, m_AimProjectileDownComponent, EnemyProjectileType.Unicorn_Rainbow_Vomit, boatmanager, ref ArrayIndexForTargetGuy, m_UnicornIndex, m_FireDisplacementIndex);
		m_ParticleComponent.StartEmission = true;
	}

	public override bool UpdateEnemyProjectile(float DeltaTime, EnemyProjectile enemyprojectile, List<ExplodingThing> explodingthings, ingame_BoatManager boatmanager)
	{
		bool flag = false;
		enemyprojectile.UpdateAnimation(DeltaTime);
		if (!enemyprojectile.IsGoingUpwards)
		{
			m_AimProjectileDownComponent.UpdateAimProjectileDownComponent(DeltaTime, boatmanager.ingameboatpositioncontroller.boat.BoatPosition);
			if (m_AimProjectileDownComponent.HitTarget)
			{
				enemyprojectile.bActive = false;
				flag = true;
				m_AimProjectileDownComponent.FlagForDeletion = true;
				m_ExplosionParticleComponent.FlagForDeletion = true;
			}
		}
		else
		{
			SetDownShot(enemyprojectile, boatmanager);
		}
		if (m_ParticleComponent != null)
		{
			m_ParticleComponent.UpdateParticleComponentPosition(enemyprojectile.vLocation);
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
		enemyprojectile.SetAlpha(AlphaTargetOnly: true, 0f, 1f, 0f);
		enemyprojectile.SetAllColours(1f, 0f, 0f);
		m_ParticleComponent.StartEmission = false;
		m_ParticleComponent.FlagForDeletion = true;
		m_AimProjectileDownComponent.FlagForDeletion = true;
		m_ExplosionParticleComponent.Explode(enemyprojectile.vLocation);
	}
}
