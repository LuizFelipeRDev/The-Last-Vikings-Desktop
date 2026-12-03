using System;
using Microsoft.Xna.Framework;
using SEngine;
using TinyNiceVikings.Game.EnemyAttacks.EnemyVehicles.VehicleBehavior.NewBehaviors;
using TinyNiceVikings.Game.GameBoat;

namespace TinyNiceVikings.Game.EnemyAttacks.EnemyVehicles.VehicleBehavior.VehicleStates.ActionList;

internal class SwimUpToLocation : EnemyVehicleState
{
	public SharedSwimUpBehavior m_SwimUp;

	private EnemyVehicle m_ParentReference;

	private Vector2 m_DrawOffset;

	private Vector2 m_BuddleOffset;

	private Vector2 m_TargetLocation;

	private int m_TargetPositionByIndex;

	private EnemyVehicleBehaviorBase m_BaseVehicle;

	private float DelayTimer;

	private float SaveDelayTimer;

	private bool UseDelay;

	private Vector2 RiseLocation;

	public SwimUpToLocation(Vector2 DrawOffset, Vector2 BubbleOffset, ingame_BoatManager _BoatManager, int TargetPositionByIndex, EnemyVehicleBehaviorBase _Base, float _DelayTimer, bool _UseDelay)
	{
		m_DrawOffset = DrawOffset;
		m_BuddleOffset = BubbleOffset;
		m_TargetPositionByIndex = TargetPositionByIndex;
		m_BaseVehicle = _Base;
		DelayTimer = _DelayTimer;
		SaveDelayTimer = _DelayTimer;
		UseDelay = _UseDelay;
	}

	public override void StateOnStart(EnemyVehicle parent, ingame_BoatManager _BoatManager)
	{
		m_SwimUp = new SharedSwimUpBehavior();
		m_ParentReference = parent;
		m_ParentReference.vLocation.X = 1000f;
		m_ParentReference.m_Velocity.X = -200f;
		if (m_TargetPositionByIndex == 0)
		{
			m_TargetLocation = _BoatManager.GetRandomOccupiedSeatLocation(ref m_BaseVehicle.m_TargetIndex);
			m_TargetLocation.X += m_ParentReference.DrawRect.Width;
		}
		else if (m_TargetPositionByIndex == 1)
		{
			Vector2 vector = RenderMath.TranslateWorldSpaceToScreenSpace(_BoatManager.ingameboatpositioncontroller.boat.BoatPosition);
			m_TargetLocation = _BoatManager.GetRandomOccupiedSeatLocation(ref m_BaseVehicle.m_TargetIndex);
			float num = Math.Abs(m_TargetLocation.X - vector.X);
			m_TargetLocation.X += num + 200f;
		}
		if (RiseLocation != Vector2.Zero)
		{
			m_ParentReference.vLocation = RiseLocation;
		}
		else
		{
			RiseLocation = m_TargetLocation;
		}
		m_ParentReference.vLocation.Y = 0f;
		m_SwimUp.Initialize(m_ParentReference, m_TargetLocation.X, 0.5f, UseOffset: true, m_DrawOffset, m_BuddleOffset, WhenFinishedKeepAndGrowShadow: true);
		DelayTimer = SaveDelayTimer;
		m_BehaviorType = BehaviorList.BehaviorType.UnderSea;
	}

	public override void StateOnUpdate(float deltaTime, ingame_BoatManager _BoatManager)
	{
		if (!m_SwimUp.FinishedBehavior)
		{
			return;
		}
		m_ParentReference.m_Velocity = Vector2.Zero;
		if (UseDelay)
		{
			if (DelayTimer > 0f)
			{
				DelayTimer -= 1f * deltaTime;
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

	public override void StateOnEnd(EnemyVehicle parent)
	{
	}
}
