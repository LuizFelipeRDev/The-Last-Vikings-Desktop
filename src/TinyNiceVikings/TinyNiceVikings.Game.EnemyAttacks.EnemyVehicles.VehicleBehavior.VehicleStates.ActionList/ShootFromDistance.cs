using Microsoft.Xna.Framework;
using TinyNiceVikings.Game.GameBoat;

namespace TinyNiceVikings.Game.EnemyAttacks.EnemyVehicles.VehicleBehavior.VehicleStates.ActionList;

internal class ShootFromDistance : EnemyVehicleState
{
	private ingame_BoatManager m_BoatManager;

	private EnemyVehicle m_ParentReference;

	private EnemyVehicleBehaviorBase m_BaseVehicle;

	private ENEMY_VEHICLE_BODY_TYPE m_BodyType;

	private Rectangle[] m_RiseAnimation;

	private int ShotCount;

	private int ShotsToFire;

	private int FrameToPauseOn;

	private bool IsFinishedRising;

	private bool CanFire;

	private bool CanPauseAnimation;

	private float DelayTimer;

	private float m_DelayBeforeShooting;

	private float m_DelaySave;

	private Vector2 m_FiringOffset;

	private Vector2 _StartingPos;

	public ShootFromDistance(ingame_BoatManager _BoatManager, ENEMY_VEHICLE_BODY_TYPE _BodyType, EnemyVehicleBehaviorBase _BaseVehicle, int _ShotCount, float DelayBeforeShooting, Vector2 FiringOffset, Vector2 StartingPos, Rectangle[] customeRiseAnimation = null)
	{
		m_BodyType = _BodyType;
		m_BaseVehicle = _BaseVehicle;
		m_BoatManager = _BoatManager;
		m_RiseAnimation = customeRiseAnimation;
		ShotCount = _ShotCount;
		m_DelaySave = DelayBeforeShooting;
		m_FiringOffset = FiringOffset;
		_StartingPos = StartingPos;
	}

	public override void StateOnStart(EnemyVehicle parent, ingame_BoatManager _BoatManager)
	{
		m_DelayBeforeShooting = m_DelaySave;
		m_ParentReference = parent;
		IsFinishedRising = false;
		CanFire = false;
		ShotsToFire = ShotCount;
		m_ParentReference.IsAnimating = true;
		Vector2 randomOccupiedSeatLocation = _BoatManager.GetRandomOccupiedSeatLocation(ref m_BaseVehicle.m_TargetIndex);
		ObjectData enemyVehicleData = EnemyVehicleData_Getter.GetEnemyVehicleData(m_BodyType);
		if (m_RiseAnimation == null)
		{
			m_ParentReference.LoadVehicle(enemyVehicleData, _PlayOnlyOnce: true);
		}
		else
		{
			m_ParentReference.LoadVehicle(enemyVehicleData, _PlayOnlyOnce: true, m_RiseAnimation);
		}
		m_ParentReference.DrawOrigin = new Vector2(m_ParentReference.DrawRect.Width / 2, m_ParentReference.DrawRect.Height);
		DelayTimer = 0.5f;
		m_ParentReference.scale = 1.5f;
		m_ParentReference.vLocation = _StartingPos;
		m_ParentReference.WaterLineForVehicle = (int)m_ParentReference.vLocation.Y;
	}

	public override void StateOnUpdate(float deltaTime, ingame_BoatManager _BoatManager)
	{
		if (CanPauseAnimation && m_ParentReference.Frame == FrameToPauseOn)
		{
			m_ParentReference.IsAnimating = false;
			CanFire = true;
		}
		if (m_ParentReference.AnimationFinished && !IsFinishedRising)
		{
			m_Finished = true;
			IsFinishedRising = true;
			CanFire = false;
		}
		if (!CanFire)
		{
			return;
		}
		if (m_DelayBeforeShooting > 0f)
		{
			m_DelayBeforeShooting -= 1f * deltaTime;
		}
		else
		{
			if (!CanFire)
			{
				return;
			}
			if (ShotsToFire > 0)
			{
				if (DelayTimer > 0f)
				{
					DelayTimer -= 1f * deltaTime;
					return;
				}
				Vector2 occupiedSeatLocation = _BoatManager.GetOccupiedSeatLocation(m_ParentReference.TargetIndex);
				occupiedSeatLocation = m_BoatManager.GetRandomOccupiedSeatLocation(ref m_BaseVehicle.m_TargetIndex);
				m_ParentReference.ClearFireDisplacement();
				m_ParentReference.AddFireDisplacement(m_ParentReference.vLocation + m_FiringOffset);
				m_BaseVehicle.SetHasAttacked(_HasAttacked: true);
				m_BaseVehicle.HandleAttacks(EnemyProjectileType.SerpentShot);
				ShotsToFire--;
				DelayTimer = 0.5f;
			}
			else
			{
				m_ParentReference.IsAnimating = true;
			}
		}
	}

	public void PauseOnFrame(int Frame)
	{
		CanPauseAnimation = true;
		FrameToPauseOn = Frame;
	}

	public override void StateOnEnd(EnemyVehicle parent)
	{
	}
}
