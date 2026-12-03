using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using SEngine;
using SEngine.Objects;
using TinyNiceVikings.Game.Camera;
using TinyNiceVikings.Game.GameBoat;
using TinyNiceVikings.TownMenu;
using TinyNiceVikings.Utility;

namespace TinyNiceVikings.Game.EnemyAttacks.EnemyVehicles;

internal class PurpleDragonBehaviour : EnemyVehicleBehaviour
{
	private enum DRAGON_STATE
	{
		IDLE,
		FLY_BY,
		CARPET_BOMBING,
		HOVER_ATTACK,
		DYING,
		DEAD
	}

	private int m_CurrentState = 0;

	private bool m_HasFired_FireBall = false;

	private const int m_CarpetBombTimes = 2;

	private new EnemyVehicle m_ParentReference;

	private DualSinOscillator m_DualSinOscillator;

	private FlyBy_BehaviorComponent m_FlyByBehaviorComponent;

	private Death_BehaviorComponent m_DeathBehaviorComponent;

	private HoverAttack_BehaviorComponent m_HoverAttackComponent;

	private HoverAttack_BehaviorComponent m_HoverAttackComponent2;

	private CarpetBomb_BehaviorComponent m_CarpetBombComponent;

	public PurpleDragonBehaviour()
	{
		m_HoverAttackComponent = new HoverAttack_BehaviorComponent();
		m_HoverAttackComponent2 = new HoverAttack_BehaviorComponent();
		m_CarpetBombComponent = new CarpetBomb_BehaviorComponent();
		m_FlyByBehaviorComponent = new FlyBy_BehaviorComponent();
		m_DeathBehaviorComponent = new Death_BehaviorComponent();
		m_DualSinOscillator = new DualSinOscillator((float)Game1.Rnd.Next(20, 50) * 0.01f, (float)Game1.Rnd.Next(20, 50) * 0.01f, SceneData.PixelScale * 3f, SceneData.PixelScale * 3f);
		m_ParentReference = null;
	}

	public void SetDying()
	{
		m_CurrentState = 4;
		m_HoverAttackComponent.HaltBehaviorCompletely();
		m_HoverAttackComponent2.HaltBehaviorCompletely();
		m_DeathBehaviorComponent.Initialize(m_ParentReference, 0.6f);
		ObjectData objectData = null;
		objectData = EnemyVehicleData_Getter.GetEnemyVehicleData(ENEMY_VEHICLE_BODY_TYPE.ENEMY_VEHICLE_PURPLE_DRAGON_DEATH);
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
	}

	public override void InitializeBehavior(EnemyVehicle parent, ingame_BoatManager _BoatManager)
	{
		m_TargetIndex = -1;
		m_ParentReference = parent;
		m_HasFired_FireBall = false;
		parent.m_Health = 60f;
		parent.SetHelth(ref parent.m_Health);
		ObjectData enemyVehicleData = EnemyVehicleData_Getter.GetEnemyVehicleData(ENEMY_VEHICLE_BODY_TYPE.ENEMY_VEHICLE_PURPLE_DRAGON_FLYBY);
		m_ParentReference.LoadVehicle(enemyVehicleData, _PlayOnlyOnce: false);
		m_CurrentState = 1;
		m_FlyByBehaviorComponent.Initialize(m_ParentReference);
		Vector2 vector = RenderMath.TranslateScreenSpaceToWorldSpace(new Vector2(0f, 0f));
		vector.X -= _BoatManager.ingameboatpositioncontroller.boat.GetBoatPositionWithOscillatorOffset().X + (float)m_ParentReference.DrawRect.Width * m_ParentReference.scale;
		m_ParentReference.vLocation.X = vector.X;
		m_ParentReference.vLocation.Y = -0.5f * Sengine.ReferenceScreenRes.Y;
		m_ParentReference.m_IsFacingLeft = false;
		m_ParentReference.m_Velocity.X = 500f;
	}

	private void CheckTargettableByPlayer(Vector2 boatLocation)
	{
		m_ParentReference.FlipTargetable(UtilityFunction.CheckWorldSpacePositionWithinScreenSpace(m_ParentReference.vLocation + boatLocation));
	}

	public override void Update(float deltaTime, ingame_BoatManager _BoatManager, EnemyVehicle _ParentVehicle, RevisedCameraManager revisedcamera)
	{
		if (m_ParentReference.m_Health <= 0f && m_CurrentState != 5 && m_CurrentState != 4)
		{
			SetDying();
		}
		else
		{
			if (m_CurrentState != 1)
			{
				CheckTargettableByPlayer(_BoatManager.ingameboatpositioncontroller.boat.BoatPosition);
			}
			m_DualSinOscillator.UpdateDualSinOscillator(deltaTime);
			m_ParentReference.m_Offset = m_DualSinOscillator.CurrentOffset;
		}
		if (m_CurrentState == 3)
		{
			m_HoverAttackComponent.UpdateHoverAttack(deltaTime);
			m_HoverAttackComponent2.UpdateHoverAttack(deltaTime);
			if (!m_HasFired_FireBall && m_ParentReference.GetFireLocations().Count > 0)
			{
				m_ParentReference.ClearFireDisplacement();
			}
			bool flag = m_HoverAttackComponent.IsAttacking();
			bool flag2 = m_HoverAttackComponent2.IsAttacking();
			m_HasFired_FireBall = flag || flag2;
			if (flag)
			{
				m_ParentReference.AddFireDisplacement(new Vector2(-35f * m_ParentReference.scale, 22f * m_ParentReference.scale));
			}
			if (flag2)
			{
				m_ParentReference.AddFireDisplacement(new Vector2(-37f * m_ParentReference.scale, 13f * m_ParentReference.scale));
			}
		}
		else if (m_CurrentState == 2)
		{
			if (m_CarpetBombComponent.FinishedBehavior)
			{
				m_CurrentState = 3;
				ObjectData enemyVehicleData = EnemyVehicleData_Getter.GetEnemyVehicleData(ENEMY_VEHICLE_BODY_TYPE.ENEMY_VEHICLE_PURPLE_DRAGON_HOVER);
				m_ParentReference.LoadVehicle(enemyVehicleData, _PlayOnlyOnce: false);
				m_ParentReference.ClearFireDisplacement();
				m_HoverAttackComponent.Initialize(m_ParentReference);
				m_HoverAttackComponent.SetDisplacement(new Vector2(-14.5f, 3f) * m_ParentReference.scale);
				m_HoverAttackComponent2.Initialize(m_ParentReference);
				m_HoverAttackComponent2.SetDisplacement(new Vector2(-21f, -4f) * m_ParentReference.scale);
			}
			else
			{
				m_CarpetBombComponent.UpdateCarpetBomb(deltaTime, _BoatManager);
				m_HasFired_FireBall = m_CarpetBombComponent.IsAttacking();
			}
		}
		else if (m_CurrentState == 1)
		{
			if (m_FlyByBehaviorComponent.FinishedBehavior)
			{
				m_CurrentState = 2;
				m_CarpetBombComponent.Initialize(m_ParentReference, 2, m_ParentReference.m_EnemyVehicleType, _BoatManager.ingameboatpositioncontroller.boat.GetBoatPositionWithOscillatorOffset());
				m_CarpetBombComponent.SetDisplacement(new Vector2(-40.5f, 6f) * m_ParentReference.scale);
				ObjectData enemyVehicleData2 = EnemyVehicleData_Getter.GetEnemyVehicleData(ENEMY_VEHICLE_BODY_TYPE.ENEMY_VEHICLE_PURPLE_DRAGON_GLIDING);
				m_ParentReference.LoadVehicle(enemyVehicleData2, _PlayOnlyOnce: false);
				m_ParentReference.ClearFireDisplacement();
				m_ParentReference.AddFireDisplacement(new Vector2(-55f * m_ParentReference.scale, 25f * m_ParentReference.scale));
			}
			else
			{
				m_FlyByBehaviorComponent.UpdateFlyByBehavior(deltaTime);
			}
		}
		else if (m_CurrentState == 4)
		{
			if (!m_DeathBehaviorComponent.FinishedBehavior)
			{
				m_DeathBehaviorComponent.UpdateDeathBehavior(deltaTime);
			}
		}
		else if (m_CurrentState != 5)
		{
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
				EnemyProjectileLauncher.LaunchEnemyProjectile(EnemyProjectileType.Dragon_Purple_Fireball, m_ParentReference.GetVehicleLocationWithOffset() + fireLocations[i], IsFiredFromSpecificLocation: true);
			}
		}
	}

	public override void AfterBodyDraw(SpriteBatch _SpriteBatch, Vector2 _Offset, Vector2 _Scale, Vector2 _ParentPosition)
	{
		if (m_CurrentState == 3)
		{
			m_HoverAttackComponent.DrawHoverAttack(_SpriteBatch, _Offset, _Scale);
			m_HoverAttackComponent2.DrawHoverAttack(_SpriteBatch, _Offset, _Scale);
		}
		else if (m_CurrentState == 2)
		{
			m_CarpetBombComponent.DrawCarpetBomb(_SpriteBatch, _Offset, _Scale);
		}
	}

	public override void BeforeBodyDraw(SpriteBatch _SpriteBatch, Vector2 _Offset, Vector2 _Scale, Vector2 _ParentPosition)
	{
	}

	public override bool IsAttacking()
	{
		if (m_HasFired_FireBall)
		{
			m_HasFired_FireBall = false;
			return true;
		}
		return false;
	}
}
