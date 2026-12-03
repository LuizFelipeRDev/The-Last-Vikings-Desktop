using Microsoft.Xna.Framework;
using TinyNiceVikings.Game.EnemyAttacks.EnemyVehicles.VehicleBehavior.NewBehaviors;
using TinyNiceVikings.Game.GameBoat;

namespace TinyNiceVikings.Game.EnemyAttacks.EnemyVehicles.VehicleBehavior.VehicleStates.ActionList;

internal class RiseFromSeaWithAnimation : EnemyVehicleState
{
	private EnemyVehicle m_ParentReference;

	private ENEMY_VEHICLE_BODY_TYPE m_VehicleBodyType;

	private bool m_UseDelay;

	private float m_DelayTimer;

	private float DelayTimerSave;

	private Rectangle[] m_customeAnimation;

	private EnemyVehicleBehaviorBase m_BaseVehicle;

	public RiseFromSeaWithAnimation(ENEMY_VEHICLE_BODY_TYPE VehicleBodyType, EnemyVehicleBehaviorBase _BaseVehicle, bool UseDelay, float DelayTimer = 0f, Rectangle[] customeRiseAnimation = null)
	{
		m_VehicleBodyType = VehicleBodyType;
		m_UseDelay = UseDelay;
		m_DelayTimer = DelayTimer;
		DelayTimerSave = DelayTimer;
		m_customeAnimation = customeRiseAnimation;
		m_BaseVehicle = _BaseVehicle;
		m_BehaviorType = BehaviorList.BehaviorType.RiseFromSeaWithAnimation;
	}

	public override void StateOnStart(EnemyVehicle parent, ingame_BoatManager _BoatManager)
	{
		ObjectData enemyVehicleData = EnemyVehicleData_Getter.GetEnemyVehicleData(m_VehicleBodyType);
		m_ParentReference = parent;
		m_ParentReference.vLocation.Y = 0f;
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
		m_ParentReference.DrawOrigin = new Vector2(139f, m_ParentReference.DrawRect.Height);
		m_ParentReference.FlipTargetable(Targetable: true);
		m_ParentReference.fAlpha = (m_ParentReference.fTargetAlpha = 1f);
		m_DelayTimer = DelayTimerSave;
		m_ParentReference.WaterLineForVehicle = (int)m_ParentReference.vLocation.Y;
	}

	public override void StateOnUpdate(float deltaTime, ingame_BoatManager _BoatManager)
	{
		m_ParentReference.UpdateAnimation(deltaTime);
		m_ParentReference.UpdateColours(deltaTime);
		if (!m_ParentReference.AnimationFinished)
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
	}
}
