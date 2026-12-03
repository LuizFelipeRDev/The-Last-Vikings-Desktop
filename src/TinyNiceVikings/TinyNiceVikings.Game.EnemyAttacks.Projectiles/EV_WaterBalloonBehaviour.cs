using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using SEngine.Particles;
using TinyNiceVikings.Game.EnemyAttacks.EnemyProjectileComponent;
using TinyNiceVikings.Game.GameBoat;

namespace TinyNiceVikings.Game.EnemyAttacks.Projectiles;

internal class EV_WaterBalloonBehaviour : EnemyProjectileBehavior
{
	private ExplosionParticleComponent m_ExplosionParticleComponent;

	private FireProjectileUpComponent m_FireProjectileUpComponent;

	private AimProjectileDownComponent m_AimProjectileDownComponent;

	private int BalloonColour;

	public float RotationSpeed;

	public EV_WaterBalloonBehaviour(EnemyProjectile enemyprojectile, int BalloonColour_Red1_Yellow2_Purple3)
	{
		BalloonColour = BalloonColour_Red1_Yellow2_Purple3;
		m_ExplosionParticleComponent = null;
		m_FireProjectileUpComponent = null;
		m_AimProjectileDownComponent = null;
		m_FireProjectileUpComponent = FireProjectileUpComponentManager.Singleton.CreateFireProjectileUpComponent();
		if (BalloonColour == 1)
		{
			FireProjectileUp_Loader.Load_FireProjectileUpComponent(enemyprojectile, m_FireProjectileUpComponent, EnemyProjectileType.EV_RedWaterBalloon);
		}
		else if (BalloonColour == 2)
		{
			FireProjectileUp_Loader.Load_FireProjectileUpComponent(enemyprojectile, m_FireProjectileUpComponent, EnemyProjectileType.EV_YellowWaterBalloon);
		}
		else
		{
			FireProjectileUp_Loader.Load_FireProjectileUpComponent(enemyprojectile, m_FireProjectileUpComponent, EnemyProjectileType.EV_PurpleWaterBalloon);
		}
		m_AimProjectileDownComponent = AimProjectileDownComponentManager.Singleton.CreateAimProjectileDownComponent();
		m_ExplosionParticleComponent = ExplosionParticleComponentManager.Singleton.CreateExplosionParticleComponent();
		RotationSpeed = Game1.Rnd.Next(40, 80);
		RotationSpeed *= 0.1f;
	}

	private void SetDownShot(EnemyProjectile enemyprojectile, ingame_BoatManager boatmanager)
	{
		if (BalloonColour == 1)
		{
			EnemyProjectileData.SetDownShot(EnemyProjectileType.EV_RedWaterBalloon, enemyprojectile);
			SetUpDownShotDefaults();
			AimProjectileDown_Loader.Load_AimProjectileDownComponent(enemyprojectile, m_AimProjectileDownComponent, EnemyProjectileType.EV_RedWaterBalloon, boatmanager, ref ArrayIndexForTargetGuy);
		}
		else if (BalloonColour == 2)
		{
			EnemyProjectileData.SetDownShot(EnemyProjectileType.EV_YellowWaterBalloon, enemyprojectile);
			SetUpDownShotDefaults();
			AimProjectileDown_Loader.Load_AimProjectileDownComponent(enemyprojectile, m_AimProjectileDownComponent, EnemyProjectileType.EV_YellowWaterBalloon, boatmanager, ref ArrayIndexForTargetGuy);
		}
		else
		{
			EnemyProjectileData.SetDownShot(EnemyProjectileType.EV_PurpleWaterBalloon, enemyprojectile);
			SetUpDownShotDefaults();
			AimProjectileDown_Loader.Load_AimProjectileDownComponent(enemyprojectile, m_AimProjectileDownComponent, EnemyProjectileType.EV_PurpleWaterBalloon, boatmanager, ref ArrayIndexForTargetGuy);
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
				m_ExplosionParticleComponent.FlagForDeletion = true;
			}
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
		enemyprojectile.bActive = false;
		enemyprojectile.SetAlpha(AlphaTargetOnly: true, 0f, 1f, 0f);
		enemyprojectile.SetAllColours(1f, 0f, 0f);
		m_FireProjectileUpComponent.FlagForDeletion = true;
		m_AimProjectileDownComponent.FlagForDeletion = true;
		m_ExplosionParticleComponent.Explode(enemyprojectile.vLocation, EXPLOSION_PARTICLE_TYPE.EV_EXPLOSION_PARTICLE_WATER);
	}
}
