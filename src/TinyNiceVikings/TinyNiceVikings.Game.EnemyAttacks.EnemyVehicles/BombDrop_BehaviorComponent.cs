using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using SEngine;

namespace TinyNiceVikings.Game.EnemyAttacks.EnemyVehicles;

internal class BombDrop_BehaviorComponent
{
	private enum BOMB_DROP_STATE
	{
		HOLDING_ONTO_BOMB,
		DROP_BOMB,
		PARENT_DEAD
	}

	private EnemyVehicle m_ParentReference;

	private int m_CurrentState;

	private float m_FlightSpeed = -400f;

	private float m_FlightHeight = -0.6f * Sengine.ReferenceScreenRes.Y;

	private ObjectData m_BombObjectData;

	private AnimatedGameObject m_BombAnimation;

	private ObjectData m_FiringAnimationData;

	private AnimatedGameObject m_FiringAnimation;

	private Vector2 m_BombDisplacement;

	private Vector2 m_FiringAnimationDisplacement;

	private Vector2 m_BombDeathDropVelocity;

	private Vector2 m_BombDeathDropOffset;

	private float m_FadeTime = 0.25f;

	private bool HasDroppedBomb = false;

	public float m_BombDropLocationX = -20f;

	public bool FinishedBehavior => m_CurrentState == 1;

	public BombDrop_BehaviorComponent()
	{
		m_BombAnimation = new AnimatedGameObject();
		m_FiringAnimation = new AnimatedGameObject();
		m_BombDeathDropVelocity = new Vector2(0f, 300f);
		m_BombDeathDropOffset = Vector2.Zero;
		m_FiringAnimationDisplacement = Vector2.Zero;
		m_BombDisplacement = Vector2.Zero;
	}

	private void Start_FiringAnimation()
	{
		m_FiringAnimation.SetUpAnimation(m_FiringAnimationData.m_DrawRect, m_FiringAnimationData.m_AnimationFrameCount, StartOnRandomFrame: false, m_FiringAnimationData.m_MinAnimationFrameRate, m_FiringAnimationData.m_MaxAnimationFrameRate, Game1.Rnd);
		m_FiringAnimation.PlayOnlyOnce = true;
		m_FiringAnimation.scale = m_ParentReference.scale;
		m_FiringAnimation.SetDrawOriginToCentre();
		m_FiringAnimation.fAlpha = (m_FiringAnimation.fTargetAlpha = 1f);
	}

	public bool GetHasDroppedBomb()
	{
		return HasDroppedBomb;
	}

	public void SetHasDroppedBomb(bool BombDropped)
	{
		HasDroppedBomb = BombDropped;
	}

	public void SetParentDead()
	{
		if (m_CurrentState != 1)
		{
			m_CurrentState = 2;
			m_BombAnimation.SetAlpha(AlphaTargetOnly: true, m_FadeTime, 1f, 0f);
		}
	}

	public void SetDeathDropVelocity(Vector2 _DeathDropVelocity)
	{
		m_BombDeathDropVelocity = _DeathDropVelocity;
	}

	public void SetBombDisplacement(Vector2 _BombDisplacement)
	{
		m_BombDisplacement = _BombDisplacement;
		m_BombDisplacement.X *= Sengine.ScreenRatioUpwardsMultiplier.X;
		m_BombDisplacement.Y *= Sengine.ScreenRatioUpwardsMultiplier.Y;
	}

	public void SetFiringAnimationDisplacement(Vector2 _FiringAnimationDisplacement)
	{
		m_FiringAnimationDisplacement = _FiringAnimationDisplacement;
		m_FiringAnimationDisplacement.X *= Sengine.ScreenRatioUpwardsMultiplier.X;
		m_FiringAnimationDisplacement.Y *= Sengine.ScreenRatioUpwardsMultiplier.Y;
	}

	public void Initialize(EnemyVehicle _Parent, ObjectData _BombObjectData = null, ObjectData _FiringAnimationData = null, float _FlightSpeed = -400f)
	{
		m_ParentReference = _Parent;
		m_BombObjectData = _BombObjectData;
		m_FlightSpeed = _FlightSpeed;
		if (m_BombObjectData == null)
		{
			m_BombAnimation.SetUpAnimation(new Rectangle(0, 0, 0, 0), 0, StartOnRandomFrame: false, 0.01f, 0.01f, Game1.Rnd);
		}
		if (_FiringAnimationData != null)
		{
			m_FiringAnimationData = _FiringAnimationData;
			m_FiringAnimation.PlayOnlyOnce = true;
			m_FiringAnimation.AnimationFinished = true;
		}
	}

	public void Initialize_Bomb(Vector2 _BoatLocation)
	{
		m_CurrentState = 0;
		if (m_BombObjectData != null)
		{
			m_BombAnimation.SetUpAnimation(m_BombObjectData.m_DrawRect, m_BombObjectData.m_AnimationFrameCount, StartOnRandomFrame: false, m_BombObjectData.m_MinAnimationFrameRate, m_BombObjectData.m_MaxAnimationFrameRate, Game1.Rnd);
			m_BombAnimation.SetDrawOriginToCentre();
			m_BombAnimation.PlayOnlyOnce = false;
		}
		Vector2 vector = RenderMath.TranslateScreenSpaceToWorldSpace(new Vector2(Sengine.ReferenceScreenRes.X, 0f));
		vector.X -= _BoatLocation.X - (float)m_ParentReference.DrawRect.Width * m_ParentReference.scale;
		m_ParentReference.vLocation.X = vector.X;
		m_ParentReference.vLocation.Y = m_FlightHeight;
		m_ParentReference.m_IsFacingLeft = true;
		m_ParentReference.m_Velocity.X = m_FlightSpeed;
	}

	public void PreDrawBombDropBehavior(SpriteBatch _SpriteBatch, Vector2 _Offset, Vector2 _Scale)
	{
		if (m_BombAnimation.vLocation != Vector2.Zero)
		{
			m_BombAnimation.WorldOffsetDraw(_SpriteBatch, AssetContainer.SpriteSheet2, m_BombAnimation.vLocation + _Offset, _Scale, 0f);
		}
	}

	public void DrawBombDropBehavior(SpriteBatch _SpriteBatch, Vector2 _Offset, Vector2 _Scale)
	{
		m_FiringAnimation.WorldOffsetDraw(_SpriteBatch, AssetContainer.SpriteSheet2, m_FiringAnimation.vLocation + _Offset, _Scale, 0f);
	}

	public void UpdateBombDropBehavior(float _DeltaTime)
	{
		if (FinishedBehavior)
		{
			HasDroppedBomb = false;
		}
		if (m_BombAnimation != null && m_FiringAnimation != null)
		{
			BombDropSubUpdate(_DeltaTime);
			BombDropSubUpdateTwo(_DeltaTime);
			BombDropUpdateZero(_DeltaTime);
		}
		if (m_CurrentState == 2)
		{
			BombDropUpdateOne(_DeltaTime);
		}
		if (m_BombObjectData != null && m_BombAnimation != null)
		{
			BombDropUpdateTwo(_DeltaTime);
		}
	}

	private void BombDropUpdateZero(float _DeltaTime)
	{
		try
		{
			if (m_CurrentState != 1 && m_ParentReference.vLocation.X + m_BombDisplacement.X <= m_BombDropLocationX)
			{
				HasDroppedBomb = true;
				m_CurrentState = 1;
				m_FiringAnimation.fAlpha = (m_FiringAnimation.fTargetAlpha = 0f);
			}
			else
			{
				if (m_CurrentState != 0)
				{
					return;
				}
				float num = Math.Abs(m_BombDropLocationX - (m_ParentReference.vLocation.X + m_BombDisplacement.X)) / Math.Abs(m_ParentReference.m_Velocity.X);
				if (m_FiringAnimationData == null)
				{
					return;
				}
				if (num <= (float)m_FiringAnimationData.m_AnimationFrameCount * m_FiringAnimationData.m_MaxAnimationFrameRate)
				{
					if (m_FiringAnimation.AnimationFinished)
					{
						m_FiringAnimation.AnimationFinished = false;
						Start_FiringAnimation();
					}
					m_FiringAnimation.UpdateAnimation(_DeltaTime);
				}
				m_FiringAnimation.vLocation = m_ParentReference.vLocation + m_FiringAnimationDisplacement;
			}
		}
		catch
		{
		}
	}

	private void BombDropSubUpdate(float _DeltaTime)
	{
		m_BombAnimation.UpdateAnimation(_DeltaTime);
		m_BombAnimation.UpdateColours(_DeltaTime);
	}

	private void BombDropSubUpdateTwo(float _DeltaTime)
	{
		m_FiringAnimation.UpdateColours(_DeltaTime);
	}

	private void BombDropUpdateOne(float _DeltaTime)
	{
		m_BombDeathDropOffset += m_BombDeathDropVelocity * _DeltaTime;
	}

	private void BombDropUpdateTwo(float _DeltaTime)
	{
		m_BombAnimation.vLocation = m_ParentReference.vLocation + m_BombDisplacement + m_BombDeathDropOffset;
	}
}
