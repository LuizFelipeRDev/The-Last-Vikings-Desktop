using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using SEngine;
using TinyNiceVikings.Game.GameBoat;

namespace TinyNiceVikings.Game.EnemyAttacks.EnemyVehicles;

internal class CarpetBomb_BehaviorComponent
{
	private enum CARPET_BOMB_STATE
	{
		IDLE,
		CARPET_BOMB,
		RESET_CARPET_BOMB
	}

	private int m_CurrentState = 0;

	private int m_StrikeCount;

	private bool m_HasFired_FireBall = false;

	private bool m_StartedFiring;

	private bool m_KeepFiring;

	private bool hasStartedFiring;

	private EnemyVehicle m_ParentReference;

	private Vector2 m_Displacement;

	private AnimatedGameObject m_FiringAnimation;

	private ObjectData m_FiringAnimationData;

	private const float m_FlightSpeed = -400f;

	private const float m_FireTime = 0.75f;

	private const float m_FireDelay = 0.25f;

	private float m_FireDelayTimer = 0f;

	private float m_FireTimer = 0f;

	private float m_FlightHeight = -0.5f * Sengine.ReferenceScreenRes.Y;

	private float m_LeftFiringRange = Sengine.ReferenceScreenRes.X * 0.25f;

	private float m_RightFiringRage = Sengine.ReferenceScreenRes.X * 0.5f;

	public bool FinishedBehavior => m_StrikeCount == 0;

	public CarpetBomb_BehaviorComponent()
	{
		m_FiringAnimation = new AnimatedGameObject();
	}

	public void SetDisplacement(Vector2 _Displacement)
	{
		m_Displacement = _Displacement;
	}

	public void Initiate_CarpetBomb(Vector2 _BoatLocation)
	{
		m_FireDelayTimer = 0f;
		m_FireTimer = 0f;
		Vector2 vector = RenderMath.TranslateScreenSpaceToWorldSpace(new Vector2(Sengine.ReferenceScreenRes.X, 0f));
		vector.X -= _BoatLocation.X - (float)m_ParentReference.DrawRect.Width * m_ParentReference.scale;
		m_ParentReference.vLocation.X = vector.X;
		m_ParentReference.vLocation.Y = m_FlightHeight;
		m_ParentReference.m_IsFacingLeft = true;
		m_ParentReference.m_Velocity.X = -400f;
		m_CurrentState = 1;
		m_KeepFiring = true;
		m_StartedFiring = false;
		m_FiringAnimation.fAlpha = (m_FiringAnimation.fTargetAlpha = 0f);
		CheckPossibleToFireWithRemainingDistance();
		hasStartedFiring = false;
	}

	private void Start_FiringAnimation()
	{
		m_FiringAnimation.SetUpAnimation(m_FiringAnimationData.m_DrawRect, m_FiringAnimationData.m_AnimationFrameCount - 1, StartOnRandomFrame: false, m_FiringAnimationData.m_MinAnimationFrameRate, m_FiringAnimationData.m_MaxAnimationFrameRate, Game1.Rnd);
		m_FiringAnimation.PlayOnlyOnce = true;
		m_FiringAnimation.scale = m_ParentReference.scale;
		m_FiringAnimation.SetDrawOriginToCentre();
		m_FiringAnimation.fAlpha = (m_FiringAnimation.fTargetAlpha = 1f);
		m_StartedFiring = true;
		hasStartedFiring = true;
	}

	private void Load_FiringAnimation(ENEMY_VEHICLE_TYPE _EnemyVehicleType)
	{
		switch (_EnemyVehicleType)
		{
		case ENEMY_VEHICLE_TYPE.ENEMY_VEHICLE_DRAGON:
			m_FiringAnimationData = EnemyVehicleData_Getter.GetEnemyVehicleData(ENEMY_VEHICLE_BODY_TYPE.ENEMY_VEHICLE_DRAGON_GLIDING_JAW_FIRE);
			break;
		case ENEMY_VEHICLE_TYPE.ENEMY_VEHICLE_PURPLE_DRAGON:
			m_FiringAnimationData = EnemyVehicleData_Getter.GetEnemyVehicleData(ENEMY_VEHICLE_BODY_TYPE.ENEMY_VEHICLE_PURPLE_DRAGON_GLIDING_JAW_FIRE);
			break;
		case ENEMY_VEHICLE_TYPE.ENEMY_VEHICLE_UNICORN:
			m_FiringAnimationData = EnemyVehicleData_Getter.GetEnemyVehicleData(ENEMY_VEHICLE_BODY_TYPE.ENEMY_VEHICLE_UNICORN_ATTACK_CHARGE);
			break;
		case ENEMY_VEHICLE_TYPE.EV_ENEMY_VEHICLE_FIREBONEDRAGON:
			m_FiringAnimationData = EnemyVehicleData_Getter.GetEnemyVehicleData(ENEMY_VEHICLE_BODY_TYPE.EV_ENEMY_VEHICLE_FIREBONEDRAGON_GLIDING_JAW_FIRE);
			break;
		default:
			m_FiringAnimationData = EnemyVehicleData_Getter.GetEnemyVehicleData(ENEMY_VEHICLE_BODY_TYPE.ENEMY_VEHICLE_DRAGON_HOVER_JAW_FIRE);
			m_Displacement = new Vector2(-15.5f, 6f) * m_ParentReference.scale;
			break;
		}
		m_FiringAnimation.fAlpha = (m_FiringAnimation.fTargetAlpha = 0f);
	}

	public void Initialize(EnemyVehicle _Parent, int _StrikeCount, ENEMY_VEHICLE_TYPE _EnemyVehicleType, Vector2 _BoatLocation)
	{
		m_StrikeCount = _StrikeCount;
		m_ParentReference = _Parent;
		Load_FiringAnimation(_EnemyVehicleType);
		m_StartedFiring = false;
		Initiate_CarpetBomb(_BoatLocation);
		m_Displacement.X *= Sengine.ScreenRatioUpwardsMultiplier.X;
		m_Displacement.Y *= Sengine.ScreenRatioUpwardsMultiplier.Y;
	}

	private bool CheckDragonWithinFiringRange()
	{
		return m_ParentReference.vLocation.X > m_LeftFiringRange && m_ParentReference.vLocation.X < m_RightFiringRage;
	}

	private void CheckPossibleToFireWithRemainingDistance()
	{
		if (m_ParentReference.vLocation.X < m_LeftFiringRange)
		{
			m_KeepFiring = false;
		}
	}

	public void UpdateCarpetBomb(float _DeltaTime, ingame_BoatManager _BoatManager)
	{
		m_FiringAnimation.UpdateColours(_DeltaTime);
		if (m_CurrentState == 1)
		{
			if (RenderMath.TranslateWorldSpaceToScreenSpace(m_ParentReference.vLocation + _BoatManager.ingameboatpositioncontroller.boat.GetBoatPositionWithOscillatorOffset()).X <= (float)(-m_ParentReference.DrawRect.Width) * m_ParentReference.scale)
			{
				m_StrikeCount--;
				if (m_StrikeCount != 0)
				{
					m_CurrentState = 2;
					m_FireTimer = 0f;
				}
			}
			else if (CheckDragonWithinFiringRange() && m_KeepFiring)
			{
				if (!m_StartedFiring)
				{
					if (m_FireTimer >= 0.75f && m_FiringAnimation.AnimationFinished)
					{
						m_StartedFiring = true;
						m_FireDelayTimer += m_FireTimer - 0.75f;
						m_FireTimer = 0f;
					}
					else
					{
						if (!hasStartedFiring)
						{
							Start_FiringAnimation();
						}
						m_FiringAnimation.UpdateAnimation(_DeltaTime);
						m_FireTimer += _DeltaTime;
					}
				}
				else if (m_StartedFiring && m_ParentReference.vLocation.X < m_LeftFiringRange + (m_RightFiringRage - m_LeftFiringRange) / 2f)
				{
					if (m_FireDelayTimer >= 0.25f)
					{
						m_HasFired_FireBall = true;
						m_StartedFiring = false;
						m_FireTimer += m_FireDelayTimer - 0.25f;
						m_FireDelayTimer = 0f;
						CheckPossibleToFireWithRemainingDistance();
					}
					else
					{
						m_FireDelayTimer += _DeltaTime;
					}
				}
			}
			else
			{
				m_FiringAnimation.fAlpha = (m_FiringAnimation.fTargetAlpha = 0f);
			}
		}
		else if (m_CurrentState == 2)
		{
			Initiate_CarpetBomb(_BoatManager.ingameboatpositioncontroller.boat.GetBoatPositionWithOscillatorOffset());
		}
		m_FiringAnimation.vLocation = m_ParentReference.vLocation + m_Displacement;
	}

	public void DrawCarpetBomb(SpriteBatch _SpriteBatch, Vector2 _Offset, Vector2 _Scale)
	{
		m_FiringAnimation.WorldOffsetDraw(_SpriteBatch, AssetContainer.SpriteSheet2, m_FiringAnimation.vLocation + _Offset, _Scale, 0f);
	}

	public bool IsAttacking()
	{
		if (m_HasFired_FireBall)
		{
			m_HasFired_FireBall = false;
			return true;
		}
		return false;
	}
}
