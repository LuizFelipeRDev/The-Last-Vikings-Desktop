using Microsoft.Xna.Framework;
using SEngine;
using TinyNiceVikings.Game.EnemyAttacks.EnemyVehicles.VehicleBehavior.NewBehaviors;
using TinyNiceVikings.Game.GameBoat;

namespace TinyNiceVikings.Game.EnemyAttacks.EnemyVehicles.VehicleBehavior.VehicleStates.ActionList;

internal class RiseFromSeaWithSlicing : EnemyVehicleState
{
	private EnemyVehicle m_ParentReference;

	private bool m_UseDelay;

	private bool m_UseLerpForRise;

	private bool m_RiseHasFinished;

	private float m_DelayTimer;

	private int DrawRectHeight;

	private float m_LerpSpeedOut;

	private float m_LerpSpeedIn;

	private float m_LerpTime;

	private float LerpTimerSave;

	private ENEMY_VEHICLE_BODY_TYPE m_VehicleBodyType;

	private EnemyVehicleBehaviorBase m_BaseVehicle;

	public RiseFromSeaWithSlicing(ENEMY_VEHICLE_BODY_TYPE VehicleBodyType, int IntededDrawRectHeight, EnemyVehicleBehaviorBase _BaseVehicle, bool UseDelay, float DelayTimer = 0f)
	{
		m_UseDelay = UseDelay;
		m_UseLerpForRise = false;
		m_DelayTimer = DelayTimer;
		m_LerpSpeedOut = 0f;
		m_LerpSpeedIn = 0f;
		m_LerpTime = 0f;
		DrawRectHeight = IntededDrawRectHeight;
		m_VehicleBodyType = VehicleBodyType;
		m_RiseHasFinished = false;
		m_BaseVehicle = _BaseVehicle;
		LerpTimerSave = DelayTimer;
	}

	public override void StateOnStart(EnemyVehicle parent, ingame_BoatManager _BoatManager)
	{
		m_ParentReference = parent;
		ObjectData enemyVehicleData = EnemyVehicleData_Getter.GetEnemyVehicleData(m_VehicleBodyType);
		m_ParentReference.ForceSTopAndResetToFrameZero();
		m_ParentReference.IsAnimating = true;
		m_ParentReference.LoadVehicle(enemyVehicleData, _PlayOnlyOnce: true);
		m_ParentReference.DrawOrigin = new Vector2(m_ParentReference.DrawRect.Width / 2, m_ParentReference.DrawRect.Height);
		m_ParentReference.vLocation.Y = 0f + (float)DrawRectHeight * m_ParentReference.scale;
		m_ParentReference.IsAnimating = false;
		m_ParentReference.FlipTargetable(Targetable: true);
		m_DelayTimer = LerpTimerSave;
		m_ParentReference.fAlpha = 1f;
		m_ParentReference.fTargetAlpha = 1f;
		m_RiseHasFinished = false;
		m_BehaviorType = BehaviorList.BehaviorType.RiseFromSeaWithSlicing;
	}

	public override void StateOnUpdate(float deltaTime, ingame_BoatManager _BoatManager)
	{
		m_ParentReference.m_Velocity = Vector2.Zero;
		m_ParentReference.UpdateColours(deltaTime);
		if (m_UseLerpForRise)
		{
			LerpMath.LerpFloat(deltaTime, m_LerpSpeedOut, m_LerpSpeedIn, ref m_LerpTime, 0f, ref m_ParentReference.vLocation.Y);
			if (m_ParentReference.vLocation.Y == 0f)
			{
				m_RiseHasFinished = true;
			}
		}
		else
		{
			m_ParentReference.vLocation.Y -= 1f;
			if (m_ParentReference.vLocation.Y <= 0f)
			{
				m_ParentReference.vLocation.Y = 0f;
				m_RiseHasFinished = true;
			}
		}
		if (!m_RiseHasFinished)
		{
			return;
		}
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

	public override void StateOnEnd(EnemyVehicle parent)
	{
		m_LerpTime = LerpTimerSave;
	}

	public void UseLerpForRise(float LerpSpeedOut, float LerpSpeedIn, float LerpTime)
	{
		m_UseLerpForRise = true;
		m_LerpSpeedOut = LerpSpeedOut;
		m_LerpSpeedIn = LerpSpeedIn;
		m_LerpTime = LerpTime;
	}
}
