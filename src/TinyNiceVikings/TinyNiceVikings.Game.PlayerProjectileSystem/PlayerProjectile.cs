using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using SEngine;
using TinyNiceVikings.Audio;
using TinyNiceVikings.BeachBattle.Barricade;
using TinyNiceVikings.Game.ParticleSystems;
using TinyNiceVikings.TownMenu;
using TinyNiceVikings.Utility;
using TinyNiceVikings.Weapons;

namespace TinyNiceVikings.Game.PlayerProjectileSystem;

internal class PlayerProjectile : AnimatedGameObject
{
	public enum PlayerProjectileState
	{
		NONE = 0,
		SHOOTING = 1,
		HAS_HIT_OCEAN = 2,
		HAS_HIT_TARGET = 4,
		DEAD = 8,
		AIMED_AT_ENEMY_VEHICLE = 0x10
	}

	public ProjectileData m_ProjectileData;

	public ContrailEmitterData m_ContrailEmitterData;

	public Vector2 m_Velocity;

	public Vector2 m_Acceleration;

	public Weapon m_projectileWeaponType;

	private float m_CountDown = 0f;

	private float m_waterLineOffset = 10f;

	private float m_WaterLineY = 10f;

	public ProjectileBehavior m_ProjectileBehavior;

	public List<ParticleSystemController> m_ParticleSystemControllerList;

	public uint m_Flag;

	private GameObject m_Target = null;

	public bool WillKillEnemy;

	public int Enemy_Target_UID;

	public float OverrideDamgeWithThis;

	public bool TargetAtVehicle => UtilityFunction.CheckFlagExist(m_Flag, 16u);

	public bool TargetAtEnemyProjectile => !UtilityFunction.CheckFlagExist(m_Flag, 16u);

	internal static void CheckProjectileIsNotUnderground_AndKillIt(PlayerProjectile projectile)
	{
		if (projectile.vLocation.Y > 0f && projectile.Enemy_Target_UID <= 0)
		{
			projectile.m_Flag = 8u;
		}
	}

	public bool Get_HasHitOcean()
	{
		return UtilityFunction.CheckFlagExist(m_Flag, 2u);
	}

	public float Get_WaterLine()
	{
		return m_WaterLineY;
	}

	public bool Get_IsDead()
	{
		return UtilityFunction.CheckFlagExist(m_Flag, 8u);
	}

	public bool Get_HasHitTarget()
	{
		return UtilityFunction.CheckFlagExist(m_Flag, 4u);
	}

	public PlayerProjectile()
	{
		WillKillEnemy = false;
		m_ProjectileData = new ProjectileData();
		m_ContrailEmitterData = new ContrailEmitterData();
		m_ParticleSystemControllerList = new List<ParticleSystemController>();
		ResetProjectile();
	}

	private void ResetProjectile()
	{
		Enemy_Target_UID = -1;
		m_Acceleration = Vector2.Zero;
		m_Velocity = Vector2.Zero;
		m_ProjectileData.m_TargetIndex = -1;
		m_ProjectileData.m_TargetSubIndex = -1;
	}

	public void SetUp_Projectile(Weapon weaponType, float WaterLineOffset)
	{
		m_Flag = 0u;
		ResetProjectile();
		ProjectileLoader.LoadProjectileData(this, weaponType);
		m_projectileWeaponType = weaponType;
		SetAlpha(AlphaTargetOnly: false, 0f, 1f, 1f);
		SetColours(TargetColoursOnly: false, 0f, 1f, 1f, 1f, 1f, 1f, 1f);
		m_WaterLineY = vLocation.Y + WaterLineOffset;
		m_ProjectileData.m_LifeTime = 0f;
		m_Target = null;
		PlayFireProjectileSound(weaponType);
	}

	private void PlayFireProjectileSound(Weapon weaponType)
	{
		SoundEffectsManager.PlaySpecificSound(SoundEffectType.Generic_PlayerAttackStart);
	}

	public void AimProjectile(Vector2 targetLocation, Vector2 targetVelocity, int targetIndex = -1, GameObject target = null, int targetSubIndex = -1, float _OverrideDamge = -1f)
	{
		OverrideDamgeWithThis = _OverrideDamge;
		UtilityFunction.AddFlag(ref m_Flag, 1u);
		m_ProjectileData.m_TargetIndex = targetIndex;
		m_ProjectileData.m_TargetSubIndex = targetSubIndex;
		PlayerProjectileUtility.AimProjectile(targetLocation, targetVelocity, this);
		m_ProjectileBehavior.OnSpawnProjectile(this);
		if (targetIndex != -1)
		{
			m_Target = target;
		}
	}

	public int UpdatePlayerProjectile(float deltaTime, Vector2 boatLocation, bool IsForBarricade = false)
	{
		int result = -1;
		m_ProjectileData.m_LifeTime -= deltaTime;
		m_ProjectileBehavior.UpdateBehavior(deltaTime, this, boatLocation);
		UpdateColours(deltaTime);
		if (m_Target != null)
		{
			if (m_ProjectileData.m_LifeTime <= 0f && m_ProjectileData.m_TargetIndex != -1 && !UtilityFunction.CheckFlagExist(m_Flag, 4u) && m_Target.bActive)
			{
				DoHit();
				result = m_ProjectileData.m_TargetIndex;
			}
		}
		else if (IsForBarricade && BarricadeLifeRemainingCounter.BarricadeHealth > 0 && m_ProjectileData.m_LifeTime <= 0f && m_ProjectileData.m_TargetIndex != -1 && !UtilityFunction.CheckFlagExist(m_Flag, 4u))
		{
			DoHit();
			result = 0;
		}
		if (vLocation.Y > m_WaterLineY && !UtilityFunction.CheckFlagExist(m_Flag, 2u) && Enemy_Target_UID <= 0)
		{
			m_Flag = 0u;
			UtilityFunction.AddFlag(ref m_Flag, 2u);
			DetachFromBoat(boatLocation);
			if (WillKillEnemy)
			{
			}
			m_ProjectileBehavior.OnHit_Ocean(this);
		}
		if (fAlpha <= 0f)
		{
			UtilityFunction.AddFlag(ref m_Flag, 8u);
		}
		if (m_Target != null && m_ProjectileData.m_TargetIndex != -1 && !m_Target.bActive)
		{
			m_ProjectileData.m_TargetIndex = -1;
			m_ProjectileData.m_TargetSubIndex = -1;
		}
		return result;
	}

	private void DoHit()
	{
		UtilityFunction.AddFlag(ref m_Flag, 4u);
		UtilityFunction.RemoveFlag(ref m_Flag, 1u);
		UtilityFunction.AddFlag(ref m_Flag, 8u);
	}

	public void DetachFromBoat(Vector2 boatLocation)
	{
		vLocation += boatLocation;
	}

	public void Delete()
	{
		if (m_ParticleSystemControllerList != null)
		{
			for (int i = 0; i < m_ParticleSystemControllerList.Count; i++)
			{
				m_ParticleSystemControllerList[i].StopEmission();
				m_ParticleSystemControllerList[i].m_FlagForDeletion = true;
			}
			m_ParticleSystemControllerList.Clear();
		}
	}

	public void DrawPlayerProjectile(SpriteBatch pointspritebatch, Vector2 boatLocation)
	{
		float num = SceneData.PixelScale;
		if (!m_ProjectileData.m_IsFacingRight)
		{
			num *= -1f;
		}
		Vector2 vector = Vector2.Zero;
		if (m_ProjectileData.m_AttachToBoat)
		{
			vector = boatLocation;
		}
		WorldOffsetDistanceDraw(pointspritebatch, AssetContainer.SpriteSheet2, UseVectorScale: true, new Vector2(num, SceneData.PixelScale), CheckCull: true, UseZDepthForScale: false, XOnly: true, YOnly: true, 1f, vector.X, vector.Y);
	}
}
