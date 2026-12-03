using Microsoft.Xna.Framework;
using SEngine;
using TinyNiceVikings.Utility;

namespace TinyNiceVikings.Game.EnemyAttacks.EnemyProjectileComponent;

internal class FireProjectileUpComponent
{
	private bool m_FlagForDeletion;

	private EnemyProjectile m_ParentReference;

	private float m_LifeTime = 0f;

	private bool m_ReadyToEnd;

	public bool FlagForDeletion
	{
		get
		{
			return m_FlagForDeletion;
		}
		set
		{
			m_FlagForDeletion = value;
		}
	}

	public bool ReadyToEnd
	{
		get
		{
			return m_ReadyToEnd;
		}
		set
		{
			m_ReadyToEnd = value;
		}
	}

	public void Initialize(EnemyProjectile parent, Vector2 startLocation, Vector2 directionNormalized, float speed, float rotation)
	{
		m_FlagForDeletion = false;
		m_ParentReference = parent;
		m_ParentReference.vLocation = startLocation;
		m_ParentReference.DirectionNormalized = directionNormalized;
		m_ParentReference.DirectionNormalized.Normalize();
		m_ParentReference.Speed = speed;
		m_ParentReference.IsGoingUpwards = true;
		m_ParentReference.Rotation = rotation;
		m_LifeTime = UtilityFunction.GetRandomFloatRange(1f, 2f);
		m_ReadyToEnd = false;
	}

	public void Reset()
	{
		m_ParentReference = null;
		m_FlagForDeletion = true;
	}

	public void UpdateFireProjectileUpComponent(float deltaTime)
	{
		if (RenderMath.TranslateWorldOffsetDistanceToScreenSpace(m_ParentReference).Y < 0f - (float)m_ParentReference.DrawRect.Height * m_ParentReference.scale)
		{
			if (m_LifeTime <= 0f)
			{
				m_ReadyToEnd = true;
			}
			else
			{
				m_LifeTime -= deltaTime;
			}
		}
		else
		{
			m_ParentReference.vLocation += m_ParentReference.DirectionNormalized * m_ParentReference.Speed * deltaTime;
		}
	}
}
