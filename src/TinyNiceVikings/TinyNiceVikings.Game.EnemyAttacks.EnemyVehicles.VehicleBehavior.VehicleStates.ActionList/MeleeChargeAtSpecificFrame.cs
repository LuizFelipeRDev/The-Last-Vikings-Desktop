using Microsoft.Xna.Framework;
using SEngine;
using TinyNiceVikings.Game.EnemyAttacks.EnemyVehicles.VehicleBehavior.NewBehaviors;
using TinyNiceVikings.Game.GameBoat;

namespace TinyNiceVikings.Game.EnemyAttacks.EnemyVehicles.VehicleBehavior.VehicleStates.ActionList;

internal class MeleeChargeAtSpecificFrame : EnemyVehicleState
{
	private ENEMY_VEHICLE_BODY_TYPE m_VehicleBodyType;

	private EnemyVehicle m_ParentReference;

	private int m_FrameToChargeOn;

	private int m_FrameToHitVikingOn;

	private bool m_UseLerpForCharge;

	private bool IsMovingWithVelocity;

	private bool m_UseDelay;

	private bool CanHit;

	private float m_LerpSpeedOut;

	private float m_LerpSpeedIn;

	private float m_LerpTime;

	private float m_VelocityOfCharge;

	private float m_DelayTimer;

	private float LerpTimerSave;

	private Vector2 TargetPos;

	private EnemyVehicleBehaviorBase m_BaseVehicle;

	private Rectangle[] m_customeAnimation;

	public MeleeChargeAtSpecificFrame(ENEMY_VEHICLE_BODY_TYPE VehicleBodyType, int FrameToChargeOn, int FrameToHitVikingOn, EnemyVehicleBehaviorBase BaseVehicle, bool UseDelay, float DelayTimer = 0f, float VelocityOfCharge = 0f, Rectangle[] customeAttackAnimation = null)
	{
		m_VehicleBodyType = VehicleBodyType;
		m_FrameToChargeOn = FrameToChargeOn;
		m_FrameToHitVikingOn = FrameToHitVikingOn;
		m_UseLerpForCharge = false;
		IsMovingWithVelocity = false;
		m_VelocityOfCharge = VelocityOfCharge;
		m_BaseVehicle = BaseVehicle;
		m_UseDelay = UseDelay;
		m_DelayTimer = DelayTimer;
		LerpTimerSave = DelayTimer;
		m_customeAnimation = customeAttackAnimation;
		m_BehaviorType = BehaviorList.BehaviorType.MeleeChargeAtSpecificFrame;
	}

	public override void StateOnStart(EnemyVehicle parent, ingame_BoatManager _BoatManager)
	{
		ObjectData enemyVehicleData = EnemyVehicleData_Getter.GetEnemyVehicleData(m_VehicleBodyType);
		m_ParentReference = parent;
		m_ParentReference.ForceSTopAndResetToFrameZero();
		m_ParentReference.AnimationFinished = false;
		m_ParentReference.IsAnimating = true;
		if (m_customeAnimation == null)
		{
			m_ParentReference.LoadVehicle(enemyVehicleData, _PlayOnlyOnce: true);
		}
		else
		{
			m_ParentReference.LoadVehicle(enemyVehicleData, _PlayOnlyOnce: true, m_customeAnimation);
		}
		m_ParentReference.DrawOrigin = new Vector2(185f, m_ParentReference.DrawRect.Height);
		Vector2 occupiedSeatLocation = _BoatManager.GetOccupiedSeatLocation(m_ParentReference.TargetIndex);
		TargetPos = occupiedSeatLocation;
		m_DelayTimer = LerpTimerSave;
		CanHit = true;
	}

	public override void StateOnUpdate(float deltaTime, ingame_BoatManager _BoatManager)
	{
		m_ParentReference.UpdateAnimation(deltaTime);
		m_ParentReference.UpdateColours(deltaTime);
		if (m_ParentReference.AnimationFinished)
		{
			if (m_UseDelay)
			{
				if (m_DelayTimer > 0f)
				{
					m_DelayTimer -= 1f * deltaTime;
				}
				else
				{
					m_Finished = true;
				}
			}
			else
			{
				m_Finished = true;
			}
		}
		if (m_ParentReference.Frame == m_FrameToChargeOn)
		{
			Vector2 occupiedSeatLocation = _BoatManager.GetOccupiedSeatLocation(m_ParentReference.TargetIndex);
			if (m_UseLerpForCharge)
			{
				LerpMath.LerpFloat(deltaTime, m_LerpSpeedOut, m_LerpSpeedIn, ref m_LerpTime, occupiedSeatLocation.X, ref m_ParentReference.vLocation.X);
			}
			else
			{
				m_ParentReference.m_Velocity.X = m_VelocityOfCharge;
				IsMovingWithVelocity = true;
			}
		}
		if (IsMovingWithVelocity && Vector2.Distance(m_ParentReference.vLocation, TargetPos) <= (float)(m_ParentReference.DrawRect.Width / 2))
		{
			m_ParentReference.m_Velocity = Vector2.Zero;
		}
		if (m_ParentReference.Frame == m_FrameToHitVikingOn && CanHit)
		{
			Vector2 occupiedSeatLocation2 = _BoatManager.GetOccupiedSeatLocation(m_ParentReference.TargetIndex);
			m_BaseVehicle.SetHasAttacked(_HasAttacked: true);
			m_ParentReference.ClearFireDisplacement();
			m_ParentReference.AddFireDisplacement(occupiedSeatLocation2);
			CanHit = false;
			m_BaseVehicle.HandleAttacks(EnemyProjectileType.Melee);
		}
	}

	public override void StateOnEnd(EnemyVehicle parent)
	{
		m_LerpTime = LerpTimerSave;
	}

	public void UseLerpForMelee(float LerpSpeedOut, float LerpSpeedIn, float LerpTime)
	{
		m_UseLerpForCharge = true;
		m_LerpSpeedOut = LerpSpeedOut;
		m_LerpSpeedIn = LerpSpeedIn;
		m_LerpTime = LerpTime;
	}
}
