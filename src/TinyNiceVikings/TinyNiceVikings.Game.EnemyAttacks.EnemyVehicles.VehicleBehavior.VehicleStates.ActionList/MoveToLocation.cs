using System;
using Microsoft.Xna.Framework;
using TinyNiceVikings.Game.EnemyAttacks.EnemyVehicles.VehicleBehavior.NewBehaviors;
using TinyNiceVikings.Game.GameBoat;

namespace TinyNiceVikings.Game.EnemyAttacks.EnemyVehicles.VehicleBehavior.VehicleStates.ActionList;

internal class MoveToLocation : EnemyVehicleState
{
	private EnemyVehicle m_ParentReference;

	private bool m_UseDelay;

	private float m_DelayTimer;

	private float DelayTimerSave;

	private EnemyVehicleBehaviorBase m_BaseVehicle;

	private Vector2 Target;

	private Vector2 Speed;

	public bool MovingAway;

	public MoveToLocation(EnemyVehicleBehaviorBase _Base, Vector2 SpeedToMoveAt, Vector2 PositionToMoveTo, bool UseDelay, float DelayTimer = 0f)
	{
		m_BaseVehicle = _Base;
		m_UseDelay = UseDelay;
		m_DelayTimer = DelayTimer;
		DelayTimerSave = DelayTimer;
		Target = PositionToMoveTo;
		Speed = SpeedToMoveAt;
		MovingAway = false;
		m_BehaviorType = BehaviorList.BehaviorType.MoveToLocation;
	}

	public override void StateOnStart(EnemyVehicle parent, ingame_BoatManager _BoatManager)
	{
		m_ParentReference = parent;
		m_ParentReference.IsAnimating = false;
		Vector2 occupiedSeatLocation = _BoatManager.GetOccupiedSeatLocation(m_ParentReference.TargetIndex);
		if (Target == Vector2.Zero)
		{
			Target = occupiedSeatLocation;
		}
		m_ParentReference.m_Velocity = Speed;
		m_DelayTimer = DelayTimerSave;
		MovingAway = false;
	}

	public override void StateOnUpdate(float deltaTime, ingame_BoatManager _BoatManager)
	{
		if (Math.Abs(Vector2.Distance(m_ParentReference.vLocation, Target)) < (float)m_ParentReference.DrawRect.Width || (m_ParentReference.vLocation.X > Target.X && MovingAway))
		{
			m_ParentReference.m_Velocity = Vector2.Zero;
			m_Finished = true;
		}
	}

	public override void StateOnEnd(EnemyVehicle parent)
	{
	}
}
