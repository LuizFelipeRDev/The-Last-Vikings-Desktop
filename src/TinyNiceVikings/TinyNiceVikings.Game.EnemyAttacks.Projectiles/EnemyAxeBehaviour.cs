using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using SEngine.Particles;
using TinyNiceVikings.Game.EnemyAttacks.EnemyProjectileComponent;
using TinyNiceVikings.Game.GameBoat;
using TinyNiceVikings.Game.ParticleSystems;
using TinyNiceVikings.Game.PlayerProjectileSystem;
using TinyNiceVikings.TownMenu;
using TinyNiceVikings.Weapons;

namespace TinyNiceVikings.Game.EnemyAttacks.Projectiles;

internal class EnemyAxeBehaviour : EnemyProjectileBehavior
{
	private int m_DragonIndex = -1;

	private int m_FireDisplacementIndex = -1;

	private bool m_Flipped = false;

	private AimProjectileDownComponent m_AimProjectileDownComponent;

	private List<ParticleSystemController> m_ParticleSystemControllerList = null;

	public void SetFireDisplacementIndex(int _Index)
	{
		m_FireDisplacementIndex = _Index;
	}

	public EnemyAxeBehaviour(EnemyProjectile enemyprojectile, Vector2 Origin, bool FireFromOrigin)
	{
		m_AimProjectileDownComponent = null;
		m_AimProjectileDownComponent = AimProjectileDownComponentManager.Singleton.CreateAimProjectileDownComponent();
		enemyprojectile.IsGoingUpwards = true;
		enemyprojectile.vLocation = Origin;
		m_ParticleSystemControllerList = new List<ParticleSystemController>();
	}

	private void CopyPlayerProjectile(EnemyProjectile _EnemyProjectile)
	{
		PlayerProjectile playerProjectile = new PlayerProjectile();
		playerProjectile.m_ParticleSystemControllerList = null;
		playerProjectile.m_ParticleSystemControllerList = m_ParticleSystemControllerList;
		ProjectileLoader.LoadProjectileData(playerProjectile, Weapon.BlackAxe);
		playerProjectile.m_ParticleSystemControllerList = null;
		for (int i = 0; i < m_ParticleSystemControllerList.Count; i++)
		{
			m_ParticleSystemControllerList[i].m_ParentReference = _EnemyProjectile;
			m_ParticleSystemControllerList[i].m_BelongsToEnemy = true;
		}
		_EnemyProjectile.m_RotationSpeed = playerProjectile.m_ProjectileData.m_RotationSpeed;
		_EnemyProjectile.SetUpAnimation(new Rectangle(976, 65, 15, 12), 1, StartOnRandomFrame: false, 0.01f, 0.01f, Game1.Rnd);
		_EnemyProjectile.DrawOrigin = playerProjectile.DrawOrigin;
		_EnemyProjectile.scale = SceneData.PixelScale;
		_EnemyProjectile.SetAllColours(playerProjectile.fRed, playerProjectile.fGreen, playerProjectile.fBlue);
		_EnemyProjectile.fAlpha = (_EnemyProjectile.fTargetAlpha = playerProjectile.fAlpha);
		playerProjectile.Delete();
	}

	private void SetDownShot(EnemyProjectile enemyprojectile, ingame_BoatManager boatmanager)
	{
		EnemyProjectileData.SetDownShot(EnemyProjectileType.Dragon_Fireball, enemyprojectile);
		SetUpDownShotDefaults();
		AimProjectileDown_Loader.Load_AimProjectileDownComponent(enemyprojectile, m_AimProjectileDownComponent, EnemyProjectileType.Dragon_Fireball, boatmanager, ref ArrayIndexForTargetGuy, m_DragonIndex, m_FireDisplacementIndex);
		CopyPlayerProjectile(enemyprojectile);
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
			for (int i = 0; i < m_ParticleSystemControllerList.Count; i++)
			{
				m_ParticleSystemControllerList[i].StopEmission();
				m_ParticleSystemControllerList[i].m_FlagForDeletion = true;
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
		for (int i = 0; i < m_ParticleSystemControllerList.Count; i++)
		{
			m_ParticleSystemControllerList[i].StopEmission();
			m_ParticleSystemControllerList[i].m_FlagForDeletion = true;
		}
	}
}
