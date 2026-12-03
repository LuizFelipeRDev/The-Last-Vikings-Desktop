using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using SEngine;
using TinyNiceVikings.Game.Camera;
using TinyNiceVikings.Game.GameBoat;
using TinyNiceVikings.TownMenu;
using TinyNiceVikings.Utility;

namespace TinyNiceVikings.Game.EnemyAttacks.EnemyVehicles;

internal class KrakenTentacleBehaviour : EnemyVehicleBehaviour
{
	private enum TENTACLE_STATE
	{
		IDLE,
		ATTACK_DELAY,
		ATTACK,
		HIDE_IN_SEA,
		APPEAR_FROM_SEA,
		APPEAR_DELAY,
		SWIM_UP,
		DYING,
		DEAD
	}

	private int m_CurrentState = 0;

	private bool m_HasAttacked = false;

	public float m_AttackDelayTimer = 0f;

	public float m_AppearDelayTimer = 0f;

	private const float m_MinAttackDelay = 2f;

	private const float m_MaxAttackDelay = 4f;

	private const float m_MinAppearDelay = 3f;

	private const float m_MaxAppearDelay = 3.5f;

	public Vector2 m_TargetRowerPosition = Vector2.Zero;

	private Vector2 m_Displacement = new Vector2(200f, -75f);

	private Vector2 m_SwipeDisplacementOffset = new Vector2(-8f, 0f);

	private Vector2 m_DeathDisplacementOffset = new Vector2(12f, 0f);

	private Vector2 m_DisappearDisplacementOffset = new Vector2(8f, 0f);

	private Vector2 m_SwimUpDisplacementOffset = new Vector2(0f, 31f);

	private float m_OscillationTimer = 0f;

	private const float m_OscillationMultiplier = 3f;

	private int m_AttackCount = -1;

	private bool m_PreventMultipleAttack = false;

	private new EnemyVehicle m_ParentReference;

	private Death_BehaviorComponent m_DeathBehaviorComponent;

	private AwaitAnimation_BehaviorComponent m_AwaitAnimationComponent;

	private MeleeAttack_BehaviorComponent m_MeleeAttackComponent;

	private SwimUp_BehaviorComponent m_SwimUpComponent;

	public KrakenTentacleBehaviour()
	{
		m_MeleeAttackComponent = new MeleeAttack_BehaviorComponent();
		m_AwaitAnimationComponent = new AwaitAnimation_BehaviorComponent();
		m_DeathBehaviorComponent = new Death_BehaviorComponent();
		m_SwimUpComponent = new SwimUp_BehaviorComponent();
		m_SwipeDisplacementOffset.X *= Sengine.ScreenRatioUpwardsMultiplier.X;
		m_SwipeDisplacementOffset.Y *= Sengine.ScreenRatioUpwardsMultiplier.Y;
		m_DeathDisplacementOffset.X *= Sengine.ScreenRatioUpwardsMultiplier.X;
		m_DeathDisplacementOffset.Y *= Sengine.ScreenRatioUpwardsMultiplier.Y;
		m_DisappearDisplacementOffset.X *= Sengine.ScreenRatioUpwardsMultiplier.X;
		m_DisappearDisplacementOffset.Y *= Sengine.ScreenRatioUpwardsMultiplier.Y;
		m_ParentReference = null;
		m_AttackCount = -1;
	}

	public void SetDying()
	{
		if (m_CurrentState == 2)
		{
			m_ParentReference.vLocation -= m_SwipeDisplacementOffset * m_ParentReference.scale;
		}
		m_ParentReference.FlipTargetable(Targetable: false);
		m_DeathBehaviorComponent.Initialize(m_ParentReference, 0.5f);
		ObjectData objectData = null;
		objectData = EnemyVehicleData_Getter.GetEnemyVehicleData(ENEMY_VEHICLE_BODY_TYPE.ENEMY_VEHICLE_KRAKEN_TENTACLE_DEATH);
		if (objectData != null)
		{
			m_ParentReference.LoadVehicle(objectData, _PlayOnlyOnce: true);
		}
		m_ParentReference.AnimationFinished = false;
		m_ParentReference.vLocation += m_DeathDisplacementOffset * m_ParentReference.scale;
		m_CurrentState = 7;
	}

	private void SetRandomAttackDelay()
	{
		m_AttackDelayTimer = UtilityFunction.GetRandomFloatRange(2f, 4f);
	}

	private void SetRandomAppearDelay()
	{
		m_AppearDelayTimer = UtilityFunction.GetRandomFloatRange(3f, 3.5f);
	}

	public void SetAttackCount(int _AttackCount)
	{
		m_AttackCount = _AttackCount;
	}

	public override void InitializeBehavior(EnemyVehicle parent, ingame_BoatManager _BoatManager)
	{
		m_OscillationTimer = 0f;
		m_TargetIndex = -1;
		m_AppearDelayTimer = 0f;
		m_AttackDelayTimer = 0f;
		m_ParentReference = parent;
		m_HasAttacked = false;
		m_ParentReference.FlipTargetable(Targetable: false);
		m_ParentReference.m_Health = 70f;
		m_ParentReference.SetHelth(ref m_ParentReference.m_Health);
		m_ParentReference.scale = SceneData.PixelScale;
	}

	private void Initiate_SwimUp(ingame_BoatManager _BoatManager)
	{
		m_CurrentState = 6;
		if (m_SwimUpComponent != null)
		{
			m_TargetRowerPosition = _BoatManager.GetRandomOccupiedSeatLocation(ref m_TargetIndex);
			Vector2 vector = m_TargetRowerPosition + m_Displacement;
			m_ParentReference.vLocation.Y = vector.Y;
			Vector2 vector2 = RenderMath.TranslateScreenSpaceToWorldSpace(new Vector2(Sengine.ReferenceScreenRes.X, 0f));
			vector2.X -= _BoatManager.ingameboatpositioncontroller.boat.GetBoatPositionWithOscillatorOffset().X - (float)m_ParentReference.DrawRect.Width * m_ParentReference.scale;
			m_ParentReference.vLocation.X = vector2.X;
			m_ParentReference.m_Velocity.X = -200f;
			m_SwimUpComponent.Initialize(m_ParentReference, vector.X, 0.5f);
		}
	}

	private void Initiate_AppearFromSea(ingame_BoatManager _BoatManager)
	{
		if (m_TargetIndex == -1)
		{
			m_TargetRowerPosition = _BoatManager.GetRandomOccupiedSeatLocation(ref m_TargetIndex);
			m_ParentReference.vLocation = m_TargetRowerPosition + m_Displacement;
		}
		m_AwaitAnimationComponent.Initialize(m_ParentReference, EnemyVehicleData_Getter.GetEnemyVehicleData(ENEMY_VEHICLE_BODY_TYPE.ENEMY_VEHICLE_KRAKEN_TENTACLE_APPEAR));
		m_CurrentState = 4;
		m_ParentReference.FlipTargetable(Targetable: true);
		m_ParentReference.AnimationFinished = false;
		m_ParentReference.m_IsFacingLeft = true;
		m_ParentReference.m_Velocity.X = 0f;
		m_ParentReference.m_Velocity.Y = 0f;
		m_ParentReference.m_Acceleration.X = 0f;
		m_ParentReference.m_Acceleration.Y = 0f;
		m_ParentReference.fAlpha = (m_ParentReference.fTargetAlpha = 1f);
		m_SwimUpComponent.m_CrossFadeObject.m_AnimatedGameObject1.fAlpha = (m_SwimUpComponent.m_CrossFadeObject.m_AnimatedGameObject1.fTargetAlpha = 0.75f);
		m_SwimUpComponent.m_CrossFadeObject.m_AnimatedGameObject2.fAlpha = (m_SwimUpComponent.m_CrossFadeObject.m_AnimatedGameObject2.fTargetAlpha = 0.75f);
		m_SwimUpComponent.m_BubbleAnimation.fAlpha = (m_SwimUpComponent.m_BubbleAnimation.fTargetAlpha = 1f);
		m_PreventMultipleAttack = false;
	}

	private void ReadyForAttack()
	{
		SetRandomAttackDelay();
		m_CurrentState = 1;
		ObjectData enemyVehicleData = EnemyVehicleData_Getter.GetEnemyVehicleData(ENEMY_VEHICLE_BODY_TYPE.ENEMY_VEHICLE_KRAKEN_TENTACLE);
		m_ParentReference.LoadVehicle(enemyVehicleData, _PlayOnlyOnce: false);
	}

	private void PrepareToHide()
	{
		m_CurrentState = 3;
		m_AwaitAnimationComponent.Initialize(m_ParentReference, EnemyVehicleData_Getter.GetEnemyVehicleData(ENEMY_VEHICLE_BODY_TYPE.ENEMY_VEHICLE_KRAKEN_TENTACLE_DISAPPEAR));
		m_ParentReference.FlipTargetable(Targetable: false);
		m_ParentReference.AnimationFinished = false;
		m_ParentReference.vLocation += m_DisappearDisplacementOffset * m_ParentReference.scale;
	}

	public override void Update(float deltaTime, ingame_BoatManager _BoatManager, EnemyVehicle _ParentVehicle, RevisedCameraManager revisedcamera)
	{
		if (m_ParentReference.m_Health <= 0f && m_CurrentState != 8 && m_CurrentState != 7)
		{
			SetDying();
		}
		else
		{
			m_SwimUpComponent.UpdateSwimUpBehavior(deltaTime);
			m_ParentReference.m_Offset.X = 3f * SinOscillator.OscillateWithSin(ref m_OscillationTimer, 1f, deltaTime);
		}
		if (m_CurrentState == 0)
		{
			Initiate_SwimUp(_BoatManager);
		}
		else if (m_CurrentState == 6)
		{
			if (m_SwimUpComponent.FinishedBehavior)
			{
				Initiate_AppearFromSea(_BoatManager);
			}
		}
		else if (m_CurrentState == 4)
		{
			if (m_AwaitAnimationComponent.FinishedBehavior)
			{
				ReadyForAttack();
			}
			else
			{
				m_AwaitAnimationComponent.UpdateAwaitAnimationBehavior(deltaTime);
			}
		}
		else if (m_CurrentState == 1)
		{
			if (m_AttackDelayTimer <= 0f)
			{
				if (m_AttackCount == 0)
				{
					PrepareToHide();
					return;
				}
				m_CurrentState = 2;
				m_MeleeAttackComponent.Initialize(m_ParentReference);
				m_ParentReference.vLocation += m_SwipeDisplacementOffset * m_ParentReference.scale;
				m_ParentReference.AnimationFinished = false;
			}
			else
			{
				m_AttackDelayTimer -= deltaTime;
			}
		}
		else if (m_CurrentState == 2)
		{
			if (m_MeleeAttackComponent.FinishedBehavior)
			{
				if (m_AttackCount > 0)
				{
					m_AttackCount--;
					m_ParentReference.vLocation -= m_SwipeDisplacementOffset * m_ParentReference.scale;
				}
				PrepareToHide();
			}
			else if (m_MeleeAttackComponent.UpdateMeleeAttackBehavior(deltaTime) && !m_PreventMultipleAttack)
			{
				m_PreventMultipleAttack = true;
				m_HasAttacked = true;
			}
		}
		else if (m_CurrentState == 3)
		{
			if (m_AwaitAnimationComponent.FinishedBehavior)
			{
				SetRandomAppearDelay();
				m_ParentReference.FlipTargetable(Targetable: false);
				m_CurrentState = 5;
				m_ParentReference.fAlpha = (m_ParentReference.fTargetAlpha = 0f);
			}
			else
			{
				m_AwaitAnimationComponent.UpdateAwaitAnimationBehavior(deltaTime);
			}
		}
		else if (m_CurrentState == 5)
		{
			if (m_AppearDelayTimer <= 0f)
			{
				Initiate_AppearFromSea(_BoatManager);
			}
			else
			{
				m_AppearDelayTimer -= deltaTime;
			}
		}
		else if (m_CurrentState == 7)
		{
			if (m_DeathBehaviorComponent.FinishedBehavior)
			{
				m_ParentReference.fAlpha = (m_ParentReference.fTargetAlpha = 0f);
			}
			else
			{
				m_DeathBehaviorComponent.UpdateDeathBehavior(deltaTime);
			}
		}
		else if (m_CurrentState != 8)
		{
		}
	}

	public override void AfterBodyDraw(SpriteBatch _SpriteBatch, Vector2 _Offset, Vector2 _Scale, Vector2 _ParentPosition)
	{
	}

	public override void BeforeBodyDraw(SpriteBatch _SpriteBatch, Vector2 _Offset, Vector2 _Scale, Vector2 _ParentPosition)
	{
		m_SwimUpComponent.DrawSwimUpBehavior(_SpriteBatch, _Offset + m_SwimUpDisplacementOffset * m_ParentReference.scale);
	}

	public override bool IsAttacking()
	{
		if (m_HasAttacked)
		{
			m_HasAttacked = false;
			return true;
		}
		return false;
	}
}
