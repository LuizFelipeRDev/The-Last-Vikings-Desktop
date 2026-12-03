using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using SEngine.Particles;
using TinyNiceVikings.Game.EnemyAttacks.EnemyProjectileComponent;
using TinyNiceVikings.Game.GameBoat;

namespace TinyNiceVikings.Game.EnemyAttacks.Projectiles;

internal class MeleeProjectileBehavior : EnemyProjectileBehavior
{
	private int m_DragonIndex = -1;

	private int m_FireDisplacementIndex = -1;

	private bool m_Flipped = false;

	private AimProjectileDownComponent m_AimProjectileDownComponent;

	public void SetFireDisplacementIndex(int _Index)
	{
		m_FireDisplacementIndex = _Index;
	}

	public MeleeProjectileBehavior(EnemyProjectile enemyprojectile, int Target)
	{
		ArrayIndexForTargetGuy = Target;
		m_AimProjectileDownComponent = null;
		m_AimProjectileDownComponent = AimProjectileDownComponentManager.Singleton.CreateAimProjectileDownComponent();
		enemyprojectile.IsGoingUpwards = true;
	}

	private void SetDownShot(EnemyProjectile enemyprojectile, ingame_BoatManager boatmanager)
	{
		EnemyProjectileData.SetDownShot(EnemyProjectileType.Melee, enemyprojectile);
		AimProjectileDown_Loader.Load_AimProjectileDownComponent(enemyprojectile, m_AimProjectileDownComponent, EnemyProjectileType.Melee, boatmanager, ref ArrayIndexForTargetGuy, m_DragonIndex, m_FireDisplacementIndex);
	}

	public override bool UpdateEnemyProjectile(float DeltaTime, EnemyProjectile enemyprojectile, List<ExplodingThing> explodingthings, ingame_BoatManager boatmanager)
	{
		enemyprojectile.CanBeHitWithPlayerProjectile = false;
		bool flag = false;
		enemyprojectile.UpdateAnimation(DeltaTime);
		if (!enemyprojectile.IsGoingUpwards)
		{
			enemyprojectile.CanBeHitWithPlayerProjectile = false;
			m_AimProjectileDownComponent.UpdateAimProjectileDownComponent(DeltaTime, boatmanager.ingameboatpositioncontroller.boat.BoatPosition);
			enemyprojectile.CanBeHitWithPlayerProjectile = false;
			if (m_AimProjectileDownComponent.HitTarget)
			{
				enemyprojectile.CanBeHitWithPlayerProjectile = false;
				flag = true;
				enemyprojectile.bActive = false;
			}
		}
		else
		{
			SetDownShot(enemyprojectile, boatmanager);
		}
		if (flag)
		{
			m_AimProjectileDownComponent.FlagForDeletion = true;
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
			float num = enemyprojectile.scale;
			if (m_Flipped)
			{
				num = 0f - num;
			}
			enemyprojectile.WorldOffsetDraw(pointspritebatch, AssetContainer.SpriteSheet2, enemyprojectile.vLocation + BoatLocation, new Vector2(num, enemyprojectile.scale), enemyprojectile.Rotation);
		}
	}

	public override void OnDestroy(EnemyProjectile enemyprojectile)
	{
		enemyprojectile.SetAlpha(AlphaTargetOnly: true, 0.2f, 1f, 0f);
		enemyprojectile.SetAllColours(1f, 0f, 0f);
		m_FireDisplacementIndex = -1;
		m_DragonIndex = -1;
		m_AimProjectileDownComponent.FlagForDeletion = true;
	}
}
