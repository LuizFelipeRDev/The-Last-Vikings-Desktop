using Microsoft.Xna.Framework;
using TinyNiceVikings.Game.EnemyAttacks.EnemyVehicles.VehicleBehavior.NewBehaviors;
using TinyNiceVikings.Game.GameBoat;

namespace TinyNiceVikings.Game.EnemyAttacks.EnemyVehicles.VehicleBehavior.VehicleStates.ActionList;

internal class MeleePrepAndFinish : EnemyVehicleState
{
	private EnemyVehicle m_ParentReference;

	private bool m_UseDelay;

	private bool CanStartDelay;

	private float m_DelayTimer;

	private float SaveDelayTime;

	private ENEMY_VEHICLE_BODY_TYPE m_VehicleBodyType;

	private bool m_AnimationWillAttack;

	private int m_FrameToAttackOn;

	private EnemyVehicleBehaviorBase m_BaseVehicle;

	private Rectangle[] m_AnimationToPlay;

	private Vector2 m_DrawOrg;

	private bool CanFire;

	public MeleePrepAndFinish(ENEMY_VEHICLE_BODY_TYPE VehicleBodyType, EnemyVehicleBehaviorBase _BaseVehicle, Vector2 DrawOrg, BehaviorList.BehaviorType WhichState, Rectangle[] AnimationToPlay = null, bool AnimationWillAttack = false, int FrameToAttackOn = 0, bool UseDelay = false, float DelayTimer = 0f)
	{
		m_VehicleBodyType = VehicleBodyType;
		m_BaseVehicle = _BaseVehicle;
		CanStartDelay = false;
		m_AnimationWillAttack = AnimationWillAttack;
		m_FrameToAttackOn = FrameToAttackOn;
		m_DelayTimer = DelayTimer;
		m_UseDelay = UseDelay;
		m_AnimationToPlay = AnimationToPlay;
		SaveDelayTime = DelayTimer;
		m_DrawOrg = DrawOrg;
		m_BehaviorType = WhichState;
	}

	public override void StateOnStart(EnemyVehicle parent, ingame_BoatManager _BoatManager)
	{
		m_ParentReference = parent;
		ObjectData enemyVehicleData = EnemyVehicleData_Getter.GetEnemyVehicleData(m_VehicleBodyType);
		m_ParentReference.ForceSTopAndResetToFrameZero();
		m_ParentReference.IsAnimating = true;
		if (m_AnimationToPlay == null)
		{
			m_ParentReference.LoadVehicle(enemyVehicleData, _PlayOnlyOnce: true);
		}
		else
		{
			m_ParentReference.LoadVehicle(enemyVehicleData, _PlayOnlyOnce: true, m_AnimationToPlay);
		}
		if (m_DrawOrg == Vector2.Zero)
		{
			m_ParentReference.DrawOrigin = new Vector2(m_ParentReference.DrawRect.Width / 2, m_ParentReference.DrawRect.Height);
		}
		else
		{
			m_ParentReference.DrawOrigin = m_DrawOrg;
		}
		m_ParentReference.IsAnimating = true;
		m_ParentReference.AnimationFinished = false;
		m_DelayTimer = SaveDelayTime;
		CanStartDelay = false;
		CanFire = true;
	}

	public override void StateOnUpdate(float deltaTime, ingame_BoatManager _BoatManager)
	{
		if (m_ParentReference.AnimationFinished)
		{
			CanStartDelay = true;
		}
		if (m_AnimationWillAttack && m_ParentReference.Frame == m_FrameToAttackOn && CanFire)
		{
			m_BaseVehicle.SetHasAttacked(_HasAttacked: true);
			m_ParentReference.ClearFireDisplacement();
			Vector2 occupiedSeatLocation = _BoatManager.GetOccupiedSeatLocation(m_ParentReference.TargetIndex);
			m_ParentReference.AddFireDisplacement(occupiedSeatLocation);
			m_BaseVehicle.HandleAttacks(EnemyProjectileType.Melee);
			CanFire = false;
		}
		if (!CanStartDelay)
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
