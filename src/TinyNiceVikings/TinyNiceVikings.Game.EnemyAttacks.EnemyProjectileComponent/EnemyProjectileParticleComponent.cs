using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using TinyNiceVikings.Game.ParticleSystems;

namespace TinyNiceVikings.Game.EnemyAttacks.EnemyProjectileComponent;

internal class EnemyProjectileParticleComponent
{
	private bool m_FlagForDeletion;

	private bool m_StartEmission;

	public float TotalLifeTime;

	public int m_EmissionRate = 5;

	public ParticleSystem m_ParticleSystem;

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

	public bool StartEmission
	{
		get
		{
			return m_StartEmission;
		}
		set
		{
			m_StartEmission = value;
			if (m_StartEmission)
			{
				if (m_ParticleSystem == null)
				{
					m_ParticleSystem = new ParticleSystem(24);
				}
				m_ParticleSystem.emissionRate = m_EmissionRate;
			}
			else
			{
				if (m_ParticleSystem == null)
				{
					m_ParticleSystem = new ParticleSystem(24);
				}
				m_ParticleSystem.emissionRate = 0;
			}
		}
	}

	public void LoadParticleSystem(ParticleSystem _ParticleSystem)
	{
		m_ParticleSystem = _ParticleSystem;
	}

	public void Initialize()
	{
		TotalLifeTime = 0f;
		m_ParticleSystem.emissionRate = 0;
		m_StartEmission = false;
		m_FlagForDeletion = false;
	}

	public void Reset()
	{
		m_StartEmission = false;
		m_FlagForDeletion = false;
		m_ParticleSystem = null;
	}

	public bool AllParticlesDead()
	{
		return m_ParticleSystem.FreeParticlesCount == m_ParticleSystem.MaxCapacity;
	}

	public void UpdateParticleComponentPosition(Vector2 position)
	{
		if (m_ParticleSystem == null)
		{
			m_ParticleSystem = new ParticleSystem(4);
		}
		m_ParticleSystem.origin = position;
	}

	public void UpdateParticleComponent(float deltaTime)
	{
		TotalLifeTime += deltaTime;
		m_ParticleSystem.OnUpdate(deltaTime);
	}

	public void DrawParticleComponent(SpriteBatch spriteBatch, Vector2 offset)
	{
		m_ParticleSystem.OnDrawWithOffset(spriteBatch, AssetContainer.SpriteSheet2, offset);
	}
}
