using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using SEngine;
using SEngine.Objects;
using TinyNiceVikings.Game.Camera;
using TinyNiceVikings.Game.GameBoat;
using TinyNiceVikings.Game.ParticleSystems;
using TinyNiceVikings.TownMenu;
using TinyNiceVikings.Utility;

namespace TinyNiceVikings.Game.EnemyAttacks.EnemyVehicles;

internal class UnicornBehavior : EnemyVehicleBehaviour
{
	private enum UNICORN_STATE
	{
		IDLE,
		FLY_BY,
		FLY_PAST_DROP_BOMB,
		DYING,
		DEAD
	}

	private int m_CurrentState = 0;

	private bool m_HasAttacked = false;

	private bool m_HasDroppedRock = false;

	private Vector2 m_BombDropDisplacement;

	private new EnemyVehicle m_ParentReference;

	private DualSinOscillator m_DualSinOscillator;

	private Death_BehaviorComponent m_DeathBehaviorComponent;

	private CarpetBomb_BehaviorComponent m_CarpetBombBehaviorComponent;

	private FlyBy_BehaviorComponent m_FlyByBehaviorComponent;

	private ParticleSystemController m_ParticleSystemController;

	private Vector2 m_ParticleSystemDisplacement = new Vector2(-7f, 0f);

	private float m_EndLocationX;

	public UnicornBehavior()
	{
		m_DeathBehaviorComponent = new Death_BehaviorComponent();
		m_FlyByBehaviorComponent = new FlyBy_BehaviorComponent();
		m_CarpetBombBehaviorComponent = new CarpetBomb_BehaviorComponent();
		m_ParticleSystemController = new ParticleSystemController();
		ParticleSystemLoader.LoadTrailParticleSystem(m_ParticleSystemController);
		m_ParticleSystemController.m_ParticleSystem.drawRect = new Rectangle(4, 430, 2, 6);
		m_ParticleSystemController.m_ParticleSystem.vInitialScale.X = 10f;
		m_ParticleSystemController.m_ParticleSystem.vInitialScale.Y = 3f;
		m_ParticleSystemController.m_ParticleSystem.SetDrawOriginNormalize(new Vector2(0.5f, 0.5f));
		m_ParticleSystemController.m_ParticleSystem.lifetime = 1f;
		m_ParticleSystemController.m_ParticleSystem.emissionDirectionXVariance = Tuple.Create(0f, 0f);
		m_ParticleSystemController.m_ParticleSystem.emissionDirectionYVariance = Tuple.Create(0f, 0f);
		m_ParticleSystemController.m_ParticleSystem.emissionForceMagnitudeVariance = Tuple.Create(0f, 0f);
		m_ParticleSystemController.m_ParentReference = null;
		m_ParticleSystemController.m_ParticleSystem.AddTargetColorAtLifeTime(new Vector4(1f, 1f, 1f, 0.3f), 0f);
		m_ParticleSystemController.m_ParticleSystem.AddTargetColorAtLifeTime(new Vector4(1f, 1f, 1f, 0f), m_ParticleSystemController.m_ParticleSystem.lifetime);
		m_DualSinOscillator = new DualSinOscillator((float)Game1.Rnd.Next(20, 50) * 0.01f, (float)Game1.Rnd.Next(20, 50) * 0.01f, SceneData.PixelScale * 3f, SceneData.PixelScale * 3f);
		m_ParentReference = null;
	}

	public void SetDying()
	{
		m_CurrentState = 3;
		m_DeathBehaviorComponent.Initialize(m_ParentReference, 0.5f);
		ObjectData objectData = null;
		objectData = EnemyVehicleData_Getter.GetEnemyVehicleData(ENEMY_VEHICLE_BODY_TYPE.ENEMY_VEHICLE_UNICORN_DEATH);
		if (objectData != null)
		{
			m_ParentReference.LoadVehicle(objectData, _PlayOnlyOnce: true);
		}
		m_ParentReference.m_IsFacingLeft = true;
		m_ParentReference.m_Velocity.X = 0f;
		m_ParentReference.m_Velocity.Y = 100f;
		m_ParentReference.m_Acceleration.X = 0f;
		m_ParentReference.m_Acceleration.Y = 1200f;
		m_ParentReference.SetAlpha(AlphaTargetOnly: true, 0.6f, 1f, 0f);
		m_ParentReference.m_Offset = Vector2.Zero;
		m_ParentReference.AnimationFinished = false;
		m_ParticleSystemController.StopEmission();
		m_ParticleSystemController.m_FlagForDeletion = true;
	}

	public override void InitializeBehavior(EnemyVehicle _Parent, ingame_BoatManager _BoatManager)
	{
		m_TargetIndex = -1;
		m_ParentReference = _Parent;
		m_HasAttacked = false;
		ObjectData enemyVehicleData = EnemyVehicleData_Getter.GetEnemyVehicleData(ENEMY_VEHICLE_BODY_TYPE.ENEMY_VEHICLE_UNICORN_PRE_ATTACK);
		m_ParentReference.LoadVehicle(enemyVehicleData, _PlayOnlyOnce: false);
		m_CurrentState = 1;
		m_FlyByBehaviorComponent.Initialize(m_ParentReference);
		Vector2 vector = RenderMath.TranslateScreenSpaceToWorldSpace(new Vector2(0f, 0f));
		vector.X -= _BoatManager.ingameboatpositioncontroller.boat.GetBoatPositionWithOscillatorOffset().X + (float)m_ParentReference.DrawRect.Width * m_ParentReference.scale;
		m_ParentReference.vLocation.X = vector.X;
		m_ParentReference.vLocation.Y = -0.5f * Sengine.ReferenceScreenRes.Y;
		m_ParentReference.m_IsFacingLeft = false;
		m_ParentReference.m_Velocity.X = 500f;
		m_ParentReference.m_Health = 100f;
		m_ParentReference.SetHelth(ref m_ParentReference.m_Health);
		m_BombDropDisplacement = new Vector2(-10f, 0f) * m_ParentReference.scale;
		m_EndLocationX = (float)(-m_ParentReference.DrawRect.Width) * SceneData.PixelScale + (0f - Sengine.ReferenceScreenRes.X) * 0.5f;
		m_EndLocationX *= Sengine.ScreenRatioUpwardsMultiplier.Y;
		m_ParentReference.AddFireDisplacement(new Vector2(-20f, 10f) * m_ParentReference.scale);
	}

	private void Initialize_UnicornAnimation()
	{
		ObjectData objectData = null;
		objectData = EnemyVehicleData_Getter.GetEnemyVehicleData(ENEMY_VEHICLE_BODY_TYPE.ENEMY_VEHICLE_UNICORN_RUN);
		if (objectData != null)
		{
			m_ParentReference.LoadVehicle(objectData, _PlayOnlyOnce: false);
		}
	}

	private void Initialize_FlyPast(ingame_BoatManager _BoatManager)
	{
		Initialize_UnicornAnimation();
		m_CarpetBombBehaviorComponent.Initialize(m_ParentReference, 1, ENEMY_VEHICLE_TYPE.ENEMY_VEHICLE_UNICORN, _BoatManager.ingameboatpositioncontroller.boat.GetBoatPositionWithOscillatorOffset());
		m_CarpetBombBehaviorComponent.SetDisplacement(m_BombDropDisplacement);
		m_CurrentState = 2;
		m_HasDroppedRock = false;
	}

	private void CheckTargettableByPlayer(Vector2 boatLocation)
	{
		m_ParentReference.FlipTargetable(UtilityFunction.CheckWorldSpacePositionWithinScreenSpace(m_ParentReference.vLocation + boatLocation));
	}

	public override void Update(float _DeltaTime, ingame_BoatManager _BoatManager, EnemyVehicle _ParentVehicle, RevisedCameraManager revisedcamera)
	{
		if (m_ParentReference.m_Health <= 0f && m_CurrentState != 4 && m_CurrentState != 3)
		{
			m_ParentReference.FlipTargetable(Targetable: false);
			SetDying();
		}
		else
		{
			m_DualSinOscillator.UpdateDualSinOscillator(_DeltaTime);
			m_ParentReference.m_Offset = m_DualSinOscillator.CurrentOffset;
			m_ParticleSystemController.m_ParticleSystem.origin = m_ParentReference.GetVehicleLocationWithOffset();
			Vector2 vector = m_ParticleSystemDisplacement * m_ParentReference.scale;
			vector.X *= Sengine.ScreenRatioUpwardsMultiplier.X;
			vector.Y *= Sengine.ScreenRatioUpwardsMultiplier.Y;
			if (!m_ParentReference.m_IsFacingLeft)
			{
				vector.X *= -1f;
			}
			m_ParticleSystemController.m_ParticleSystem.origin += vector;
			m_ParticleSystemController.UpdateController(_DeltaTime);
			if (m_CurrentState != 1)
			{
				CheckTargettableByPlayer(_BoatManager.ingameboatpositioncontroller.boat.BoatPosition);
			}
		}
		if (m_CurrentState != 0)
		{
			if (m_CurrentState == 1)
			{
				if (m_FlyByBehaviorComponent.FinishedBehavior)
				{
					Initialize_FlyPast(_BoatManager);
					m_ParticleSystemController.m_ParticleSystem.vInitialScale.X = 10f;
					m_ParticleSystemController.m_ParticleSystem.vInitialScale.Y = 8f;
					m_ParticleSystemController.m_ParticleSystem.ModifyTargetColor(0, new Vector4(1f, 1f, 1f, 0.5f), 0f);
				}
				else
				{
					m_FlyByBehaviorComponent.UpdateFlyByBehavior(_DeltaTime);
				}
			}
			else if (m_CurrentState == 2)
			{
				if (RenderMath.TranslateWorldSpaceToScreenSpace(m_ParentReference.vLocation + _BoatManager.ingameboatpositioncontroller.boat.GetBoatPositionWithOscillatorOffset()).X <= (float)(-m_ParentReference.DrawRect.Width) * m_ParentReference.scale)
				{
					Initialize_FlyPast(_BoatManager);
				}
				m_CarpetBombBehaviorComponent.UpdateCarpetBomb(_DeltaTime, _BoatManager);
				m_HasAttacked = m_CarpetBombBehaviorComponent.IsAttacking();
			}
			else if (m_CurrentState == 3)
			{
				if (!m_DeathBehaviorComponent.FinishedBehavior)
				{
					m_DeathBehaviorComponent.UpdateDeathBehavior(_DeltaTime);
				}
			}
			else if (m_CurrentState != 4)
			{
			}
		}
		HandleAttacks();
	}

	private void HandleAttacks()
	{
		if (IsAttacking())
		{
			List<Vector2> fireLocations = m_ParentReference.GetFireLocations();
			for (int i = 0; i < fireLocations.Count; i++)
			{
				EnemyProjectileLauncher.LaunchEnemyProjectile(EnemyProjectileType.Unicorn_Rainbow_Vomit, m_ParentReference.GetVehicleLocationWithOffset() + fireLocations[i], IsFiredFromSpecificLocation: true, m_TargetIndex);
			}
		}
	}

	public override void AfterBodyDraw(SpriteBatch _SpriteBatch, Vector2 _Offset, Vector2 _Scale, Vector2 _ParentPosition)
	{
		m_CarpetBombBehaviorComponent.DrawCarpetBomb(_SpriteBatch, _Offset, _Scale);
	}

	public override void BeforeBodyDraw(SpriteBatch _SpriteBatch, Vector2 _Offset, Vector2 _Scale, Vector2 _ParentPosition)
	{
		m_ParticleSystemController.DrawController(_SpriteBatch, AssetContainer.SpriteSheet2, _Offset - m_ParentReference.m_Offset);
		if (!m_HasDroppedRock)
		{
			m_CarpetBombBehaviorComponent.DrawCarpetBomb(_SpriteBatch, _Offset, _Scale);
		}
	}

	public override bool IsAttacking()
	{
		if (m_HasAttacked)
		{
			m_HasAttacked = false;
			m_HasDroppedRock = true;
			return true;
		}
		return false;
	}
}
