using Microsoft.Xna.Framework;
using SEngine;
using TinyNiceVikings.Game.EnemyAttacks.EnemyVehicles.VehicleBehavior.NewBehaviors;
using TinyNiceVikings.Game.GameBoat;

namespace TinyNiceVikings.Game.EnemyAttacks.EnemyVehicles.VehicleBehavior.VehicleStates.ActionList;

internal class SinkIntoSeaWithSlicing : EnemyVehicleState
{
	private EnemyVehicle m_ParentReference;

	private bool m_UseDelay;

	private bool m_SinkHasFinished;

	private bool UseHeightCancel;

	public bool m_UseLerpForSink;

	private float m_DelayTimer;

	private float DelayTimerSave;

	private int DrawRectHeight;

	private float m_LerpSpeedOut;

	private float m_LerpSpeedIn;

	private float m_LerpTime;

	private float startingY;

	private ENEMY_VEHICLE_BODY_TYPE m_VehicleBodyType;

	private Rectangle RectSave;

	private EnemyVehicleBehaviorBase m_BaseVehicle;

	private Vector2 m_DrawOrg;

	private Rectangle m_SinkRect;

	public SinkIntoSeaWithSlicing(ENEMY_VEHICLE_BODY_TYPE VehicleBodyType, int IntededDrawRectHeight, EnemyVehicleBehaviorBase _Base, bool UseDelay, Vector2 DrawOrg, Rectangle SinkRect, float DelayTimer = 0f, bool _UseHeightCancel = false)
	{
		m_UseDelay = UseDelay;
		m_UseLerpForSink = false;
		m_DelayTimer = DelayTimer;
		m_LerpSpeedOut = 0f;
		m_LerpSpeedIn = 0f;
		m_LerpTime = 0f;
		DelayTimerSave = DelayTimer;
		DrawRectHeight = IntededDrawRectHeight;
		m_VehicleBodyType = VehicleBodyType;
		m_SinkHasFinished = false;
		m_BaseVehicle = _Base;
		m_DrawOrg = DrawOrg;
		m_SinkRect = SinkRect;
		UseHeightCancel = _UseHeightCancel;
	}

	public override void StateOnStart(EnemyVehicle parent, ingame_BoatManager _BoatManager)
	{
		m_ParentReference = parent;
		m_ParentReference.IsAnimating = false;
		if (m_DrawOrg != Vector2.Zero)
		{
			m_ParentReference.DrawOrigin = m_DrawOrg;
		}
		else
		{
			m_ParentReference.DrawOrigin = new Vector2(m_ParentReference.DrawRect.Width / 2, m_ParentReference.DrawRect.Height);
		}
		m_ParentReference.IsAnimating = false;
		m_ParentReference.FlipTargetable(Targetable: true);
		m_ParentReference.m_IsFinishedSlicing = false;
		startingY = m_ParentReference.vLocation.Y;
		RectSave = m_SinkRect;
		m_DelayTimer = DelayTimerSave;
		m_SinkHasFinished = false;
		m_BehaviorType = BehaviorList.BehaviorType.SinkIntoSeaWithSlicing;
	}

	public override void StateOnUpdate(float deltaTime, ingame_BoatManager _BoatManager)
	{
		m_ParentReference.m_Velocity = Vector2.Zero;
		m_ParentReference.UpdateColours(deltaTime);
		if (m_UseLerpForSink)
		{
			LerpMath.LerpFloat(deltaTime, m_LerpSpeedOut, m_LerpSpeedIn, ref m_LerpTime, startingY + (float)m_ParentReference.DrawRect.Height * m_ParentReference.scale / Sengine.ScreenRationReductionMultiplier.Y + m_ParentReference.DrawOrigin.Y, ref m_ParentReference.vLocation.Y);
			if (UseHeightCancel && (double)m_ParentReference.vLocation.Y > (double)m_ParentReference.DrawRect.Height * 0.75)
			{
				m_ParentReference.DrawRect = Rectangle.Empty;
				m_ParentReference.fAlpha = (m_ParentReference.fTargetAlpha = 0f);
				for (int i = 0; i < m_ParentReference.m_vehicleCosmetics.Count; i++)
				{
					m_ParentReference.m_vehicleCosmetics[i].fAlpha = (m_ParentReference.m_vehicleCosmetics[i].fTargetAlpha = 0f);
				}
			}
			if (m_ParentReference.m_IsFinishedSlicing)
			{
				m_SinkHasFinished = true;
			}
		}
		else
		{
			m_ParentReference.vLocation.Y += 1f;
			if (m_ParentReference.m_IsFinishedSlicing)
			{
				m_SinkHasFinished = true;
			}
		}
		if (!m_SinkHasFinished)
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
		for (int i = 0; i < m_ParentReference.m_vehicleCosmetics.Count; i++)
		{
			m_ParentReference.m_vehicleCosmetics[i].fAlpha = (m_ParentReference.m_vehicleCosmetics[i].fTargetAlpha = 1f);
		}
	}

	public void UseLerpForRise(float LerpSpeedOut, float LerpSpeedIn, float LerpTime)
	{
		m_UseLerpForSink = true;
		m_LerpSpeedOut = LerpSpeedOut;
		m_LerpSpeedIn = LerpSpeedIn;
		m_LerpTime = LerpTime;
	}
}
