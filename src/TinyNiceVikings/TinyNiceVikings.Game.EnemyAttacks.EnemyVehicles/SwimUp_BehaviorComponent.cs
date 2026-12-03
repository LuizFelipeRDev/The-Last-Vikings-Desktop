using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using SEngine;
using TinyNiceVikings.TownMenu;
using TinyNiceVikings.Utility;

namespace TinyNiceVikings.Game.EnemyAttacks.EnemyVehicles;

internal class SwimUp_BehaviorComponent
{
	private enum SWIM_UP_STATE
	{
		IDLE,
		SWIMMING,
		FINISHED
	}

	private bool canDraw;

	private EnemyVehicle m_ParentReference;

	private int m_CurrentState;

	private bool m_FinishedBehavior;

	private float m_DelayTime;

	public CrossFadeObject m_CrossFadeObject;

	public AnimatedGameObject m_BubbleAnimation;

	public bool FinishedBehavior => m_FinishedBehavior;

	public SwimUp_BehaviorComponent()
	{
		m_CrossFadeObject = new CrossFadeObject();
		m_BubbleAnimation = new AnimatedGameObject();
		m_CurrentState = 0;
	}

	public void Initialize(EnemyVehicle _Parent, float _EndPositionX, float _CrossFadeTime)
	{
		canDraw = false;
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
		m_ParentReference = _Parent;
		m_FinishedBehavior = false;
		float num = Math.Abs(m_ParentReference.vLocation.X - _EndPositionX);
		float delayTime = Math.Abs(num / m_ParentReference.m_Velocity.X);
		m_DelayTime = delayTime;
		m_CurrentState = 1;
		m_ParentReference.fAlpha = (m_ParentReference.fTargetAlpha = 0f);
		canDraw = true;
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
				m_CrossFadeObject.StartFadingBothOut();
				m_BubbleAnimation.SetAlpha(AlphaTargetOnly: true, 0.25f, 1f, 0f);
			}
			else
			{
				m_DelayTime -= _DeltaTime;
			}
			m_CrossFadeObject.Location = m_ParentReference.vLocation;
			m_BubbleAnimation.vLocation = m_ParentReference.vLocation;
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
