using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using SEngine;
using TinyNiceVikings.TownMenu;
using TinyNiceVikings.Utility;

namespace TinyNiceVikings.Game.EnemyAttacks.EnemyVehicles.VehicleBehavior.VehicleStates.ActionList;

internal class SharedSwimUpBehavior
{
	private enum SWIM_UP_STATE
	{
		IDLE,
		SWIMMING,
		FINISHED
	}

	private bool m_UseOffset;

	private bool canDraw;

	private bool m_UseTheOffset;

	public Vector2 m_OffsetToUse;

	private bool RisingFromSea;

	private bool m_WhenFinishedKeepAndGrowShadow;

	private float LerpTimer;

	private float FinalSize;

	private Vector2 m_BubbleOffset;

	private EnemyVehicle m_ParentReference;

	private int m_CurrentState;

	private bool m_FinishedBehavior;

	private float m_DelayTime;

	public CrossFadeObject m_CrossFadeObject;

	private AnimatedGameObject m_BubbleAnimation;

	public bool FinishedBehavior => m_FinishedBehavior;

	public SharedSwimUpBehavior()
	{
		m_UseTheOffset = false;
		m_CrossFadeObject = new CrossFadeObject();
		m_BubbleAnimation = new AnimatedGameObject();
		m_CurrentState = 0;
	}

	public void IsRisingFromSea()
	{
		RisingFromSea = true;
	}

	public void Initialize(EnemyVehicle _Parent, float _EndPositionX, float _CrossFadeTime, bool UseOffset, Vector2 OffsetToUse, Vector2 BubbleOffset, bool WhenFinishedKeepAndGrowShadow = false)
	{
		canDraw = false;
		m_UseOffset = UseOffset;
		m_OffsetToUse = OffsetToUse;
		m_BubbleOffset = BubbleOffset;
		AnimatedGameObject animatedGameObject = new AnimatedGameObject();
		AnimatedGameObject animatedGameObject2 = new AnimatedGameObject();
		ObjectData enemyVehicleData = EnemyVehicleData_Getter.GetEnemyVehicleData(ENEMY_VEHICLE_BODY_TYPE.ENEMY_VEHICLE_SEA_SHADOW_1);
		animatedGameObject.SetUpAnimation(enemyVehicleData.m_DrawRect, enemyVehicleData.m_AnimationFrameCount, StartOnRandomFrame: false, enemyVehicleData.m_MinAnimationFrameRate, enemyVehicleData.m_MaxAnimationFrameRate, Game1.Rnd);
		animatedGameObject.scale = SceneData.PixelScale;
		animatedGameObject.SetDrawOriginToCentre();
		enemyVehicleData = EnemyVehicleData_Getter.GetEnemyVehicleData(ENEMY_VEHICLE_BODY_TYPE.ENEMY_VEHICLE_SEA_SHADOW_2);
		animatedGameObject2.SetUpAnimation(enemyVehicleData.m_DrawRect, enemyVehicleData.m_AnimationFrameCount, StartOnRandomFrame: false, enemyVehicleData.m_MinAnimationFrameRate, enemyVehicleData.m_MaxAnimationFrameRate, Game1.Rnd);
		animatedGameObject2.scale = SceneData.PixelScale;
		animatedGameObject2.SetDrawOriginToCentre();
		m_CrossFadeObject.StartCrossFading(_CrossFadeTime);
		m_CrossFadeObject.LoadCrossFadeObject(animatedGameObject, animatedGameObject2);
		enemyVehicleData = EnemyVehicleData_Getter.GetEnemyVehicleData(ENEMY_VEHICLE_BODY_TYPE.ENEMY_VEHICLE_SEA_BUBBLES);
		m_BubbleAnimation.SetUpAnimation(enemyVehicleData.m_DrawRect, enemyVehicleData.m_AnimationFrameCount, StartOnRandomFrame: false, enemyVehicleData.m_MinAnimationFrameRate, enemyVehicleData.m_MaxAnimationFrameRate, Game1.Rnd);
		m_BubbleAnimation.scale = SceneData.PixelScale;
		m_BubbleAnimation.SetDrawOriginToCentre();
		m_BubbleAnimation.fAlpha = (m_BubbleAnimation.fTargetAlpha = 1f);
		m_ParentReference = _Parent;
		m_FinishedBehavior = false;
		float num = Math.Abs(m_ParentReference.vLocation.X - _EndPositionX);
		float delayTime = Math.Abs(num / m_ParentReference.m_Velocity.X);
		m_DelayTime = delayTime;
		m_CurrentState = 1;
		m_ParentReference.fAlpha = (m_ParentReference.fTargetAlpha = 0f);
		canDraw = true;
		LerpTimer = 2f;
		FinalSize = m_CrossFadeObject.m_AnimatedGameObject1.scale * 1.5f;
		m_WhenFinishedKeepAndGrowShadow = WhenFinishedKeepAndGrowShadow;
	}

	public void Start_Swimming()
	{
		m_CurrentState = 1;
	}

	public void UpdateSwimUpBehavior(float _DeltaTime)
	{
		if (m_CurrentState == 1)
		{
			if (m_DelayTime <= 0f)
			{
				m_FinishedBehavior = true;
				if (m_WhenFinishedKeepAndGrowShadow)
				{
					LerpMath.LerpFloat(_DeltaTime, 0.05f, 0.25f, ref LerpTimer, FinalSize, ref m_CrossFadeObject.m_AnimatedGameObject1.scale);
					LerpMath.LerpFloat(_DeltaTime, 0.05f, 0.25f, ref LerpTimer, FinalSize, ref m_CrossFadeObject.m_AnimatedGameObject2.scale);
					if ((double)m_CrossFadeObject.m_AnimatedGameObject1.scale >= (double)FinalSize * 0.8 && (double)m_CrossFadeObject.m_AnimatedGameObject2.scale >= (double)FinalSize * 0.8)
					{
						m_CrossFadeObject.StartFadingBothOut();
						m_BubbleAnimation.SetAlpha(AlphaTargetOnly: true, 0.25f, 1f, 0f);
					}
				}
				else
				{
					m_CrossFadeObject.StartFadingBothOut();
					m_BubbleAnimation.SetAlpha(AlphaTargetOnly: true, 0.25f, 1f, 0f);
				}
			}
			else
			{
				m_DelayTime -= _DeltaTime;
			}
			if (m_UseOffset)
			{
				m_CrossFadeObject.Location = m_ParentReference.vLocation + m_OffsetToUse;
				m_BubbleAnimation.vLocation = m_ParentReference.vLocation + m_OffsetToUse + m_BubbleOffset;
			}
			else
			{
				m_CrossFadeObject.Location = m_ParentReference.vLocation;
				m_BubbleAnimation.vLocation = m_ParentReference.vLocation;
			}
			m_CrossFadeObject.UpdateCrossFadeObject(_DeltaTime);
			m_BubbleAnimation.UpdateAnimation(_DeltaTime);
			m_BubbleAnimation.UpdateColours(_DeltaTime);
		}
		else if (m_CurrentState == 2)
		{
			m_FinishedBehavior = true;
		}
	}

	public void DrawSwimUpBehavior(SpriteBatch _SpriteBatch, Vector2 _Offset)
	{
		if (canDraw)
		{
			m_CrossFadeObject.DrawCrossFadeObject(_SpriteBatch, _Offset);
			m_BubbleAnimation.WorldOffsetDraw(_SpriteBatch, AssetContainer.SpriteSheet2, m_BubbleAnimation.vLocation + _Offset, m_BubbleAnimation.scale, m_BubbleAnimation.Rotation);
		}
	}
}
