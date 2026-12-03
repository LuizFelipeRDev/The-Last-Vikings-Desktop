using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using SEngine;
using TinyNiceVikings.Game.GameBoat;
using TinyNiceVikings.TownMenu;
using TinyNiceVikings.Utility;

namespace TinyNiceVikings.Game.EnemyAttacks.EnemyVehicles;

internal class HoverAttack_BehaviorComponent
{
	private enum HOVER_STATE
	{
		IDLE,
		FLY_PAST_VIKING,
		FLY_TO_VIKING_FRONT,
		ATTACK_VIKING
	}

	private EnemyVehicle m_ParentReference;

	private Timer m_FireballCountdown;

	private int m_CurrentState;

	private bool m_HasFired_FireBall = false;

	private float m_MinAttackCountDown = 0.75f;

	private float m_MaxAttackCountDown = 2f;

	private AnimatedGameObject m_FiringAnimation;

	private ObjectData m_FiringAnimationData;

	private Vector2 m_Displacement;

	private bool m_StartedFiring;

	public HoverAttack_BehaviorComponent()
	{
		m_FiringAnimation = new AnimatedGameObject();
		m_FireballCountdown = new Timer();
	}

	public void SetDisplacement(Vector2 _Displacement)
	{
		m_Displacement = _Displacement;
	}

	private void Start_FiringAnimation()
	{
		m_FiringAnimation.SetUpAnimation(m_FiringAnimationData.m_DrawRect, m_FiringAnimationData.m_AnimationFrameCount - 1, StartOnRandomFrame: false, m_FiringAnimationData.m_MinAnimationFrameRate, m_FiringAnimationData.m_MaxAnimationFrameRate, Game1.Rnd);
		m_FiringAnimation.PlayOnlyOnce = true;
		m_FiringAnimation.scale = m_ParentReference.scale;
		m_FiringAnimation.SetDrawOriginToCentre();
		m_FiringAnimation.fAlpha = (m_FiringAnimation.fTargetAlpha = 1f);
		m_StartedFiring = true;
	}

	private void Load_FiringAnimation(ENEMY_VEHICLE_TYPE _EnemyVehicleType)
	{
		switch (_EnemyVehicleType)
		{
		case ENEMY_VEHICLE_TYPE.ENEMY_VEHICLE_DRAGON:
			m_FiringAnimationData = EnemyVehicleData_Getter.GetEnemyVehicleData(ENEMY_VEHICLE_BODY_TYPE.ENEMY_VEHICLE_DRAGON_HOVER_JAW_FIRE);
			break;
		case ENEMY_VEHICLE_TYPE.ENEMY_VEHICLE_PURPLE_DRAGON:
			m_FiringAnimationData = EnemyVehicleData_Getter.GetEnemyVehicleData(ENEMY_VEHICLE_BODY_TYPE.ENEMY_VEHICLE_PURPLE_DRAGON_HOVER_JAW_FIRE);
			break;
		case ENEMY_VEHICLE_TYPE.EV_ENEMY_VEHICLE_FIREBONEDRAGON:
			m_FiringAnimationData = EnemyVehicleData_Getter.GetEnemyVehicleData(ENEMY_VEHICLE_BODY_TYPE.EV_ENEMY_VEHICLE_FIREBONEDRAGON_HOVER_JAW_FIRE);
			break;
		default:
			m_FiringAnimationData = EnemyVehicleData_Getter.GetEnemyVehicleData(ENEMY_VEHICLE_BODY_TYPE.ENEMY_VEHICLE_DRAGON_HOVER_JAW_FIRE);
			m_Displacement = new Vector2(-15.5f, 6f) * m_ParentReference.scale;
			break;
		}
		m_FiringAnimation.fAlpha = (m_FiringAnimation.fTargetAlpha = 0f);
	}

	public void Initialize(EnemyVehicle parent, float _MinAttackCountDown = 0.75f, float _MaxAttackCountDown = 2f)
	{
		m_ParentReference = parent;
		m_MinAttackCountDown = _MinAttackCountDown;
		m_MaxAttackCountDown = _MaxAttackCountDown;
		m_FireballCountdown.InitializeTimer(UtilityFunction.GetRandomFloatRange(m_MinAttackCountDown, m_MaxAttackCountDown));
		m_HasFired_FireBall = false;
		m_CurrentState = 2;
		Initiate_FlyToVikingFront();
		Load_FiringAnimation(m_ParentReference.m_EnemyVehicleType);
		m_Displacement.X *= Sengine.ScreenRatioUpwardsMultiplier.X;
		m_Displacement.Y *= Sengine.ScreenRatioUpwardsMultiplier.Y;
		m_StartedFiring = false;
		m_ParentReference.FlipTargetable(Targetable: true);
	}

	public void Initiate_FlyPast()
	{
		m_ParentReference.vLocation.X = (float)(-m_ParentReference.DrawRect.Width) * SceneData.PixelScale + (0f - Sengine.ReferenceScreenRes.X) * 0.5f;
		m_ParentReference.vLocation.Y = -0.5f * Sengine.ReferenceScreenRes.Y;
		m_ParentReference.m_IsFacingLeft = false;
		m_ParentReference.m_Velocity.X = 3000f;
	}

	public void Initiate_FlyToVikingFront()
	{
		m_ParentReference.vLocation.X = (float)m_ParentReference.DrawRect.Width * SceneData.PixelScale + Sengine.ReferenceScreenRes.X * 1.5f;
		m_ParentReference.vLocation.Y = -0.5f * Sengine.ReferenceScreenRes.Y;
		m_ParentReference.m_IsFacingLeft = true;
		m_CurrentState = 2;
		m_ParentReference.m_Velocity.X = -1000f;
	}

	public void UpdateHoverAttack(float deltaTime)
	{
		if (m_CurrentState == 3)
		{
			if (!m_StartedFiring && !m_HasFired_FireBall)
			{
				int num = m_FireballCountdown.Update(deltaTime);
				if (num > 0)
				{
					m_StartedFiring = true;
					Start_FiringAnimation();
				}
			}
			else
			{
				m_FiringAnimation.vLocation = m_ParentReference.vLocation + m_Displacement;
				m_FiringAnimation.UpdateColours(deltaTime);
				if (m_FiringAnimation.UpdateAnimation(deltaTime))
				{
					m_FiringAnimation.fAlpha = (m_FiringAnimation.fTargetAlpha = 0f);
					m_HasFired_FireBall = true;
					m_FireballCountdown.InitializeTimer(UtilityFunction.GetRandomFloatRange(m_MinAttackCountDown, m_MaxAttackCountDown));
					m_StartedFiring = false;
				}
			}
			float x = RenderMath.TranslateWorldSpaceToScreenSpace(new Vector2(inGameBoatPositionController.CurrentBoatPosition + m_ParentReference.vLocation.X, 0f)).X;
			if (x > Sengine.ReferenceScreenRes.X * 0.9f)
			{
				m_ParentReference.vLocation.X += -200f * deltaTime;
			}
		}
		else if (m_CurrentState == 2)
		{
			if (m_ParentReference.vLocation.X < Sengine.ReferenceScreenRes.X * 0.3f)
			{
				m_ParentReference.m_Velocity.X = 0f;
				m_CurrentState = 3;
			}
		}
		else if (m_CurrentState == 1 && m_ParentReference.vLocation.X > (float)m_ParentReference.DrawRect.Width * SceneData.PixelScale + Sengine.ReferenceScreenRes.X * 1.5f)
		{
			Initiate_FlyToVikingFront();
		}
	}

	public void DrawHoverAttack(SpriteBatch _SpriteBatch, Vector2 _Offset, Vector2 _Scale)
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

	public void HaltBehaviorCompletely()
	{
		m_HasFired_FireBall = false;
		m_FiringAnimation.fAlpha = (m_FiringAnimation.fTargetAlpha = 0f);
		m_FireballCountdown.Freeze = true;
	}
}
