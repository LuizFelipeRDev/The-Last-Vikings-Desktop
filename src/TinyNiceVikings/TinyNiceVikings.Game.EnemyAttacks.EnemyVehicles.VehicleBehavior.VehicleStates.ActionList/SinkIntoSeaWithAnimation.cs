using Microsoft.Xna.Framework;
using TinyNiceVikings.Game.EnemyAttacks.EnemyVehicles.VehicleBehavior.NewBehaviors;
using TinyNiceVikings.Game.GameBoat;

namespace TinyNiceVikings.Game.EnemyAttacks.EnemyVehicles.VehicleBehavior.VehicleStates.ActionList;

internal class SinkIntoSeaWithAnimation : EnemyVehicleState
{
	private EnemyVehicle m_ParentReference;

	private ENEMY_VEHICLE_BODY_TYPE m_VehicleBodyType;

	private bool m_UseDelay;

	private float m_DelayTimer;

	private Rectangle[] m_customeAnimation;

	private EnemyVehicleBehaviorBase m_BaseVehicle;

	public SinkIntoSeaWithAnimation(ENEMY_VEHICLE_BODY_TYPE VehicleBodyType, EnemyVehicle _ParentReference, EnemyVehicleBehaviorBase _Base, bool UseDelay, float DelayTimer = 0f, Rectangle[] customeSinkAnimation = null)
	{
		m_VehicleBodyType = VehicleBodyType;
		m_UseDelay = UseDelay;
		m_DelayTimer = DelayTimer;
		m_customeAnimation = customeSinkAnimation;
		m_BaseVehicle = _Base;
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
		m_ParentReference.IsAnimating = true;
		m_ParentReference.DrawOrigin = new Vector2(m_ParentReference.DrawRect.Width / 2, m_ParentReference.DrawRect.Height);
		m_BehaviorType = BehaviorList.BehaviorType.SinkIntoSeaWithAnimation;
	}

	public override void StateOnUpdate(float deltaTime, ingame_BoatManager _BoatManager)
	{
		m_ParentReference.UpdateAnimation(deltaTime);
		m_ParentReference.UpdateColours(deltaTime);
		if (!m_ParentReference.AnimationFinished)
		{
			return;
		}
		m_ParentReference.FlipTargetable(Targetable: false);
		if (m_UseDelay)
		{
			if (m_DelayTimer > 0f)
			{
				m_DelayTimer -= 1f * deltaTime;
				return;
			}
			m_Finished = true;
			m_ParentReference.fAlpha = 0f;
		}
		else
		{
			m_Finished = true;
			m_ParentReference.fAlpha = 0f;
		}
	}

	public override void StateOnEnd(EnemyVehicle parent)
	{
	}
}
