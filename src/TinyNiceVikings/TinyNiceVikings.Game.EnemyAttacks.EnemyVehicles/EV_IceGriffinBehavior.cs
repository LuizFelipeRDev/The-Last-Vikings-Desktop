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

internal class EV_IceGriffinBehavior : EnemyVehicleBehaviour
{
	private enum ICEGRIFFIN_STATE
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

	private const int m_CarpetBombTimes = 2;

	private Vector2 m_BombDropDisplacement;

	private Vector2 m_TargetRowerPosition;

	private new EnemyVehicle m_ParentReference;

	private DualSinOscillator m_DualSinOscillator;

	private Death_BehaviorComponent m_DeathBehaviorComponent;

	private BombDrop_BehaviorComponent m_BombDropBehaviorComponent;

	private FlyBy_BehaviorComponent m_FlyByBehaviorComponent;

	public EV_IceGriffinBehavior()
	{
		m_DeathBehaviorComponent = new Death_BehaviorComponent();
		m_BombDropBehaviorComponent = new BombDrop_BehaviorComponent();
		m_FlyByBehaviorComponent = new FlyBy_BehaviorComponent();
		m_DualSinOscillator = new DualSinOscillator((float)Game1.Rnd.Next(20, 50) * 0.01f, (float)Game1.Rnd.Next(20, 50) * 0.01f, SceneData.PixelScale * 3f, SceneData.PixelScale * 3f);
		m_ParentReference = null;
	}

	public void SetDying()
	{
		m_CurrentState = 3;
		m_DeathBehaviorComponent.Initialize(m_ParentReference, 0.5f);
		ObjectData objectData = null;
		objectData = EnemyVehicleData_Getter.GetEnemyVehicleData(ENEMY_VEHICLE_BODY_TYPE.EV_ENEMY_VEHICLE_ICEGRIFFIN_DEATH);
		m_BombDropBehaviorComponent.SetParentDead();
		if (objectData != null)
		{
			m_ParentReference.LoadVehicle(objectData, _PlayOnlyOnce: true);
		}
		m_ParentReference.SetAllColours(1f, 1f, 1f);
		m_ParentReference.m_IsFacingLeft = true;
		m_ParentReference.m_Velocity.X = 0f;
		m_ParentReference.m_Velocity.Y = 0f;
		m_ParentReference.m_Acceleration.X = 0f;
		m_ParentReference.m_Acceleration.Y = 0f;
		m_ParentReference.SetAlpha(AlphaTargetOnly: true, 1f, 1f, 0f);
		m_ParentReference.m_Offset = Vector2.Zero;
		m_ParentReference.AnimationFinished = false;
	}

	public override void InitializeBehavior(EnemyVehicle _Parent, ingame_BoatManager _BoatManager)
	{
		m_TargetIndex = -1;
		m_ParentReference = _Parent;
		m_HasAttacked = false;
		ObjectData enemyVehicleData = EnemyVehicleData_Getter.GetEnemyVehicleData(ENEMY_VEHICLE_BODY_TYPE.EV_ENEMY_VEHICLE_ICEGRIFFIN_PRE_ATTACK);
		m_ParentReference.LoadVehicle(enemyVehicleData, _PlayOnlyOnce: false);
		m_CurrentState = 1;
		m_FlyByBehaviorComponent.Initialize(m_ParentReference);
		Vector2 vector = RenderMath.TranslateScreenSpaceToWorldSpace(new Vector2(0f, 0f));
		vector.X -= _BoatManager.ingameboatpositioncontroller.boat.GetBoatPositionWithOscillatorOffset().X + (float)m_ParentReference.DrawRect.Width * m_ParentReference.scale;
		m_ParentReference.vLocation.X = vector.X;
		m_ParentReference.vLocation.Y = -0.5f * Sengine.ReferenceScreenRes.Y;
		m_ParentReference.m_IsFacingLeft = false;
		m_ParentReference.m_Velocity.X = 500f;
		m_ParentReference.m_Health = 10f;
		m_ParentReference.SetHelth(ref m_ParentReference.m_Health);
		m_BombDropDisplacement = new Vector2(-9f * m_ParentReference.scale, 21f * m_ParentReference.scale);
	}

	private void Initialize_GriffinAnimation()
	{
		ObjectData objectData = null;
		objectData = EnemyVehicleData_Getter.GetEnemyVehicleData(ENEMY_VEHICLE_BODY_TYPE.EV_ENEMY_VEHICLE_ICEGRIFFIN_FLY);
		if (objectData != null)
		{
			m_ParentReference.LoadVehicle(objectData, _PlayOnlyOnce: false);
		}
		m_BombDropBehaviorComponent.Initialize(m_ParentReference, EnemyVehicleData_Getter.GetEnemyVehicleData(ENEMY_VEHICLE_BODY_TYPE.EV_ENEMY_VEHICLE_ICEGRIFFIN_ROCK));
		m_BombDropBehaviorComponent.SetBombDisplacement(m_BombDropDisplacement);
	}

	private void Initialize_FlyPast(ingame_BoatManager _BoatManager)
	{
		Initialize_GriffinAnimation();
		m_BombDropBehaviorComponent.Initialize_Bomb(_BoatManager.ingameboatpositioncontroller.boat.GetBoatPositionWithOscillatorOffset());
		m_ParentReference.ClearFireDisplacement();
		m_ParentReference.AddFireDisplacement(m_BombDropDisplacement);
		m_CurrentState = 2;
		m_TargetRowerPosition = _BoatManager.GetRandomOccupiedSeatLocation(ref m_TargetIndex);
		m_BombDropBehaviorComponent.m_BombDropLocationX = m_TargetRowerPosition.X;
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
				if (m_BombDropBehaviorComponent != null)
				{
					m_BombDropBehaviorComponent.UpdateBombDropBehavior(_DeltaTime);
					if (m_BombDropBehaviorComponent.FinishedBehavior && !m_HasDroppedRock)
					{
						m_HasAttacked = true;
					}
				}
			}
			else if (m_CurrentState == 3)
			{
				if (m_BombDropBehaviorComponent != null)
				{
					m_BombDropBehaviorComponent.UpdateBombDropBehavior(_DeltaTime);
				}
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
				EnemyProjectileLauncher.LaunchEnemyProjectile(EnemyProjectileType.EV_Griffin_IceRock, m_ParentReference.GetVehicleLocationWithOffset() + fireLocations[i], IsFiredFromSpecificLocation: true, m_TargetIndex);
			}
		}
	}

	public override void AfterBodyDraw(SpriteBatch _SpriteBatch, Vector2 _Offset, Vector2 _Scale, Vector2 _ParentPosition)
	{
		if (m_BombDropBehaviorComponent != null)
		{
			m_BombDropBehaviorComponent.DrawBombDropBehavior(_SpriteBatch, _Offset, _Scale);
		}
	}

	public override void BeforeBodyDraw(SpriteBatch _SpriteBatch, Vector2 _Offset, Vector2 _Scale, Vector2 _ParentPosition)
	{
		if (!m_HasDroppedRock && m_BombDropBehaviorComponent != null)
		{
			m_BombDropBehaviorComponent.PreDrawBombDropBehavior(_SpriteBatch, _Offset, _Scale);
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
