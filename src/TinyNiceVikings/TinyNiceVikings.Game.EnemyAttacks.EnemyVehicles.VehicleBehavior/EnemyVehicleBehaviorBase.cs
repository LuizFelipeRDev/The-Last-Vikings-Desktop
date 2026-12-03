using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using SEngine.Objects;
using TinyNiceVikings.Game.Camera;
using TinyNiceVikings.Game.GameBoat;
using TinyNiceVikings.Game.GameBoat.BoatArmy.Behavior;
using TinyNiceVikings.Utility;

namespace TinyNiceVikings.Game.EnemyAttacks.EnemyVehicles.VehicleBehavior;

internal class EnemyVehicleBehaviorBase : EnemyVehicleBehaviour
{
	private bool m_HasAttacked = true;

	public Death_BehaviorComponent m_DeathBehaviorComponent;

	private bool m_IsDying = false;

	public List<EnemyVehicleState> m_vehicleBehaviors;

	public List<EnemyVehicle> m_vehicleRiders;

	private FallFromBoatController m_FallFromBoatController = null;

	public DualSinOscillator m_DualSinOscillator;

	public EnemyVehicleStateMachine m_StateMachine;

	public ingame_BoatManager m_BoatManager;

	public EnemyVehicleBehaviorBase m_Base;

	private EnemyVehicle Parent = null;

	public bool CameraIsOut;

	public override void InitializeBehavior(EnemyVehicle parent, ingame_BoatManager _BoatManager)
	{
	}

	public override void Update(float deltaTime, ingame_BoatManager _BoatManager, EnemyVehicle _ParentVehicle, RevisedCameraManager revisedcamera)
	{
	}

	public override void BeforeBodyDraw(SpriteBatch _SpriteBatch, Vector2 _Offset, Vector2 _Scale, Vector2 _ParentPosition)
	{
	}

	public override void AfterBodyDraw(SpriteBatch _SpriteBatch, Vector2 _Offset, Vector2 _Scale, Vector2 _ParentPosition)
	{
	}

	public EnemyVehicleBehaviorBase()
	{
		m_DeathBehaviorComponent = new Death_BehaviorComponent();
		m_vehicleBehaviors = new List<EnemyVehicleState>();
		m_vehicleRiders = new List<EnemyVehicle>();
		m_ParentReference = null;
	}

	public override bool IsAttacking()
	{
		if (m_HasAttacked)
		{
			m_HasAttacked = false;
			return true;
		}
		return false;
	}

	public void SetHasAttacked(bool _HasAttacked)
	{
		m_HasAttacked = _HasAttacked;
	}

	public bool GetHasAttacked()
	{
		return m_HasAttacked;
	}

	public void HandleAttacks(EnemyProjectileType enemyProjectile)
	{
		if (IsAttacking())
		{
			List<Vector2> fireLocations = m_ParentReference.GetFireLocations();
			for (int i = 0; i < fireLocations.Count; i++)
			{
				EnemyProjectileLauncher.LaunchEnemyProjectile(enemyProjectile, m_ParentReference.GetVehicleLocationWithOffset() + fireLocations[i], IsFiredFromSpecificLocation: true, m_TargetIndex);
			}
		}
	}

	public void CheckTargettableByPlayer(Vector2 boatLocation)
	{
		m_ParentReference.FlipTargetable(UtilityFunction.CheckWorldSpacePositionWithinScreenSpace(m_ParentReference.vLocation + boatLocation));
	}

	public void SetDying(ENEMY_VEHICLE_BODY_TYPE enemyDeathAnimation, float FadeOutTime, bool useLauncher)
	{
		m_IsDying = true;
		m_ParentReference.FlipTargetable(Targetable: false);
		m_DeathBehaviorComponent.Initialize(m_ParentReference, FadeOutTime);
		ObjectData objectData = null;
		if (enemyDeathAnimation != ENEMY_VEHICLE_BODY_TYPE.NONE)
		{
			objectData = EnemyVehicleData_Getter.GetEnemyVehicleData(enemyDeathAnimation);
		}
		if (objectData != null)
		{
			m_ParentReference.LoadVehicle(objectData, _PlayOnlyOnce: true);
		}
		if (useLauncher)
		{
			m_ParentReference.m_IsFacingLeft = true;
			m_ParentReference.m_Velocity.X = 0f;
			m_ParentReference.m_Velocity.Y = 100f;
			m_ParentReference.m_Acceleration.X = 0f;
			m_ParentReference.m_Acceleration.Y = 1200f;
			m_ParentReference.SetAlpha(AlphaTargetOnly: true, 0.6f, 1f, 0f);
			m_ParentReference.m_Offset = Vector2.Zero;
		}
		m_ParentReference.AnimationFinished = false;
	}
}
